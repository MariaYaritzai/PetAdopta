
using Microsoft.EntityFrameworkCore;
using PetAdopta.Models;

namespace PetAdopta.Services;

public class ClaseGenerica<T> where T : class
{
    private readonly PetAdoptaContext Context;

    public ClaseGenerica(PetAdoptaContext context)
    {
        Context = context;
    }

    public async Task<List<T>> ObtenerTodosAsync()
    {
        return await Context.Set<T>().ToListAsync();
    }

    public async Task AgregarAsync(T entidad)
    {
        await Context.Set<T>().AddAsync(entidad);
        await Context.SaveChangesAsync();
    }

    public async Task EliminarAsync(T entidad)
    {
        Context.Set<T>().Remove(entidad);
        await Context.SaveChangesAsync();
    }

    public async Task<TEntidad?> BuscarPorIdAsync<TEntidad>(int id)
        where TEntidad : class
    {
        return await Context.Set<TEntidad>().FindAsync(id);
    }
}
