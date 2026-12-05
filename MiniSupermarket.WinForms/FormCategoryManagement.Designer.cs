#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
    {
        private System.ComponentModel.IContainer components = null;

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
            this.dgvCategories = new DataGridView();
            this.txtId = new TextBox();
            this.txtCategoryName = new TextBox();
            this.txtDescription = new TextBox();
            this.txtKeyword = new TextBox();
            this.btnLoad = new Button();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnSearch = new Button();
            this.lblKeyword = new Label();
            this.lblId = new Label();
            this.lblName = new Label();
            this.lblDesc = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).BeginInit();
            this.SuspendLayout();

            // lblKeyword
            this.lblKeyword.AutoSize = true;
            this.lblKeyword.Location = new Point(20, 18);
            this.lblKeyword.Text = "Từ khóa:";

            // txtKeyword
            this.txtKeyword.Location = new Point(90, 14);
            this.txtKeyword.Size = new Size(280, 27);
            this.txtKeyword.Name = "txtKeyword";

            // btnSearch
            this.btnSearch.Location = new Point(380, 12);
            this.btnSearch.Size = new Size(100, 31);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // btnLoad
            this.btnLoad.Location = new Point(490, 12);
            this.btnLoad.Size = new Size(100, 31);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Text = "Tải lại";
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);

            // dgvCategories
            this.dgvCategories.Location = new Point(20, 55);
            this.dgvCategories.Size = new Size(760, 250);
            this.dgvCategories.Name = "dgvCategories";
            this.dgvCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvCategories.AllowUserToAddRows = false;
            this.dgvCategories.ReadOnly = true;
            this.dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCategories.CellClick += new DataGridViewCellEventHandler(this.dgvCategories_CellClick);

            // lblId + txtId
            this.lblId.AutoSize = true;
            this.lblId.Location = new Point(20, 325);
            this.lblId.Text = "Mã:";
            this.txtId.Location = new Point(140, 321);
            this.txtId.Size = new Size(250, 27);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;

            // lblName + txtCategoryName
            this.lblName.AutoSize = true;
            this.lblName.Location = new Point(20, 365);
            this.lblName.Text = "Tên nhóm hàng:";
            this.txtCategoryName.Location = new Point(140, 361);
            this.txtCategoryName.Size = new Size(400, 27);
            this.txtCategoryName.Name = "txtCategoryName";

            // lblDesc + txtDescription
            this.lblDesc.AutoSize = true;
            this.lblDesc.Location = new Point(20, 405);
            this.lblDesc.Text = "Mô tả:";
            this.txtDescription.Location = new Point(140, 401);
            this.txtDescription.Size = new Size(400, 27);
            this.txtDescription.Name = "txtDescription";

            // btnAdd
            this.btnAdd.Location = new Point(140, 450);
            this.btnAdd.Size = new Size(100, 35);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Text = "Thêm";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnUpdate
            this.btnUpdate.Location = new Point(250, 450);
            this.btnUpdate.Size = new Size(100, 35);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Text = "Cập nhật";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            // btnDelete
            this.btnDelete.Location = new Point(360, 450);
            this.btnDelete.Size = new Size(100, 35);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Text = "Xóa";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // FormCategoryManagement
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 510);
            this.Controls.Add(this.lblKeyword);
            this.Controls.Add(this.txtKeyword);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.dgvCategories);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtCategoryName);
            this.Controls.Add(this.lblDesc);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Name = "FormCategoryManagement";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Quản lý nhóm hàng";
            this.Load += new System.EventHandler(this.FormCategoryManagement_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private DataGridView dgvCategories;
        private TextBox txtId;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private TextBox txtKeyword;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Label lblKeyword;
        private Label lblId;
        private Label lblName;
        private Label lblDesc;
    }
}