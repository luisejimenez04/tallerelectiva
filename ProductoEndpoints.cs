using Microsoft.EntityFrameworkCore;
using TallerFinal.Data;
using TallerFinal.DTOs;
using TallerFinal.Models;

namespace TallerFinal.Endpoints;

public static class ProductoEndpoints
{
    public static void MapProductoEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/productos");

        group.MapPost("/", async (ProductoRequest req, AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(req.Nombre))
                return Results.BadRequest(new { error = "El nombre es obligatorio." });

            if (req.Precio < 0)
                return Results.BadRequest(new { error = "El precio no puede ser negativo." });

            bool categoriaExiste = await db.Categorias.AnyAsync(c => c.Id == req.CategoriaId);
            if (!categoriaExiste)
                return Results.NotFound(new { error = $"La categoría con ID {req.CategoriaId} no existe." });

            var producto = new Producto
            {
                Nombre = req.Nombre.Trim(),
                Descripcion = req.Descripcion?.Trim(),
                Precio = req.Precio,
                Stock = req.Stock,
                CategoriaId = req.CategoriaId
            };

            db.Productos.Add(producto);
            await db.SaveChangesAsync();
            await db.Entry(producto).Reference(p => p.Categoria).LoadAsync();

            return Results.Created($"/api/productos/{producto.Id}", ToResponse(producto));
        });

        group.MapGet("/", async (AppDbContext db) =>
        {
            var productos = await db.Productos
                                    .AsNoTracking()
                                    .Include(p => p.Categoria)
                                    .Select(p => ToResponse(p))
                                    .ToListAsync();
            return Results.Ok(productos);
        });

        group.MapGet("/{id:int}", async (int id, AppDbContext db) =>
        {
            var producto = await db.Productos
                                   .AsNoTracking()
                                   .Include(p => p.Categoria)
                                   .FirstOrDefaultAsync(p => p.Id == id);

            return producto is null
                ? Results.NotFound(new { error = $"Producto {id} no encontrado." })
                : Results.Ok(ToResponse(producto));
        });

        group.MapPut("/{id:int}", async (int id, ProductoUpdateRequest req, AppDbContext db) =>
        {
            var producto = await db.Productos.FindAsync(id);
            if (producto is null)
                return Results.NotFound(new { error = $"Producto {id} no encontrado." });

            bool categoriaExiste = await db.Categorias.AnyAsync(c => c.Id == req.CategoriaId);
            if (!categoriaExiste)
                return Results.NotFound(new { error = $"La categoría con ID {req.CategoriaId} no existe." });

            producto.Nombre = req.Nombre.Trim();
            producto.Descripcion = req.Descripcion?.Trim();
            producto.Precio = req.Precio;
            producto.Stock = req.Stock;
            producto.CategoriaId = req.CategoriaId;

            await db.SaveChangesAsync();
            await db.Entry(producto).Reference(p => p.Categoria).LoadAsync();

            return Results.Ok(ToResponse(producto));
        });

        group.MapDelete("/{id:int}", async (int id, AppDbContext db) =>
        {
            var producto = await db.Productos.FindAsync(id);
            if (producto is null)
                return Results.NotFound(new { error = $"Producto {id} no encontrado." });

            db.Productos.Remove(producto);
            await db.SaveChangesAsync();

            return Results.Ok(new { mensaje = $"Producto '{producto.Nombre}' eliminado correctamente." });
        });
    }

    private static ProductoResponse ToResponse(Producto p) =>
        new(p.Id, p.Nombre, p.Descripcion, p.Precio, p.Stock, p.CategoriaId, p.Categoria?.Nombre ?? "Sin categoría");
}
