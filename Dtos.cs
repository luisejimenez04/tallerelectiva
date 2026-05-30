namespace TallerFinal.DTOs;

public record CategoriaRequest(string Nombre, string? Descripcion);
public record CategoriaResponse(int Id, string Nombre, string? Descripcion);

public record ProductoRequest(string Nombre, string? Descripcion, decimal Precio, int Stock, int CategoriaId);
public record ProductoUpdateRequest(string Nombre, string? Descripcion, decimal Precio, int Stock, int CategoriaId);
public record ProductoResponse(int Id, string Nombre, string? Descripcion, decimal Precio, int Stock, int CategoriaId, string CategoriaNombre);
