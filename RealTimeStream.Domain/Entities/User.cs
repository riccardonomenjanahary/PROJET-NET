using System.Collections.Generic;

namespace RealTimeStream.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public byte[] PasswordHash { get; set; } = Array.Empty<byte>();
        public byte[] PasswordSalt { get; set; } = Array.Empty<byte>();

        // Cette ligne manquait !
        public ICollection<Message> MessagesSent { get; set; } = new List<Message>();
    }
}