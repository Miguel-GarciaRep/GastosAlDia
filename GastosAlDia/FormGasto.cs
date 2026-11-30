using GastosAlDia.Modelos;

namespace GastosAlDia
{
    public partial class FormGasto : Form
    {
        public string Descripcion => txtDescripcion.Text.Trim();
        public decimal Monto => numMonto.Value;
        public DateTime Fecha => dtpFecha.Value.Date;
        public int CategoriaId => cmbCategoria.SelectedValue is int id ? id : 0;

        public FormGasto() : this(Array.Empty<CategoriaGasto>())
        {
        }

        public FormGasto(IReadOnlyList<CategoriaGasto> categorias, Gasto? gasto = null)
        {
            InitializeComponent();

            cmbCategoria.DisplayMember = nameof(CategoriaGasto.Nombre);
            cmbCategoria.ValueMember = nameof(CategoriaGasto.Id);
            cmbCategoria.DataSource = categorias.ToList();
            dtpFecha.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);

            if (gasto is null) return;

            Text = "Editar gasto";
            txtDescripcion.Text = gasto.Descripcion;
            numMonto.Value = gasto.Monto;
            dtpFecha.Value = gasto.Fecha;
            cmbCategoria.SelectedValue = gasto.CategoriaGastoId;
        }

        private void btnAceptar_Click(object? sender, EventArgs e)
        {
            errorProvider.Clear();
            var valido = true;

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                errorProvider.SetError(txtDescripcion, "La descripción es obligatoria.");
                valido = false;
            }
            if (numMonto.Value <= 0)
            {
                errorProvider.SetError(numMonto, "El monto debe ser mayor a cero.");
                valido = false;
            }
            if (cmbCategoria.SelectedValue is null)
            {
                errorProvider.SetError(cmbCategoria, "Selecciona una categoría.");
                valido = false;
            }

            if (valido) DialogResult = DialogResult.OK;
        }
    }
}
