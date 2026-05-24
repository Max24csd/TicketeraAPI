using TicketeraAPI.Domain.Entities;

namespace TicketeraAPI.Application.Interfaces;

public interface IUsuarioRepository
{
    Task<Usuario?> LoginAsync(
        string username,
        string password);

    Task<List<Usuario>> GetAllAsync();
}