namespace GastosAlDia.Modelos;

public class Gasto
{
    public int Id { get; private set; }
    public string Descripcion { get; private set; }
    public decimal Monto { get; private set; }
    public DateTime Fecha { get; private set; }
    public int CategoriaGastoId { get; private set; }
    public CategoriaGasto? CategoriaGasto { get; private set; }

    public Gasto(string descripcion, decimal monto, DateTime fecha, int categoriaGastoId)
    {
        Descripcion = ValidarDescripcion(descripcion);
        Monto = ValidarMonto(monto);
        Fecha = ValidarFecha(fecha);
        CategoriaGastoId = ValidarCategoria(categoriaGastoId);
    }

    public void CambiarDescripcion(string descripcion) => Descripcion = ValidarDescripcion(descripcion);

    public void CambiarMonto(decimal monto) => Monto = ValidarMonto(monto);

    public void CambiarFecha(DateTime fecha) => Fecha = ValidarFecha(fecha);

    public void CambiarCategoria(int categoriaGastoId) => CategoriaGastoId = ValidarCategoria(categoriaGastoId);

    private static string ValidarDescripcion(string descripcion)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new ArgumentException("La descripción es obligatoria.");
        return descripcion.Trim();
    }

    private static decimal ValidarMonto(decimal monto)
    {
        if (monto <= 0)
            throw new ArgumentException("El monto debe ser mayor a cero.");
        return monto;
    }

    private static DateTime ValidarFecha(DateTime fecha)
    {
        if (fecha > DateTime.Now)
            throw new ArgumentException("La fecha no puede ser futura.");
        return fecha;
    }

    private static int ValidarCategoria(int categoriaGastoId)
    {
        if (categoriaGastoId <= 0)
            throw new ArgumentException("Debes seleccionar una categoría válida.");
        return categoriaGastoId;
    }
}
