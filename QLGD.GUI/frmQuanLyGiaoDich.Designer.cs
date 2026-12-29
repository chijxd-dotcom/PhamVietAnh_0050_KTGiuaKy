namespace QLGD.GUI
{
    partial class frmQuanLyGiaoDich
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cboSTK = new ComboBox();
            cboLoaiGD = new ComboBox();
            txtSoTien = new TextBox();
            dgvGiaoDich = new DataGridView();
            groupBox1 = new GroupBox();
            btnThem = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtNoiDung = new TextBox();
            menuStrip1 = new MenuStrip();
            chứcNăngToolStripMenuItem = new ToolStripMenuItem();
            cácGiaoDịchGửiTiềnToolStripMenuItem = new ToolStripMenuItem();
            sốDưCuốiKỳToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            xuấtBáoCáoToolStripMenuItem = new ToolStripMenuItem();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).BeginInit();
            groupBox1.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // cboSTK
            // 
            cboSTK.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSTK.FormattingEnabled = true;
            cboSTK.Location = new Point(147, 81);
            cboSTK.Name = "cboSTK";
            cboSTK.Size = new Size(261, 33);
            cboSTK.TabIndex = 0;
            // 
            // cboLoaiGD
            // 
            cboLoaiGD.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiGD.FormattingEnabled = true;
            cboLoaiGD.Location = new Point(147, 163);
            cboLoaiGD.Name = "cboLoaiGD";
            cboLoaiGD.Size = new Size(261, 33);
            cboLoaiGD.TabIndex = 1;
            // 
            // txtSoTien
            // 
            txtSoTien.Location = new Point(147, 247);
            txtSoTien.Name = "txtSoTien";
            txtSoTien.Size = new Size(204, 31);
            txtSoTien.TabIndex = 3;
            // 
            // dgvGiaoDich
            // 
            dgvGiaoDich.BackgroundColor = SystemColors.AppWorkspace;
            dgvGiaoDich.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGiaoDich.Location = new Point(472, 150);
            dgvGiaoDich.Name = "dgvGiaoDich";
            dgvGiaoDich.RowHeadersWidth = 62;
            dgvGiaoDich.Size = new Size(615, 485);
            dgvGiaoDich.TabIndex = 4;
            dgvGiaoDich.CellClick += dgvGiaoDich_CellClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtNoiDung);
            groupBox1.Controls.Add(cboSTK);
            groupBox1.Controls.Add(cboLoaiGD);
            groupBox1.Controls.Add(txtSoTien);
            groupBox1.Location = new Point(33, 136);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(433, 499);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông Tin Giao DỊch";
            // 
            // btnThem
            // 
            btnThem.Location = new Point(147, 427);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(112, 34);
            btnThem.TabIndex = 9;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click_1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 314);
            label4.Name = "label4";
            label4.Size = new Size(89, 25);
            label4.TabIndex = 8;
            label4.Text = "Nội Dung";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 247);
            label3.Name = "label3";
            label3.Size = new Size(74, 25);
            label3.TabIndex = 7;
            label3.Text = "Số Tiền:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 166);
            label2.Name = "label2";
            label2.Size = new Size(37, 25);
            label2.TabIndex = 6;
            label2.Text = "DG";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 81);
            label1.Name = "label1";
            label1.Size = new Size(57, 25);
            label1.TabIndex = 5;
            label1.Text = "Số TK";
            // 
            // txtNoiDung
            // 
            txtNoiDung.Location = new Point(147, 308);
            txtNoiDung.Multiline = true;
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.Size = new Size(261, 80);
            txtNoiDung.TabIndex = 4;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { chứcNăngToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1125, 33);
            menuStrip1.TabIndex = 6;
            menuStrip1.Text = "menuStrip1";
            // 
            // chứcNăngToolStripMenuItem
            // 
            chứcNăngToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cácGiaoDịchGửiTiềnToolStripMenuItem, sốDưCuốiKỳToolStripMenuItem, toolStripMenuItem2, xuấtBáoCáoToolStripMenuItem });
            chứcNăngToolStripMenuItem.Name = "chứcNăngToolStripMenuItem";
            chứcNăngToolStripMenuItem.Size = new Size(116, 29);
            chứcNăngToolStripMenuItem.Text = "Chức Năng";
            // 
            // cácGiaoDịchGửiTiềnToolStripMenuItem
            // 
            cácGiaoDịchGửiTiềnToolStripMenuItem.Name = "cácGiaoDịchGửiTiềnToolStripMenuItem";
            cácGiaoDịchGửiTiềnToolStripMenuItem.ShortcutKeys = Keys.F1;
            cácGiaoDịchGửiTiềnToolStripMenuItem.Size = new Size(316, 34);
            cácGiaoDịchGửiTiềnToolStripMenuItem.Text = "Các giao dịch gửi tiền";
            cácGiaoDịchGửiTiềnToolStripMenuItem.Click += cácGiaoDịchGửiTiềnToolStripMenuItem_Click;
            // 
            // sốDưCuốiKỳToolStripMenuItem
            // 
            sốDưCuốiKỳToolStripMenuItem.Name = "sốDưCuốiKỳToolStripMenuItem";
            sốDưCuốiKỳToolStripMenuItem.ShortcutKeys = Keys.F2;
            sốDưCuốiKỳToolStripMenuItem.Size = new Size(316, 34);
            sốDưCuốiKỳToolStripMenuItem.Text = "Số dư cuối kỳ";
            sốDưCuốiKỳToolStripMenuItem.Click += sốDưCuốiKỳToolStripMenuItem_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(313, 6);
            // 
            // xuấtBáoCáoToolStripMenuItem
            // 
            xuấtBáoCáoToolStripMenuItem.Name = "xuấtBáoCáoToolStripMenuItem";
            xuấtBáoCáoToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.R;
            xuấtBáoCáoToolStripMenuItem.Size = new Size(316, 34);
            xuấtBáoCáoToolStripMenuItem.Text = "Xuất báo cáo";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DodgerBlue;
            label5.Location = new Point(378, 69);
            label5.Name = "label5";
            label5.Size = new Size(343, 48);
            label5.TabIndex = 7;
            label5.Text = "Thông Tin Giao Dịch";
            // 
            // frmQuanLyGiaoDich
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1125, 669);
            Controls.Add(label5);
            Controls.Add(groupBox1);
            Controls.Add(dgvGiaoDich);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmQuanLyGiaoDich";
            Text = "Quản Lý Giao Dịch";
            Load += frmQuanLyGiaoDich_Load;
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboSTK;
        private ComboBox cboLoaiGD;
        private TextBox txtSoTien;
        private DataGridView dgvGiaoDich;
        private GroupBox groupBox1;
        private Label label1;
        private TextBox txtNoiDung;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button btnThem;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem chứcNăngToolStripMenuItem;
        private ToolStripMenuItem cácGiaoDịchGửiTiềnToolStripMenuItem;
        private ToolStripMenuItem sốDưCuốiKỳToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem2;
        private ToolStripMenuItem xuấtBáoCáoToolStripMenuItem;
        private Label label5;
    }
}
