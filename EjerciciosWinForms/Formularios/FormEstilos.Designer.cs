namespace EjerciciosWinForms.Formularios
{
    partial class FormEstilos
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
            tableLayoutPanel1 = new TableLayoutPanel();
            gbxFuentes = new GroupBox();
            cbxFuente = new ComboBox();
            gbxEfectos = new GroupBox();
            btnColorFondo = new Button();
            btnColorTexto = new Button();
            clbEfectos = new CheckedListBox();
            gbxTamanoEstilos = new GroupBox();
            cbxEstilos = new ComboBox();
            cbxTamano = new ComboBox();
            tbxMuestra = new TextBox();
            btnAceptar = new Button();
            btnCancelar = new Button();
            colorDialogFondo = new ColorDialog();
            colorDialogTexto = new ColorDialog();
            tableLayoutPanel1.SuspendLayout();
            gbxFuentes.SuspendLayout();
            gbxEfectos.SuspendLayout();
            gbxTamanoEstilos.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37.2188148F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62.7811852F));
            tableLayoutPanel1.Controls.Add(gbxFuentes, 0, 0);
            tableLayoutPanel1.Controls.Add(gbxEfectos, 0, 1);
            tableLayoutPanel1.Controls.Add(gbxTamanoEstilos, 1, 0);
            tableLayoutPanel1.Controls.Add(tbxMuestra, 1, 1);
            tableLayoutPanel1.Location = new Point(12, 12);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 38.91892F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 61.08108F));
            tableLayoutPanel1.Size = new Size(489, 186);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // gbxFuentes
            // 
            gbxFuentes.Controls.Add(cbxFuente);
            gbxFuentes.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbxFuentes.Location = new Point(3, 3);
            gbxFuentes.Name = "gbxFuentes";
            gbxFuentes.Size = new Size(170, 66);
            gbxFuentes.TabIndex = 1;
            gbxFuentes.TabStop = false;
            gbxFuentes.Text = "Elige Fuente";
            // 
            // cbxFuente
            // 
            cbxFuente.FormattingEnabled = true;
            cbxFuente.Location = new Point(6, 29);
            cbxFuente.Name = "cbxFuente";
            cbxFuente.Size = new Size(158, 23);
            cbxFuente.TabIndex = 0;
            // 
            // gbxEfectos
            // 
            gbxEfectos.Controls.Add(btnColorFondo);
            gbxEfectos.Controls.Add(btnColorTexto);
            gbxEfectos.Controls.Add(clbEfectos);
            gbxEfectos.Location = new Point(3, 75);
            gbxEfectos.Name = "gbxEfectos";
            gbxEfectos.Size = new Size(170, 107);
            gbxEfectos.TabIndex = 4;
            gbxEfectos.TabStop = false;
            gbxEfectos.Text = "Efectos";
            // 
            // btnColorFondo
            // 
            btnColorFondo.Location = new Point(89, 68);
            btnColorFondo.Name = "btnColorFondo";
            btnColorFondo.Size = new Size(75, 23);
            btnColorFondo.TabIndex = 2;
            btnColorFondo.Text = "Fondo";
            btnColorFondo.UseVisualStyleBackColor = true;
            btnColorFondo.Click += btnColorFondoTicket_Click;
            // 
            // btnColorTexto
            // 
            btnColorTexto.Location = new Point(6, 68);
            btnColorTexto.Name = "btnColorTexto";
            btnColorTexto.Size = new Size(75, 23);
            btnColorTexto.TabIndex = 1;
            btnColorTexto.Text = "Color Texto";
            btnColorTexto.UseVisualStyleBackColor = true;
            btnColorTexto.Click += btnColorTextoTicket_Click;
            // 
            // clbEfectos
            // 
            clbEfectos.FormattingEnabled = true;
            clbEfectos.Items.AddRange(new object[] { "Subrayado", "Tachado" });
            clbEfectos.Location = new Point(6, 22);
            clbEfectos.Name = "clbEfectos";
            clbEfectos.Size = new Size(158, 40);
            clbEfectos.TabIndex = 0;
            // 
            // gbxTamanoEstilos
            // 
            gbxTamanoEstilos.Controls.Add(cbxEstilos);
            gbxTamanoEstilos.Controls.Add(cbxTamano);
            gbxTamanoEstilos.Location = new Point(185, 3);
            gbxTamanoEstilos.Name = "gbxTamanoEstilos";
            gbxTamanoEstilos.Size = new Size(301, 66);
            gbxTamanoEstilos.TabIndex = 5;
            gbxTamanoEstilos.TabStop = false;
            gbxTamanoEstilos.Text = "Tamaño y estilos";
            // 
            // cbxEstilos
            // 
            cbxEstilos.FormattingEnabled = true;
            cbxEstilos.Location = new Point(98, 29);
            cbxEstilos.Name = "cbxEstilos";
            cbxEstilos.Size = new Size(161, 23);
            cbxEstilos.TabIndex = 1;
            // 
            // cbxTamano
            // 
            cbxTamano.FormattingEnabled = true;
            cbxTamano.Location = new Point(6, 29);
            cbxTamano.Name = "cbxTamano";
            cbxTamano.Size = new Size(68, 23);
            cbxTamano.TabIndex = 0;
            // 
            // tbxMuestra
            // 
            tbxMuestra.Location = new Point(185, 75);
            tbxMuestra.Multiline = true;
            tbxMuestra.Name = "tbxMuestra";
            tbxMuestra.Size = new Size(301, 107);
            tbxMuestra.TabIndex = 5;
            tbxMuestra.Text = "Texto de Prueba para impreesión\r\nRefugio 26 Exploradores\r\n23/24/25\r\n";
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(197, 209);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(140, 23);
            btnAceptar.TabIndex = 1;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(359, 209);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(139, 23);
            btnCancelar.TabIndex = 2;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // FormEstilos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(516, 244);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(tableLayoutPanel1);
            Name = "FormEstilos";
            Text = "FormEstilos";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            gbxFuentes.ResumeLayout(false);
            gbxEfectos.ResumeLayout(false);
            gbxTamanoEstilos.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private ComboBox cbxFuente;
        private GroupBox gbxFuentes;
        private GroupBox gbxEfectos;
        private CheckedListBox clbEfectos;
        private TextBox tbxMuestra;
        private GroupBox gbxTamanoEstilos;
        private ComboBox cbxTamano;
        private ComboBox cbxEstilos;
        private Button btnColorFondo;
        private Button btnColorTexto;
        private Button btnAceptar;
        private Button btnCancelar;
        private ColorDialog colorDialogFondo;
        private ColorDialog colorDialogTexto;
    }
}