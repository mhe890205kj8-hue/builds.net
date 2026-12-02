namespace BuildsNet;

public static class Saludo
{
    public static string Crear(string? nombre)
    {
        return string.IsNullOrWhiteSpace(nombre)
            ? "¡Hola, mundo!"
            : $"¡Hola, {nombre.Trim()}!";
    }
}
