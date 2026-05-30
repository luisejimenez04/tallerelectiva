using Microsoft.EntityFrameworkCore;
using TallerFinal.Data;
using TallerFinal.DTOs;
using TallerFinal.Models;

namespace TallerFinal.Endpoints;

public static class CategoriaEndpoints
{
    public static void MapCategoriaEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/categorias");

        group.MapPost("/", async (CategoriaRequest req, AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(req.Nombre))
                return Results.BadRequest(new { error = "El nombre es obligatorio." });

            var categoria = new Categoria
            {
                Nombre = req.Nombre.Trim(),
                Descripcion = req.Descripcion?.Trim()
            };

            db.Categorias.Add(categoria);
            await db.SaveChangesAsync();

            return Results.Created($"/api/categorias/{categoria.Id}", ToResponse(categoria));
        });

        group.MapGet("/", async (AppDbContext db) =>
        {
            var categorias = await db.Categorias
                                     .AsNoTracking()
                                     .Select(c => ToResponse(c))
                                     .ToListAsync();
            return Results.Ok(categorias);
        });

        group.MapGet("/{id:int}", async (int id, AppDbContext db) =>
        {
            var cat = await db.Categorias.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
            return cat is null
                ? Results.NotFound(new { error = $"Categoría {id} no encontrada." })
                : Results.Ok(ToResponse(cat));
        });
    }

    private static CategoriaResponse ToResponse(Categoria c) =>
        new(c.Id, c.Nombre, c.Descripcion);
}
