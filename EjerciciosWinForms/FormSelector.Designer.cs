using System.Drawing;   

namespace EjerciciosWinForms;

partial class FormSelector
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitulo = null!;
    private ListBox lstFormularios = null!;
    private Button btnEjecutar = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitulo = new Label();
        lstFormularios = new ListBox();
        btnEjecutar = new Button();
        SuspendLayout();lblTitulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold); 

        // lblTitulo
        lblTitulo.AutoSize = true;
        lblTitulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTitulo.Location = new Point(16, 15);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(245, 19);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "Selecciona un formulario para abrir:";

        // lstFormularios
        lstFormularios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstFormularios.Font = new Font("Segoe UI", 10F);
        lstFormularios.FormattingEnabled = true;
        lstFormularios.ItemHeight = 17;
        lstFormularios.Location = new Point(16, 44);
        lstFormularios.Name = "lstFormularios";
        lstFormularios.Size = new Size(412, 210);
        lstFormularios.TabIndex = 1;
        lstFormularios.DoubleClick += lstFormularios_DoubleClick;

        // btnEjecutar
        btnEjecutar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        btnEjecutar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnEjecutar.Location = new Point(16, 268);
        btnEjecutar.Name = "btnEjecutar";
        btnEjecutar.Size = new Size(412, 38);
        btnEjecutar.TabIndex = 2;
        btnEjecutar.Text = "Abrir formulario";
        btnEjecutar.UseVisualStyleBackColor = true;
        btnEjecutar.Click += btnEjecutar_Click;

        // FormSelector
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(444, 322);
        Controls.Add(btnEjecutar);
        Controls.Add(lstFormularios);
        Controls.Add(lblTitulo);
        MinimumSize = new Size(340, 260);
        Name = "FormSelector";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Selector de ejercicios WinForms";
        ResumeLayout(false);
        PerformLayout();
    }
}