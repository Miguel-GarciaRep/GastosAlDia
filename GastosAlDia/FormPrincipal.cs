using GastosAlDia.Datos;
using GastosAlDia.Modelos;
using GastosAlDia.Servicios;

namespace GastosAlDia
{
    public partial class FormPrincipal : Form
    {
        private ServicioGastos? _servicio;

        public FormPrincipal()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;

            try
            {
                _servicio = new ServicioGastos(new RepositorioEf());
                Refrescar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo abrir la base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Gasto? Seleccionado() => dgvGastos.CurrentRow?.Tag as Gasto;

        private void Refrescar()
        {
            if (_servicio is null) return;

            dgvGastos.Rows.Clear();
            foreach (var g in _servicio.Listar())
            {
                var i = dgvGastos.Rows.Add(g.Descripcion, g.CategoriaGasto?.Nombre ?? "Sin categoría", g.Fecha, g.Monto);
                dgvGastos.Rows[i].Tag = g;
            }

            lblTotalMes.Text = _servicio.TotalMesActual().ToString("C2");
            lblHoy.Text = $"Gastos de hoy: {_servicio.GastosDeHoy().Count}";

            lstCategorias.Items.Clear();
            foreach (var r in _servicio.TotalPorCategoria())
                lstCategorias.Items.Add($"{r.Categoria} ({r.Cantidad}): {r.Total:C2}");
        }

        private void Ejecutar(Action accion)
        {
            try
            {
                accion();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Datos inválidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Refrescar();
        }

        private void Registrar()
        {
            if (_servicio is null) return;
            using var form = new FormGasto(_servicio.Categorias());
            if (form.ShowDialog(this) != DialogResult.OK) return;
            Ejecutar(() => _servicio.Registrar(form.Descripcion, form.Monto, form.Fecha, form.CategoriaId));
        }

        private void Editar()
        {
            if (_servicio is null) return;
            if (Seleccionado() is not { } gasto)
            {
                MessageBox.Show("Selecciona un gasto para editar.", "Editar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var form = new FormGasto(_servicio.Categorias(), gasto);
            if (form.ShowDialog(this) != DialogResult.OK) return;
            Ejecutar(() =>
            {
                gasto.CambiarDescripcion(form.Descripcion);
                gasto.CambiarMonto(form.Monto);
                gasto.CambiarFecha(form.Fecha);
                gasto.CambiarCategoria(form.CategoriaId);
                _servicio.Actualizar(gasto);
            });
        }

        private void Eliminar()
        {
            if (_servicio is null) return;
            if (Seleccionado() is not { } gasto)
            {
                MessageBox.Show("Selecciona un gasto para eliminar.", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var r = MessageBox.Show($"¿Eliminar \"{gasto.Descripcion}\"?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;
            Ejecutar(() => _servicio.Eliminar(gasto.Id));
        }

        private void btnRegistrar_Click(object? sender, EventArgs e) => Registrar();

        private void btnEditar_Click(object? sender, EventArgs e) => Editar();

        private void btnEliminar_Click(object? sender, EventArgs e) => Eliminar();

        private void dgvGastos_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) Editar();
        }
    }
}
