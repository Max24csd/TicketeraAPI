namespace TicketeraAPI.Domain.Entities;

public class Role
{
    public Guid RoleId { get; set; }

    public string RoleName { get; set; } = string.Empty;
}