namespace CapaPresentacion
{
    partial class FrmAsignaciones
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAsignaciones));
            cmbChofer = new ComboBox();
            cmbAutobus = new ComboBox();
            cmbRuta = new ComboBox();
            btnAsignar = new Button();
            dgvAsignaciones = new DataGridView();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvAsignaciones).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // cmbChofer
            // 
            cmbChofer.Anchor = AnchorStyles.Bottom;
            cmbChofer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbChofer.FormattingEnabled = true;
            cmbChofer.Location = new Point(2, 7);
            cmbChofer.Margin = new Padding(2, 2, 2, 2);
            cmbChofer.Name = "cmbChofer";
            cmbChofer.Size = new Size(224, 23);
            cmbChofer.TabIndex = 0;
            // 
            // cmbAutobus
            // 
            cmbAutobus.Anchor = AnchorStyles.Bottom;
            cmbAutobus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAutobus.FormattingEnabled = true;
            cmbAutobus.Location = new Point(230, 7);
            cmbAutobus.Margin = new Padding(2, 2, 2, 2);
            cmbAutobus.Name = "cmbAutobus";
            cmbAutobus.Size = new Size(224, 23);
            cmbAutobus.TabIndex = 1;
            // 
            // cmbRuta
            // 
            cmbRuta.Anchor = AnchorStyles.Bottom;
            cmbRuta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRuta.FormattingEnabled = true;
            cmbRuta.Location = new Point(458, 7);
            cmbRuta.Margin = new Padding(2, 2, 2, 2);
            cmbRuta.Name = "cmbRuta";
            cmbRuta.Size = new Size(225, 23);
            cmbRuta.TabIndex = 2;
            // 
            // btnAsignar
            // 
            btnAsignar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAsignar.BackColor = Color.Teal;
            btnAsignar.FlatAppearance.BorderSize = 0;
            btnAsignar.FlatStyle = FlatStyle.Flat;
            btnAsignar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAsignar.ForeColor = Color.White;
            btnAsignar.Image = Properties.Resources.Agregar;
            btnAsignar.Location = new Point(528, 111);
            btnAsignar.Margin = new Padding(2, 2, 2, 2);
            btnAsignar.Name = "btnAsignar";
            btnAsignar.Size = new Size(152, 32);
            btnAsignar.TabIndex = 3;
            btnAsignar.UseVisualStyleBackColor = false;
            btnAsignar.Click += btnAsignar_Click;
            // 
            // dgvAsignaciones
            // 
            dgvAsignaciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAsignaciones.Dock = DockStyle.Bottom;
            dgvAsignaciones.Location = new Point(0, 146);
            dgvAsignaciones.Margin = new Padding(2, 2, 2, 2);
            dgvAsignaciones.Name = "dgvAsignaciones";
            dgvAsignaciones.ReadOnly = true;
            dgvAsignaciones.RowHeadersWidth = 62;
            dgvAsignaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAsignaciones.Size = new Size(685, 120);
            dgvAsignaciones.TabIndex = 4;
            dgvAsignaciones.CellDoubleClick += dgvAsignaciones_CellDoubleClick;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Controls.Add(cmbChofer, 0, 0);
            tableLayoutPanel1.Controls.Add(cmbAutobus, 1, 0);
            tableLayoutPanel1.Controls.Add(cmbRuta, 2, 0);
            tableLayoutPanel1.Location = new Point(0, 34);
            tableLayoutPanel1.Margin = new Padding(2, 2, 2, 2);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(685, 32);
            tableLayoutPanel1.TabIndex = 5;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(label1, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Top;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Margin = new Padding(2, 2, 2, 2);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(685, 32);
            tableLayoutPanel2.TabIndex = 12;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(278, 7);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(128, 25);
            label1.TabIndex = 4;
            label1.Text = "Asignaciones";
            // 
            // FrmAsignaciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(685, 266);
            Controls.Add(tableLayoutPanel2);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(dgvAsignaciones);
            Controls.Add(btnAsignar);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2, 2, 2, 2);
            Name = "FrmAsignaciones";
            Text = "Control de Autobuses";
            ((System.ComponentModel.ISupportInitialize)dgvAsignaciones).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cmbChofer;
        private ComboBox cmbAutobus;
        private ComboBox cmbRuta;
        private Button btnAsignar;
        private DataGridView dgvAsignaciones;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private Label label1;
    }
}