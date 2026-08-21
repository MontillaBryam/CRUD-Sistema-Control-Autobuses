namespace CapaPresentacion
{
    partial class FrmPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPrincipal));
            lblUsuario = new Label();
            btnChoferes = new Button();
            btnAutobuses = new Button();
            btnRutas = new Button();
            btnAsignaciones = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // lblUsuario
            // 
            lblUsuario.Anchor = AnchorStyles.Top;
            lblUsuario.AutoSize = true;
            lblUsuario.BackColor = SystemColors.ControlDark;
            lblUsuario.FlatStyle = FlatStyle.Popup;
            lblUsuario.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsuario.ForeColor = Color.Black;
            lblUsuario.Location = new Point(323, 0);
            lblUsuario.Margin = new Padding(2, 0, 2, 0);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(38, 15);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "label1";
            // 
            // btnChoferes
            // 
            btnChoferes.Anchor = AnchorStyles.None;
            btnChoferes.BackColor = Color.Teal;
            btnChoferes.FlatAppearance.BorderSize = 0;
            btnChoferes.FlatStyle = FlatStyle.Flat;
            btnChoferes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnChoferes.ForeColor = Color.White;
            btnChoferes.Location = new Point(188, 2);
            btnChoferes.Margin = new Padding(2, 2, 2, 2);
            btnChoferes.Name = "btnChoferes";
            btnChoferes.Size = new Size(308, 46);
            btnChoferes.TabIndex = 2;
            btnChoferes.Text = "Gestionar Choferes";
            btnChoferes.UseVisualStyleBackColor = false;
            btnChoferes.Click += btnChoferes_Click;
            // 
            // btnAutobuses
            // 
            btnAutobuses.Anchor = AnchorStyles.None;
            btnAutobuses.BackColor = Color.Teal;
            btnAutobuses.FlatAppearance.BorderSize = 0;
            btnAutobuses.FlatStyle = FlatStyle.Flat;
            btnAutobuses.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAutobuses.ForeColor = Color.White;
            btnAutobuses.Location = new Point(188, 52);
            btnAutobuses.Margin = new Padding(2, 2, 2, 2);
            btnAutobuses.Name = "btnAutobuses";
            btnAutobuses.Size = new Size(308, 46);
            btnAutobuses.TabIndex = 3;
            btnAutobuses.Text = "Gestionar Autobuses";
            btnAutobuses.UseVisualStyleBackColor = false;
            btnAutobuses.Click += btnAutobuses_Click;
            // 
            // btnRutas
            // 
            btnRutas.Anchor = AnchorStyles.None;
            btnRutas.BackColor = Color.Teal;
            btnRutas.FlatAppearance.BorderSize = 0;
            btnRutas.FlatStyle = FlatStyle.Flat;
            btnRutas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRutas.ForeColor = Color.White;
            btnRutas.Location = new Point(188, 102);
            btnRutas.Margin = new Padding(2, 2, 2, 2);
            btnRutas.Name = "btnRutas";
            btnRutas.Size = new Size(308, 46);
            btnRutas.TabIndex = 4;
            btnRutas.Text = "Gestionar Rutas";
            btnRutas.UseVisualStyleBackColor = false;
            btnRutas.Click += btnRutas_Click;
            // 
            // btnAsignaciones
            // 
            btnAsignaciones.Anchor = AnchorStyles.None;
            btnAsignaciones.BackColor = Color.Teal;
            btnAsignaciones.FlatAppearance.BorderSize = 0;
            btnAsignaciones.FlatStyle = FlatStyle.Flat;
            btnAsignaciones.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAsignaciones.ForeColor = Color.White;
            btnAsignaciones.Location = new Point(188, 152);
            btnAsignaciones.Margin = new Padding(2, 2, 2, 2);
            btnAsignaciones.Name = "btnAsignaciones";
            btnAsignaciones.Size = new Size(308, 47);
            btnAsignaciones.TabIndex = 5;
            btnAsignaciones.Text = "Gestionar Asignaciones";
            btnAsignaciones.UseVisualStyleBackColor = false;
            btnAsignaciones.Click += btnAsignaciones_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(btnChoferes, 0, 0);
            tableLayoutPanel1.Controls.Add(btnAutobuses, 0, 1);
            tableLayoutPanel1.Controls.Add(btnAsignaciones, 0, 3);
            tableLayoutPanel1.Controls.Add(btnRutas, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Top;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(2, 2, 2, 2);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Size = new Size(685, 202);
            tableLayoutPanel1.TabIndex = 6;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.BackColor = SystemColors.Control;
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(lblUsuario, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Bottom;
            tableLayoutPanel2.Location = new Point(0, 236);
            tableLayoutPanel2.Margin = new Padding(2, 2, 2, 2);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(685, 30);
            tableLayoutPanel2.TabIndex = 7;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(685, 266);
            Controls.Add(tableLayoutPanel2);
            Controls.Add(tableLayoutPanel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2, 2, 2, 2);
            Name = "FrmPrincipal";
            Text = "Control de Autobuses";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label lblUsuario;
        private Button btnChoferes;
        private Button btnAutobuses;
        private Button btnRutas;
        private Button btnAsignaciones;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
    }
}