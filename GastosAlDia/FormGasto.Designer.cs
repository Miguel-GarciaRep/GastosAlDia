namespace GastosAlDia
{
    partial class FormGasto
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
            components = new System.ComponentModel.Container();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            lblMonto = new Label();
            numMonto = new NumericUpDown();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblCategoria = new Label();
            cmbCategoria = new ComboBox();
            btnAceptar = new Button();
            btnCancelar = new Button();
            errorProvider = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)numMonto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            //
            // lblDescripcion
            //
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(20, 20);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Text = "Descripción";
            //
            // txtDescripcion
            //
            txtDescripcion.Location = new Point(130, 17);
            txtDescripcion.MaxLength = 100;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(250, 23);
            txtDescripcion.TabIndex = 0;
            //
            // lblMonto
            //
            lblMonto.AutoSize = true;
            lblMonto.Location = new Point(20, 60);
            lblMonto.Name = "lblMonto";
            lblMonto.Text = "Monto";
            //
            // numMonto
            //
            numMonto.DecimalPlaces = 2;
            numMonto.Location = new Point(130, 57);
            numMonto.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numMonto.Name = "numMonto";
            numMonto.Size = new Size(250, 23);
            numMonto.TabIndex = 1;
            numMonto.ThousandsSeparator = true;
            //
            // lblFecha
            //
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(20, 100);
            lblFecha.Name = "lblFecha";
            lblFecha.Text = "Fecha";
            //
            // dtpFecha
            //
            dtpFecha.CustomFormat = "dd/MM/yyyy";
            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.Location = new Point(130, 97);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(250, 23);
            dtpFecha.TabIndex = 2;
            //
            // lblCategoria
            //
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(20, 140);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Text = "Categoría";
            //
            // cmbCategoria
            //
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(130, 137);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(250, 23);
            cmbCategoria.TabIndex = 3;
            //
            // btnAceptar
            //
            btnAceptar.Location = new Point(210, 190);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(80, 30);
            btnAceptar.TabIndex = 4;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            //
            // btnCancelar
            //
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.Location = new Point(300, 190);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(80, 30);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            //
            // errorProvider
            //
            errorProvider.ContainerControl = this;
            //
            // FormGasto
            //
            AcceptButton = btnAceptar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(404, 241);
            Controls.Add(lblDescripcion);
            Controls.Add(txtDescripcion);
            Controls.Add(lblMonto);
            Controls.Add(numMonto);
            Controls.Add(lblFecha);
            Controls.Add(dtpFecha);
            Controls.Add(lblCategoria);
            Controls.Add(cmbCategoria);
            Controls.Add(btnAceptar);
            Controls.Add(btnCancelar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormGasto";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Registrar gasto";
            ((System.ComponentModel.ISupportInitialize)numMonto).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private Label lblMonto;
        private NumericUpDown numMonto;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblCategoria;
        private ComboBox cmbCategoria;
        private Button btnAceptar;
        private Button btnCancelar;
        private ErrorProvider errorProvider;
    }
}
