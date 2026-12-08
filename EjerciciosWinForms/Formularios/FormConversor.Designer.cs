namespace EjerciciosWinForms.Formularios
{
    partial class FormConversorMonedas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tableLayoutPanel1 = new TableLayoutPanel();
            gbxMonedaElegida = new GroupBox();
            cbxMonedaElegida = new ComboBox();
            gbxCantidad = new GroupBox();
            tbxCantidad = new TextBox();
            gbxMonedaACambiar = new GroupBox();
            cbxMonedaACambiar = new ComboBox();
            gbxResultado = new GroupBox();
            lblResultado = new Label();
            btnLimpiar = new Button();
            bindingSource1 = new BindingSource(components);
            tableLayoutPanel1.SuspendLayout();
            gbxMonedaElegida.SuspendLayout();
            gbxCantidad.SuspendLayout();
            gbxMonedaACambiar.SuspendLayout();
            gbxResultado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48.8673134F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 51.1326866F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 142F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 117F));
            tableLayoutPanel1.Controls.Add(gbxMonedaElegida, 0, 0);
            tableLayoutPanel1.Controls.Add(gbxCantidad, 1, 0);
            tableLayoutPanel1.Controls.Add(gbxMonedaACambiar, 2, 0);
            tableLayoutPanel1.Controls.Add(gbxResultado, 3, 0);
            tableLayoutPanel1.Controls.Add(btnLimpiar, 1, 1);
            tableLayoutPanel1.Location = new Point(1, 1);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 54.8672562F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            tableLayoutPanel1.Size = new Size(557, 89);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // gbxMonedaElegida
            // 
            gbxMonedaElegida.Controls.Add(cbxMonedaElegida);
            gbxMonedaElegida.Location = new Point(3, 3);
            gbxMonedaElegida.Name = "gbxMonedaElegida";
            gbxMonedaElegida.Size = new Size(139, 50);
            gbxMonedaElegida.TabIndex = 0;
            gbxMonedaElegida.TabStop = false;
            gbxMonedaElegida.Text = "Moneda Elegida";
            // 
            // cbxMonedaElegida
            // 
            cbxMonedaElegida.FormattingEnabled = true;
            cbxMonedaElegida.Location = new Point(6, 22);
            cbxMonedaElegida.Name = "cbxMonedaElegida";
            cbxMonedaElegida.Size = new Size(127, 23);
            cbxMonedaElegida.TabIndex = 0;
            // 
            // gbxCantidad
            // 
            gbxCantidad.Controls.Add(tbxCantidad);
            gbxCantidad.Location = new Point(148, 3);
            gbxCantidad.Name = "gbxCantidad";
            gbxCantidad.Size = new Size(146, 50);
            gbxCantidad.TabIndex = 1;
            gbxCantidad.TabStop = false;
            gbxCantidad.Text = "Cantidad";
            // 
            // tbxCantidad
            // 
            tbxCantidad.Location = new Point(6, 22);
            tbxCantidad.Name = "tbxCantidad";
            tbxCantidad.Size = new Size(134, 23);
            tbxCantidad.TabIndex = 0;
            // 
            // gbxMonedaACambiar
            // 
            gbxMonedaACambiar.Controls.Add(cbxMonedaACambiar);
            gbxMonedaACambiar.Location = new Point(300, 3);
            gbxMonedaACambiar.Name = "gbxMonedaACambiar";
            gbxMonedaACambiar.Size = new Size(136, 50);
            gbxMonedaACambiar.TabIndex = 2;
            gbxMonedaACambiar.TabStop = false;
            gbxMonedaACambiar.Text = "Moneda a cambiar";
            // 
            // cbxMonedaACambiar
            // 
            cbxMonedaACambiar.FormattingEnabled = true;
            cbxMonedaACambiar.Location = new Point(6, 22);
            cbxMonedaACambiar.Name = "cbxMonedaACambiar";
            cbxMonedaACambiar.Size = new Size(122, 23);
            cbxMonedaACambiar.TabIndex = 0;
            // 
            // gbxResultado
            // 
            gbxResultado.Controls.Add(lblResultado);
            gbxResultado.Location = new Point(442, 3);
            gbxResultado.Name = "gbxResultado";
            gbxResultado.Size = new Size(110, 50);
            gbxResultado.TabIndex = 3;
            gbxResultado.TabStop = false;
            gbxResultado.Text = "Resultado";
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(6, 25);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(0, 15);
            lblResultado.TabIndex = 0;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Anchor = AnchorStyles.None;
            btnLimpiar.AutoSize = true;
            btnLimpiar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnLimpiar.Location = new Point(192, 60);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(57, 25);
            btnLimpiar.TabIndex = 4;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // FormConversor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(565, 102);
            Controls.Add(tableLayoutPanel1);
            Name = "FormConversor";
            Text = "FormConversor";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            gbxMonedaElegida.ResumeLayout(false);
            gbxCantidad.ResumeLayout(false);
            gbxCantidad.PerformLayout();
            gbxMonedaACambiar.ResumeLayout(false);
            gbxResultado.ResumeLayout(false);
            gbxResultado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private GroupBox gbxMonedaElegida;
        private GroupBox gbxCantidad;
        private GroupBox gbxMonedaACambiar;
        private GroupBox gbxResultado;
        private ComboBox cbxMonedaElegida;
        private TextBox tbxCantidad;
        private ComboBox cbxMonedaACambiar;
        private BindingSource bindingSource1;
        private Label lblResultado;
        private Button btnLimpiar;
    }
}