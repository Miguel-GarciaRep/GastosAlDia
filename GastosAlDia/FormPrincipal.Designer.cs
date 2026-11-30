namespace GastosAlDia
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dgvGastos = new DataGridView();
            colDescripcion = new DataGridViewTextBoxColumn();
            colCategoria = new DataGridViewTextBoxColumn();
            colFecha = new DataGridViewTextBoxColumn();
            colMonto = new DataGridViewTextBoxColumn();
            pnlBotones = new Panel();
            btnRegistrar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            pnlResumen = new Panel();
            lblResumenTitulo = new Label();
            lblMesTitulo = new Label();
            lblTotalMes = new Label();
            lblHoy = new Label();
            lblCategoriasTitulo = new Label();
            lstCategorias = new ListBox();
            ((System.ComponentModel.ISupportInitialize)dgvGastos).BeginInit();
            pnlBotones.SuspendLayout();
            pnlResumen.SuspendLayout();
            SuspendLayout();
            //
            // dgvGastos
            //
            dgvGastos.AllowUserToAddRows = false;
            dgvGastos.AllowUserToDeleteRows = false;
            dgvGastos.AllowUserToResizeRows = false;
            dgvGastos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGastos.BackgroundColor = SystemColors.Window;
            dgvGastos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGastos.Columns.AddRange(new DataGridViewColumn[] { colDescripcion, colCategoria, colFecha, colMonto });
            dgvGastos.Dock = DockStyle.Fill;
            dgvGastos.MultiSelect = false;
            dgvGastos.Name = "dgvGastos";
            dgvGastos.ReadOnly = true;
            dgvGastos.RowHeadersVisible = false;
            dgvGastos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGastos.TabIndex = 0;
            dgvGastos.CellDoubleClick += dgvGastos_CellDoubleClick;
            //
            // colDescripcion
            //
            colDescripcion.FillWeight = 40F;
            colDescripcion.HeaderText = "Descripción";
            colDescripcion.Name = "colDescripcion";
            colDescripcion.ReadOnly = true;
            //
            // colCategoria
            //
            colCategoria.FillWeight = 22F;
            colCategoria.HeaderText = "Categoría";
            colCategoria.Name = "colCategoria";
            colCategoria.ReadOnly = true;
            //
            // colFecha
            //
            colFecha.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" };
            colFecha.FillWeight = 16F;
            colFecha.HeaderText = "Fecha";
            colFecha.Name = "colFecha";
            colFecha.ReadOnly = true;
            colFecha.ValueType = typeof(DateTime);
            //
            // colMonto
            //
            colMonto.DefaultCellStyle = new DataGridViewCellStyle { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight };
            colMonto.FillWeight = 22F;
            colMonto.HeaderText = "Monto";
            colMonto.Name = "colMonto";
            colMonto.ReadOnly = true;
            colMonto.ValueType = typeof(decimal);
            //
            // pnlBotones
            //
            pnlBotones.Controls.Add(btnRegistrar);
            pnlBotones.Controls.Add(btnEditar);
            pnlBotones.Controls.Add(btnEliminar);
            pnlBotones.Dock = DockStyle.Top;
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(940, 56);
            pnlBotones.TabIndex = 2;
            //
            // btnRegistrar
            //
            btnRegistrar.Location = new Point(12, 12);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(140, 32);
            btnRegistrar.TabIndex = 0;
            btnRegistrar.Text = "Registrar gasto";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            //
            // btnEditar
            //
            btnEditar.Location = new Point(160, 12);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(110, 32);
            btnEditar.TabIndex = 1;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            //
            // btnEliminar
            //
            btnEliminar.Location = new Point(278, 12);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(110, 32);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            //
            // pnlResumen
            //
            pnlResumen.BorderStyle = BorderStyle.FixedSingle;
            pnlResumen.Controls.Add(lblResumenTitulo);
            pnlResumen.Controls.Add(lblMesTitulo);
            pnlResumen.Controls.Add(lblTotalMes);
            pnlResumen.Controls.Add(lblHoy);
            pnlResumen.Controls.Add(lblCategoriasTitulo);
            pnlResumen.Controls.Add(lstCategorias);
            pnlResumen.Dock = DockStyle.Right;
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(280, 484);
            pnlResumen.TabIndex = 1;
            //
            // lblResumenTitulo
            //
            lblResumenTitulo.AutoSize = true;
            lblResumenTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblResumenTitulo.Location = new Point(12, 12);
            lblResumenTitulo.Name = "lblResumenTitulo";
            lblResumenTitulo.Text = "Resumen";
            //
            // lblMesTitulo
            //
            lblMesTitulo.AutoSize = true;
            lblMesTitulo.Location = new Point(14, 52);
            lblMesTitulo.Name = "lblMesTitulo";
            lblMesTitulo.Text = "Total del mes actual";
            //
            // lblTotalMes
            //
            lblTotalMes.AutoSize = true;
            lblTotalMes.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTotalMes.Location = new Point(12, 72);
            lblTotalMes.Name = "lblTotalMes";
            lblTotalMes.Text = "0,00";
            //
            // lblHoy
            //
            lblHoy.AutoSize = true;
            lblHoy.Location = new Point(14, 122);
            lblHoy.Name = "lblHoy";
            lblHoy.Text = "Gastos de hoy: 0";
            //
            // lblCategoriasTitulo
            //
            lblCategoriasTitulo.AutoSize = true;
            lblCategoriasTitulo.Location = new Point(14, 156);
            lblCategoriasTitulo.Name = "lblCategoriasTitulo";
            lblCategoriasTitulo.Text = "Total por categoría";
            //
            // lstCategorias
            //
            lstCategorias.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstCategorias.FormattingEnabled = true;
            lstCategorias.Location = new Point(14, 178);
            lstCategorias.Name = "lstCategorias";
            lstCategorias.SelectionMode = SelectionMode.None;
            lstCategorias.Size = new Size(250, 290);
            lstCategorias.TabIndex = 0;
            //
            // FormPrincipal
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(940, 540);
            Controls.Add(dgvGastos);
            Controls.Add(pnlResumen);
            Controls.Add(pnlBotones);
            MinimumSize = new Size(760, 420);
            Name = "FormPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gastos al día";
            ((System.ComponentModel.ISupportInitialize)dgvGastos).EndInit();
            pnlBotones.ResumeLayout(false);
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvGastos;
        private DataGridViewTextBoxColumn colDescripcion;
        private DataGridViewTextBoxColumn colCategoria;
        private DataGridViewTextBoxColumn colFecha;
        private DataGridViewTextBoxColumn colMonto;
        private Panel pnlBotones;
        private Button btnRegistrar;
        private Button btnEditar;
        private Button btnEliminar;
        private Panel pnlResumen;
        private Label lblResumenTitulo;
        private Label lblMesTitulo;
        private Label lblTotalMes;
        private Label lblHoy;
        private Label lblCategoriasTitulo;
        private ListBox lstCategorias;
    }
}
