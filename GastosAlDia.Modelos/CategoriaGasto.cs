namespace GastosAlDia.Modelos;

public class CategoriaGasto
{
    public int Id { get; private set; }
    public string Nombre { get; private set; }
    public List<Gasto> Gastos { get; private set; } = [];

    public CategoriaGasto(string nombre) => Nombre = ValidarNombre(nombre);

    public void CambiarNombre(string nombre) => Nombre = ValidarNombre(nombre);

    public override string ToString() => Nombre;

    private static string ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la categoría es obligatorio.");
        return nombre.Trim();
    }
}
