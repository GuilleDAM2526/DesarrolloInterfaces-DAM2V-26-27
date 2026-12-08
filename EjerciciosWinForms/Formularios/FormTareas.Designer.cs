namespace EjerciciosWinForms.Formularios
{
    partial class FormTareas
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
            groupBox1 = new GroupBox();
            lblTareasAbandonadas = new Label();
            lblTareasCompletadas = new Label();
            btnTareaCompletada = new Button();
            lblSeleccionado = new Label();
            lblNuevaTarea = new Label();
            lblTareasPendientes = new Label();
            tbxTareaSeleccionada = new TextBox();
            tbxTarea = new TextBox();
            btnAbandonarTarea = new Button();
            btnAnadir = new Button();
            lbxTareas = new ListBox();
            btnSalir = new Button();
            tbcPestañas = new TabControl();
            tbpTareas = new TabPage();
            tabPage2 = new TabPage();
            tableLayoutPanel2 = new TableLayoutPanel();
            btnInsertar = new Button();
            btnEliminar = new Button();
            clbMeses = new CheckedListBox();
            lbxInsertados = new ListBox();
            tabPage3 = new TabPage();
            tableLayoutPanel1.SuspendLayout();
            groupBox1.SuspendLayout();
            tbcPestañas.SuspendLayout();
            tbpTareas.SuspendLayout();
            tabPage2.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 344F));
            tableLayoutPanel1.Controls.Add(groupBox1, 1, 0);
            tableLayoutPanel1.Controls.Add(lbxTareas, 0, 0);
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tableLayoutPanel1.Size = new Size(784, 442);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblTareasAbandonadas);
            groupBox1.Controls.Add(lblTareasCompletadas);
            groupBox1.Controls.Add(btnTareaCompletada);
            groupBox1.Controls.Add(lblSeleccionado);
            groupBox1.Controls.Add(lblNuevaTarea);
            groupBox1.Controls.Add(lblTareasPendientes);
            groupBox1.Controls.Add(tbxTareaSeleccionada);
            groupBox1.Controls.Add(tbxTarea);
            groupBox1.Controls.Add(btnAbandonarTarea);
            groupBox1.Controls.Add(btnAnadir);
            groupBox1.Location = new Point(443, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(338, 391);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // lblTareasAbandonadas
            // 
            lblTareasAbandonadas.AutoSize = true;
            lblTareasAbandonadas.Location = new Point(13, 350);
            lblTareasAbandonadas.Name = "lblTareasAbandonadas";
            lblTareasAbandonadas.Size = new Size(127, 15);
            lblTareasAbandonadas.TabIndex = 9;
            lblTareasAbandonadas.Text = "Tareas Abandonadas: 0";
            // 
            // lblTareasCompletadas
            // 
            lblTareasCompletadas.AutoSize = true;
            lblTareasCompletadas.Location = new Point(13, 319);
            lblTareasCompletadas.Name = "lblTareasCompletadas";
            lblTareasCompletadas.Size = new Size(124, 15);
            lblTareasCompletadas.TabIndex = 8;
            lblTareasCompletadas.Text = "Tareas Completadas: 0";
            // 
            // btnTareaCompletada
            // 
            btnTareaCompletada.Location = new Point(104, 226);
            btnTareaCompletada.Name = "btnTareaCompletada";
            btnTareaCompletada.Size = new Size(125, 23);
            btnTareaCompletada.TabIndex = 7;
            btnTareaCompletada.Text = "Tarea Completada";
            btnTareaCompletada.UseVisualStyleBackColor = true;
            btnTareaCompletada.Click += btnCompletarTarea_Click;
            // 
            // lblSeleccionado
            // 
            lblSeleccionado.AutoSize = true;
            lblSeleccionado.Location = new Point(13, 136);
            lblSeleccionado.Name = "lblSeleccionado";
            lblSeleccionado.Size = new Size(105, 15);
            lblSeleccionado.TabIndex = 6;
            lblSeleccionado.Text = "Tarea seleccionada";
            // 
            // lblNuevaTarea
            // 
            lblNuevaTarea.AutoSize = true;
            lblNuevaTarea.Location = new Point(13, 34);
            lblNuevaTarea.Name = "lblNuevaTarea";
            lblNuevaTarea.Size = new Size(73, 15);
            lblNuevaTarea.TabIndex = 5;
            lblNuevaTarea.Text = "Nueva tarea:";
            // 
            // lblTareasPendientes
            // 
            lblTareasPendientes.AutoSize = true;
            lblTareasPendientes.Location = new Point(13, 287);
            lblTareasPendientes.Name = "lblTareasPendientes";
            lblTareasPendientes.Size = new Size(103, 15);
            lblTareasPendientes.TabIndex = 4;
            lblTareasPendientes.Text = "Tareas pendientes:";
            // 
            // tbxTareaSeleccionada
            // 
            tbxTareaSeleccionada.Anchor = AnchorStyles.None;
            tbxTareaSeleccionada.Location = new Point(13, 161);
            tbxTareaSeleccionada.Margin = new Padding(10);
            tbxTareaSeleccionada.Name = "tbxTareaSeleccionada";
            tbxTareaSeleccionada.ReadOnly = true;
            tbxTareaSeleccionada.Size = new Size(312, 23);
            tbxTareaSeleccionada.TabIndex = 3;
            // 
            // tbxTarea
            // 
            tbxTarea.Anchor = AnchorStyles.None;
            tbxTarea.Location = new Point(13, 59);
            tbxTarea.Margin = new Padding(10);
            tbxTarea.Name = "tbxTarea";
            tbxTarea.PlaceholderText = "Añade una tarea...";
            tbxTarea.Size = new Size(312, 23);
            tbxTarea.TabIndex = 1;
            // 
            // btnAbandonarTarea
            // 
            btnAbandonarTarea.Anchor = AnchorStyles.None;
            btnAbandonarTarea.Location = new Point(106, 197);
            btnAbandonarTarea.Name = "btnAbandonarTarea";
            btnAbandonarTarea.Size = new Size(123, 23);
            btnAbandonarTarea.TabIndex = 2;
            btnAbandonarTarea.Text = "Abandonar Tarea";
            btnAbandonarTarea.UseVisualStyleBackColor = true;
            btnAbandonarTarea.Click += btnAbandonarTarea_Click;
            // 
            // btnAnadir
            // 
            btnAnadir.Anchor = AnchorStyles.None;
            btnAnadir.Location = new Point(106, 95);
            btnAnadir.Name = "btnAnadir";
            btnAnadir.Size = new Size(123, 23);
            btnAnadir.TabIndex = 0;
            btnAnadir.Text = "Añadir tarea";
            btnAnadir.UseVisualStyleBackColor = true;
            btnAnadir.Click += btnAnadir_Click;
            // 
            // lbxTareas
            // 
            lbxTareas.FormattingEnabled = true;
            lbxTareas.Location = new Point(3, 3);
            lbxTareas.Name = "lbxTareas";
            lbxTareas.Size = new Size(434, 364);
            lbxTareas.TabIndex = 4;
            lbxTareas.SelectedIndexChanged += lbxTareas_SelectedIndex;
            // 
            // btnSalir
            // 
            btnSalir.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnSalir.Location = new Point(447, 482);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(338, 39);
            btnSalir.TabIndex = 5;
            btnSalir.Text = "Salir del formulario";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // tbcPestañas
            // 
            tbcPestañas.Controls.Add(tbpTareas);
            tbcPestañas.Controls.Add(tabPage2);
            tbcPestañas.Controls.Add(tabPage3);
            tbcPestañas.Location = new Point(0, 0);
            tbcPestañas.Name = "tbcPestañas";
            tbcPestañas.SelectedIndex = 0;
            tbcPestañas.Size = new Size(798, 476);
            tbcPestañas.TabIndex = 4;
            // 
            // tbpTareas
            // 
            tbpTareas.Controls.Add(tableLayoutPanel1);
            tbpTareas.Location = new Point(4, 24);
            tbpTareas.Name = "tbpTareas";
            tbpTareas.Padding = new Padding(3);
            tbpTareas.Size = new Size(790, 448);
            tbpTareas.TabIndex = 0;
            tbpTareas.Text = "Tareas";
            tbpTareas.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(tableLayoutPanel2);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(790, 448);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.BackColor = Color.WhiteSmoke;
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(btnInsertar, 0, 1);
            tableLayoutPanel2.Controls.Add(btnEliminar, 1, 1);
            tableLayoutPanel2.Controls.Add(clbMeses, 0, 0);
            tableLayoutPanel2.Controls.Add(lbxInsertados, 1, 0);
            tableLayoutPanel2.Location = new Point(0, 3);
            tableLayoutPanel2.Margin = new Padding(10);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 87.10407F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 12.8959274F));
            tableLayoutPanel2.Size = new Size(787, 442);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // btnInsertar
            // 
            btnInsertar.Anchor = AnchorStyles.None;
            btnInsertar.Location = new Point(121, 402);
            btnInsertar.Name = "btnInsertar";
            btnInsertar.Size = new Size(151, 23);
            btnInsertar.TabIndex = 0;
            btnInsertar.Text = "Insertar meses marcados";
            btnInsertar.UseVisualStyleBackColor = true;
            btnInsertar.Click += btnInsertar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Anchor = AnchorStyles.None;
            btnEliminar.Location = new Point(516, 402);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(147, 23);
            btnEliminar.TabIndex = 1;
            btnEliminar.Text = "Eliminar selección";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // clbMeses
            // 
            clbMeses.Anchor = AnchorStyles.None;
            clbMeses.Font = new Font("Segoe UI", 12F);
            clbMeses.FormattingEnabled = true;
            clbMeses.Items.AddRange(new object[] { "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre" });
            clbMeses.Location = new Point(20, 22);
            clbMeses.Margin = new Padding(20);
            clbMeses.Name = "clbMeses";
            clbMeses.Size = new Size(353, 340);
            clbMeses.TabIndex = 2;
            // 
            // lbxInsertados
            // 
            lbxInsertados.Anchor = AnchorStyles.None;
            lbxInsertados.FormattingEnabled = true;
            lbxInsertados.Location = new Point(413, 25);
            lbxInsertados.Margin = new Padding(20);
            lbxInsertados.Name = "lbxInsertados";
            lbxInsertados.Size = new Size(354, 334);
            lbxInsertados.TabIndex = 3;
            // 
            // tabPage3
            // 
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(790, 448);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "tabPage3";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // FormTareas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 543);
            Controls.Add(tbcPestañas);
            Controls.Add(btnSalir);
            Name = "FormTareas";
            Text = "FormTareas";
            tableLayoutPanel1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            tbcPestañas.ResumeLayout(false);
            tbpTareas.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Button btnAnadir;
        private TextBox tbxTarea;
        private Button btnAbandonarTarea;
        private GroupBox groupBox1;
        private Label lblTareasPendientes;
        private TextBox tbxTareaSeleccionada;
        private TabControl tbcPestañas;
        private TabPage tbpTareas;
        private TabPage tabPage2;
        private ListBox lbxTareas;
        private Button btnSalir;
        private Label lblNuevaTarea;
        private Label lblSeleccionado;
        private Button btnTareaCompletada;
        private Label lblTareasCompletadas;
        private Label lblTareasAbandonadas;
        private TabPage tabPage3;
        private TableLayoutPanel tableLayoutPanel2;
        private Button btnInsertar;
        private Button btnEliminar;
        private CheckedListBox clbMeses;
        private ListBox lbxInsertados;
    }
}