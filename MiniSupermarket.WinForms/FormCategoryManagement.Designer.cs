namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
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
            dgvCategories = new DataGridView();
            txtId = new TextBox();
            txtCategoryName = new TextBox();
            txtDescription = new TextBox();
            txtKeyword = new TextBox();
            taidulieu = new Button();
            them = new Button();
            sua = new Button();
            xoa = new Button();
            search = new Button();
            madanhmuc = new Label();
            tendanhmuc = new Label();
            mota = new Label();
            timkiem = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();
            // 
            // dgvCategories
            // 
            dgvCategories.AccessibleName = "";
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new Point(12, 42);
            dgvCategories.Name = "dgvCategories";
            dgvCategories.RowHeadersWidth = 51;
            dgvCategories.Size = new Size(776, 475);
            dgvCategories.TabIndex = 0;
            // 
            // txtId
            // 
            txtId.Location = new Point(140, 113);
            txtId.Name = "txtId";
            txtId.Size = new Size(125, 27);
            txtId.TabIndex = 1;
            txtId.TextChanged += textBox1_TextChanged;
            // 
            // txtCategoryName
            // 
            txtCategoryName.Location = new Point(272, 111);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(125, 27);
            txtCategoryName.TabIndex = 2;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(140, 189);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(125, 27);
            txtDescription.TabIndex = 3;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(283, 189);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(125, 27);
            txtKeyword.TabIndex = 4;
            // 
            // taidulieu
            // 
            taidulieu.Location = new Point(629, 111);
            taidulieu.Name = "taidulieu";
            taidulieu.Size = new Size(94, 29);
            taidulieu.TabIndex = 5;
            taidulieu.Text = "button1";
            taidulieu.UseVisualStyleBackColor = true;
            // 
            // them
            // 
            them.Location = new Point(620, 215);
            them.Name = "them";
            them.Size = new Size(94, 29);
            them.TabIndex = 6;
            them.Text = "button2";
            them.UseVisualStyleBackColor = true;
            // 
            // sua
            // 
            sua.Location = new Point(626, 315);
            sua.Name = "sua";
            sua.Size = new Size(94, 29);
            sua.TabIndex = 7;
            sua.Text = "button3";
            sua.UseVisualStyleBackColor = true;
            // 
            // xoa
            // 
            xoa.Location = new Point(483, 387);
            xoa.Name = "xoa";
            xoa.Size = new Size(94, 29);
            xoa.TabIndex = 8;
            xoa.Text = "button4";
            xoa.UseVisualStyleBackColor = true;
            // 
            // search
            // 
            search.Location = new Point(694, 387);
            search.Name = "search";
            search.Size = new Size(94, 29);
            search.TabIndex = 9;
            search.Text = "button5";
            search.UseVisualStyleBackColor = true;
            // 
            // madanhmuc
            // 
            madanhmuc.AutoSize = true;
            madanhmuc.Location = new Point(140, 296);
            madanhmuc.Name = "madanhmuc";
            madanhmuc.Size = new Size(50, 20);
            madanhmuc.TabIndex = 10;
            madanhmuc.Text = "label1";
            // 
            // tendanhmuc
            // 
            tendanhmuc.AutoSize = true;
            tendanhmuc.Location = new Point(283, 296);
            tendanhmuc.Name = "tendanhmuc";
            tendanhmuc.Size = new Size(50, 20);
            tendanhmuc.TabIndex = 11;
            tendanhmuc.Text = "label2";
            // 
            // mota
            // 
            mota.AutoSize = true;
            mota.Location = new Point(140, 378);
            mota.Name = "mota";
            mota.Size = new Size(50, 20);
            mota.TabIndex = 12;
            mota.Text = "label3";
            // 
            // timkiem
            // 
            timkiem.AutoSize = true;
            timkiem.Location = new Point(283, 366);
            timkiem.Name = "timkiem";
            timkiem.Size = new Size(50, 20);
            timkiem.TabIndex = 13;
            timkiem.Text = "label4";
            // 
            // FormCategoryManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 541);
            Controls.Add(timkiem);
            Controls.Add(mota);
            Controls.Add(tendanhmuc);
            Controls.Add(madanhmuc);
            Controls.Add(search);
            Controls.Add(xoa);
            Controls.Add(sua);
            Controls.Add(them);
            Controls.Add(taidulieu);
            Controls.Add(txtKeyword);
            Controls.Add(txtDescription);
            Controls.Add(txtCategoryName);
            Controls.Add(txtId);
            Controls.Add(dgvCategories);
            Name = "FormCategoryManagement";
            Text = "FormCategoryManagement";
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCategories;
        private TextBox txtId;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private TextBox txtKeyword;
        private Button taidulieu;
        private Button them;
        private Button sua;
        private Button xoa;
        private Button search;
        private Label madanhmuc;
        private Label tendanhmuc;
        private Label mota;
        private Label timkiem;
    }
}