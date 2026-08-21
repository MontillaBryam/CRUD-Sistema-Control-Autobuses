namespace CapaPresentacion
{
    partial class FrmAutobuses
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAutobuses));
            dgvAutobuses = new DataGridView();
            txtMarca = new TextBox();
            nudAnio = new NumericUpDown();
            txtModelo = new TextBox();
            txtPlaca = new TextBox();
            txtColor = new TextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnAgregar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            btnEditar = new Button();
            tableLayoutPanel2 = new TableLayoutPanel();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvAutobuses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAnio).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // dgvAutobuses
            // 
            dgvAutobuses.AllowUserToAddRows = false;
            dgvAutobuses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAutobuses.Dock = DockStyle.Bottom;
            dgvAutobuses.Location = new Point(0, 146);
            dgvAutobuses.Margin = new Padding(2);
            dgvAutobuses.MultiSelect = false;
            dgvAutobuses.Name = "dgvAutobuses";
            dgvAutobuses.ReadOnly = true;
            dgvAutobuses.RowHeadersWidth = 62;
            dgvAutobuses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAutobuses.Size = new Size(685, 120);
            dgvAutobuses.TabIndex = 0;
            dgvAutobuses.CellClick += dgvAutobuses_CellClick;
            // 
            // txtMarca
            // 
            txtMarca.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtMarca.BorderStyle = BorderStyle.None;
            txtMarca.Location = new Point(8, 41);
            txtMarca.Margin = new Padding(2);
            txtMarca.MaxLength = 50;
            txtMarca.Multiline = true;
            txtMarca.Name = "txtMarca";
            txtMarca.PlaceholderText = "Marca";
            txtMarca.Size = new Size(245, 30);
            txtMarca.TabIndex = 1;
            // 
            // nudAnio
            // 
            nudAnio.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            nudAnio.Location = new Point(507, 41);
            nudAnio.Margin = new Padding(2);
            nudAnio.Maximum = new decimal(new int[] { 1990, 0, 0, 0 });
            nudAnio.Minimum = new decimal(new int[] { 1990, 0, 0, 0 });
            nudAnio.Name = "nudAnio";
            nudAnio.Size = new Size(169, 23);
            nudAnio.TabIndex = 2;
            nudAnio.Value = new decimal(new int[] { 1990, 0, 0, 0 });
            // 
            // txtModelo
            // 
            txtModelo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtModelo.BorderStyle = BorderStyle.None;
            txtModelo.Location = new Point(8, 75);
            txtModelo.Margin = new Padding(2);
            txtModelo.MaxLength = 50;
            txtModelo.Multiline = true;
            txtModelo.Name = "txtModelo";
            txtModelo.PlaceholderText = "Modelo";
            txtModelo.Size = new Size(245, 30);
            txtModelo.TabIndex = 4;
            // 
            // txtPlaca
            // 
            txtPlaca.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtPlaca.BorderStyle = BorderStyle.None;
            txtPlaca.Location = new Point(258, 75);
            txtPlaca.Margin = new Padding(2);
            txtPlaca.MaxLength = 20;
            txtPlaca.Multiline = true;
            txtPlaca.Name = "txtPlaca";
            txtPlaca.PlaceholderText = "Placa";
            txtPlaca.Size = new Size(245, 30);
            txtPlaca.TabIndex = 5;
            // 
            // txtColor
            // 
            txtColor.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtColor.BorderStyle = BorderStyle.None;
            txtColor.Location = new Point(258, 41);
            txtColor.Margin = new Padding(2);
            txtColor.MaxLength = 50;
            txtColor.Multiline = true;
            txtColor.Name = "txtColor";
            txtColor.PlaceholderText = "Color";
            txtColor.Size = new Size(245, 30);
            txtColor.TabIndex = 6;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(btnAgregar, 0, 0);
            tableLayoutPanel1.Controls.Add(btnEliminar, 3, 0);
            tableLayoutPanel1.Controls.Add(btnLimpiar, 2, 0);
            tableLayoutPanel1.Controls.Add(btnEditar, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 110);
            tableLayoutPanel1.Margin = new Padding(2);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(685, 36);
            tableLayoutPanel1.TabIndex = 10;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.Teal;
            btnAgregar.Dock = DockStyle.Fill;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Image = Properties.Resources.Agregar;
            btnAgregar.Location = new Point(2, 2);
            btnAgregar.Margin = new Padding(2);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(167, 32);
            btnAgregar.TabIndex = 3;
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(192, 0, 0);
            btnEliminar.Dock = DockStyle.Fill;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Image = Properties.Resources.Eliminar;
            btnEliminar.Location = new Point(515, 2);
            btnEliminar.Margin = new Padding(2);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(168, 32);
            btnEliminar.TabIndex = 7;
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.Teal;
            btnLimpiar.Dock = DockStyle.Fill;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Image = Properties.Resources.Limpiar;
            btnLimpiar.Location = new Point(344, 2);
            btnLimpiar.Margin = new Padding(2);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(167, 32);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.Teal;
            btnEditar.Dock = DockStyle.Fill;
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditar.ForeColor = Color.White;
            btnEditar.Image = Properties.Resources.Editar;
            btnEditar.Location = new Point(173, 2);
            btnEditar.Margin = new Padding(2);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(167, 32);
            btnEditar.TabIndex = 6;
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(label1, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Top;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Margin = new Padding(2);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(685, 32);
            tableLayoutPanel2.TabIndex = 11;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(289, 7);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(106, 25);
            label1.TabIndex = 4;
            label1.Text = "Autobuses";
            // 
            // FrmAutobuses
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(685, 266);
            Controls.Add(tableLayoutPanel2);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(txtColor);
            Controls.Add(txtPlaca);
            Controls.Add(txtModelo);
            Controls.Add(nudAnio);
            Controls.Add(txtMarca);
            Controls.Add(dgvAutobuses);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2);
            Name = "FrmAutobuses";
            Text = "Control de Autobuses";
            ((System.ComponentModel.ISupportInitialize)dgvAutobuses).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAnio).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvAutobuses;
        private TextBox txtMarca;
        private NumericUpDown nudAnio;
        private TextBox txtModelo;
        private TextBox txtPlaca;
        private TextBox txtColor;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnAgregar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private Button btnEditar;
        private TableLayoutPanel tableLayoutPanel2;
        private Label label1;
    }
}