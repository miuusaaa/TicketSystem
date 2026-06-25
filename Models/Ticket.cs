using System.ComponentModel.DataAnnotations; // <-- Doğrulama öznitelikleri için gerekli

namespace TicketSystem.Models;

public class Ticket
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "Açık";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Yeni eklenen alan:
    public int UserId { get; set; } 
}