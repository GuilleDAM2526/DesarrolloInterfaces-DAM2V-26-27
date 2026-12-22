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
            gbxEstilo = new GroupBox();
            comboBox1 = new ComboBox();
            gbxTamano = new GroupBox();
            comboBox2 = new ComboBox();
            gbxEfectos = new GroupBox();
            checkedListBox1 = new CheckedListBox();
            tableLayoutPanel1.SuspendLayout();
            gbxFuentes.SuspendLayout();
            gbxEstilo.SuspendLayout();
            gbxTamano.SuspendLayout();
            gbxEfectos.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 61.5916939F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38.4083061F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 89F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tableLayoutPanel1.Controls.Add(gbxFuentes, 0, 0);
            tableLayoutPanel1.Controls.Add(gbxEstilo, 1, 0);
            tableLayoutPanel1.Controls.Add(gbxTamano, 2, 0);
            tableLayoutPanel1.Controls.Add(gbxEfectos, 3, 0);
            tableLayoutPanel1.Location = new Point(12, 12);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 65.51724F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 34.4827576F));
            tableLayoutPanel1.Size = new Size(489, 116);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // gbxFuentes
            // 
            gbxFuentes.Controls.Add(cbxFuente);
            gbxFuentes.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbxFuentes.Location = new Point(3, 3);
            gbxFuentes.Name = "gbxFuentes";
            gbxFuentes.Size = new Size(170, 68);
            gbxFuentes.TabIndex = 1;
            gbxFuentes.TabStop = false;
            gbxFuentes.Text = "Elige Fuente";
            // 
            // cbxFuente
            // 
            cbxFuente.FormattingEnabled = true;
            cbxFuente.Location = new Point(6, 29);
            cbxFuente.Name = "cbxFuente";
            cbxFuente.Size = new Size(158, 29);
            cbxFuente.TabIndex = 0;
            // 
            // gbxEstilo
            // 
            gbxEstilo.Controls.Add(comboBox1);
            gbxEstilo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbxEstilo.Location = new Point(181, 3);
            gbxEstilo.Name = "gbxEstilo";
            gbxEstilo.Size = new Size(105, 68);
            gbxEstilo.TabIndex = 2;
            gbxEstilo.TabStop = false;
            gbxEstilo.Text = "Elige Estilo";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(6, 29);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(95, 29);
            comboBox1.TabIndex = 0;
            // 
            // gbxTamano
            // 
            gbxTamano.Controls.Add(comboBox2);
            gbxTamano.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbxTamano.Location = new Point(292, 3);
            gbxTamano.Name = "gbxTamano";
            gbxTamano.Size = new Size(82, 68);
            gbxTamano.TabIndex = 3;
            gbxTamano.TabStop = false;
            gbxTamano.Text = "Tamaño";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "8", "9", "10", "12", "14", "16" });
            comboBox2.Location = new Point(6, 29);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(70, 29);
            comboBox2.TabIndex = 0;
            // 
            // gbxEfectos
            // 
            gbxEfectos.Controls.Add(checkedListBox1);
            gbxEfectos.Location = new Point(381, 3);
            gbxEfectos.Name = "gbxEfectos";
            gbxEfectos.Size = new Size(104, 68);
            gbxEfectos.TabIndex = 4;
            gbxEfectos.TabStop = false;
            gbxEfectos.Text = "Efectos";
            // 
            // checkedListBox1
            // 
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Items.AddRange(new object[] { "Subrayado", "Tachado" });
            checkedListBox1.Location = new Point(6, 22);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(90, 40);
            checkedListBox1.TabIndex = 0;
            // 
            // FormEstilos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 316);
            Controls.Add(tableLayoutPanel1);
            Name = "FormEstilos";
            Text = "FormEstilos";
            tableLayoutPanel1.ResumeLayout(false);
            gbxFuentes.ResumeLayout(false);
            gbxEstilo.ResumeLayout(false);
            gbxTamano.ResumeLayout(false);
            gbxEfectos.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private ComboBox cbxFuente;
        private GroupBox gbxFuentes;
        private GroupBox gbxEstilo;
        private ComboBox comboBox1;
        private GroupBox gbxTamano;
        private ComboBox comboBox2;
        private GroupBox gbxEfectos;
        private CheckedListBox checkedListBox1;
    }
}