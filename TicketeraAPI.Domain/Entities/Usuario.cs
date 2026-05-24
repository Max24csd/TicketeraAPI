namespace TicketeraAPI.Domain.Entities;

public class Usuario
{
    public Guid UserId { get; set; }

    public string Username { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
}