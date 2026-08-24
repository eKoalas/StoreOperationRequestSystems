using MainProject.Repository.Enums;

namespace MainProject.Repository.Entities;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public UserRole Role { get; set; }

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
