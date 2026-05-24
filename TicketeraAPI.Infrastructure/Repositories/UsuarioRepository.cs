using Microsoft.EntityFrameworkCore;
using TicketeraAPI.Application.Interfaces;
using TicketeraAPI.Domain.Entities;
using TicketeraAPI.Infrastructure.Persistence;

namespace TicketeraAPI.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;

    public UsuarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> LoginAsync(
        string username,
        string password)
    {
        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.Username == username &&
                x.PasswordHash == password);
    }

    public async Task<List<Usuario>> GetAllAsync()
    {
        return await _context.Users
            .AsNoTracking()
            .ToListAsync();
    }
}