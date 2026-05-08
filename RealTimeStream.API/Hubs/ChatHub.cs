using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using RealTimeStream.Domain.Entities;
using RealTimeStream.Infrastructure.Data;
using RealTimeStream.Infrastructure.Services;
using System;
using System.Threading.Tasks;

namespace RealTimeStream.API.Hubs
{
    [Authorize] // Oblige l'utilisateur à être authentifié via JWT
    public class ChatHub : Hub
    {
        private readonly PresenceTracker _tracker;
        private readonly DataContext _context;

        public ChatHub(PresenceTracker tracker, DataContext context)
        {
            _tracker = tracker;
            _context = context;
        }

        // Méthode principale d'envoi de message
        public async Task SendMessage(string message)
        {
            // Récupération du nom d'utilisateur depuis le Token JWT
            var username = Context.User?.Identity?.Name;

            // --- DEBUG TERMINAL ---
            Console.WriteLine($"[DEBUG] Tentative d'envoi par : '{username}'");

            if (string.IsNullOrEmpty(username))
            {
                // Si le nom est vide, on avertit l'appelant (utile pour le debug)
                await Clients.Caller.SendAsync("ReceiveMessage", "Système", "Erreur : Votre identité est introuvable dans le Token.");
                return;
            }

            // On cherche l'utilisateur dans la base MySQL
            var sender = await _context.Users.FirstOrDefaultAsync(x => x.Username == username);

            if (sender != null)
            {
                // 1. Sauvegarde dans la base de données
                var messageToSave = new Message
                {
                    Content = message,
                    SentAt = DateTime.UtcNow,
                    SenderId = sender.Id,
                    RecipientUsername = "All"
                };

                _context.Messages.Add(messageToSave);
                await _context.SaveChangesAsync();
                
                // 2. Diffusion en temps réel à TOUS les clients connectés
                await Clients.All.SendAsync("ReceiveMessage", username, message);
            }
            else 
            {
                Console.WriteLine($"[DEBUG] L'utilisateur '{username}' n'a pas été trouvé dans la table Users.");
                await Clients.Caller.SendAsync("ReceiveMessage", "Système", "Erreur : Utilisateur inconnu en base.");
            }
        }

        // Gestion de la connexion
        public override async Task OnConnectedAsync()
        {
            var username = Context.User?.Identity?.Name ?? Context.ConnectionId;
            var isFirstConnection = await _tracker.UserConnected(username, Context.ConnectionId);

            if (isFirstConnection)
            {
                await Clients.Others.SendAsync("UserIsOnline", username);
            }

            var currentUsers = await _tracker.GetOnlineUsers();
            await Clients.Caller.SendAsync("GetOnlineUsers", currentUsers);
            
            await base.OnConnectedAsync();
        }

        // Gestion de la déconnexion
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var username = Context.User?.Identity?.Name ?? Context.ConnectionId;
            var isOffline = await _tracker.UserDisconnected(username, Context.ConnectionId);

            if (isOffline)
            {
                await Clients.Others.SendAsync("UserIsOffline", username);
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}