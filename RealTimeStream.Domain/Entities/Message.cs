namespace RealTimeStream.Domain.Entities;

public class Message
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    
    // Relations
    public int SenderId { get; set; }
    public User Sender { get; set; } = null!;
    
    // Pour le chat privé ou groupe (on simplifie pour l'instant)
    public string RecipientUsername { get; set; } = string.Empty;
}