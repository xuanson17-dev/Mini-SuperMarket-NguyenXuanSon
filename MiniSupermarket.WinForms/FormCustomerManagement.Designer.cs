#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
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
            this.dgvCustomers = new DataGridView();
            this.txtCustomerId = new TextBox();
            this.txtCustomerName = new TextBox();
            this.txtPhoneNumber = new TextBox();
            this.txtAddress = new TextBox();
            this.txtRewardPoints = new TextBox();
            this.txtKeyword = new TextBox();
            this.cboMembershipRank = new ComboBox();
            this.btnLoad = new Button();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnSearch = new Button();
            this.lblKeyword = new Label();
            this.lblId = new Label();
            this.lblName = new Label();
            this.lblPhone = new Label();
            this.lblAddress = new Label();
            this.lblPoints = new Label();
            this.lblRank = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            this.SuspendLayout();

            // lblKeyword
            this.lblKeyword.AutoSize = true;
            this.lblKeyword.Location = new Point(20, 18);
            this.lblKeyword.Text = "Tên / SĐT:";

            // txtKeyword
            this.txtKeyword.Location = new Point(100, 14);
            this.txtKeyword.Size = new Size(300, 27);
            this.txtKeyword.Name = "txtKeyword";

            // btnSearch
            this.btnSearch.Location = new Point(410, 12);
            this.btnSearch.Size = new Size(100, 31);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // btnLoad
            this.btnLoad.Location = new Point(520, 12);
            this.btnLoad.Size = new Size(100, 31);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Text = "Tải lại";
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);

            // dgvCustomers
            this.dgvCustomers.Location = new Point(20, 55);
            this.dgvCustomers.Size = new Size(860, 250);
            this.dgvCustomers.Name = "dgvCustomers";
            this.dgvCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvCustomers.AllowUserToAddRows = false;
            this.dgvCustomers.ReadOnly = true;
            this.dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCustomers.CellClick += new DataGridViewCellEventHandler(this.dgvCustomers_CellClick);

            // Cột trái: Mã, Tên, SĐT
            this.lblId.AutoSize = true;
            this.lblId.Location = new Point(20, 325);
            this.lblId.Text = "Mã KH:";
            this.txtCustomerId.Location = new Point(130, 321);
            this.txtCustomerId.Size = new Size(260, 27);
            this.txtCustomerId.Name = "txtCustomerId";
            this.txtCustomerId.ReadOnly = true;

            this.lblName.AutoSize = true;
            this.lblName.Location = new Point(20, 365);
            this.lblName.Text = "Họ tên:";
            this.txtCustomerName.Location = new Point(130, 361);
            this.txtCustomerName.Size = new Size(260, 27);
            this.txtCustomerName.Name = "txtCustomerName";

            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new Point(20, 405);
            this.lblPhone.Text = "Số điện thoại:";
            this.txtPhoneNumber.Location = new Point(130, 401);
            this.txtPhoneNumber.Size = new Size(260, 27);
            this.txtPhoneNumber.Name = "txtPhoneNumber";

            // Cột phải: Địa chỉ, Điểm, Hạng
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new Point(450, 325);
            this.lblAddress.Text = "Địa chỉ:";
            this.txtAddress.Location = new Point(560, 321);
            this.txtAddress.Size = new Size(320, 27);
            this.txtAddress.Name = "txtAddress";

            this.lblPoints.AutoSize = true;
            this.lblPoints.Location = new Point(450, 365);
            this.lblPoints.Text = "Điểm tích lũy:";
            this.txtRewardPoints.Location = new Point(560, 361);
            this.txtRewardPoints.Size = new Size(320, 27);
            this.txtRewardPoints.Name = "txtRewardPoints";
            this.txtRewardPoints.Text = "0";

            this.lblRank.AutoSize = true;
            this.lblRank.Location = new Point(450, 405);
            this.lblRank.Text = "Hạng thẻ:";
            this.cboMembershipRank.Location = new Point(560, 401);
            this.cboMembershipRank.Size = new Size(320, 28);
            this.cboMembershipRank.Name = "cboMembershipRank";
            this.cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            this.cboMembershipRank.SelectedIndex = 0;

            // Nút lệnh
            this.btnAdd.Location = new Point(130, 455);
            this.btnAdd.Size = new Size(110, 38);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Text = "Thêm";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnUpdate.Location = new Point(250, 455);
            this.btnUpdate.Size = new Size(110, 38);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Text = "Cập nhật";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.Location = new Point(370, 455);
            this.btnDelete.Size = new Size(110, 38);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Text = "Xóa";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // FormCustomerManagement
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(900, 515);
            this.Controls.Add(this.lblKeyword);
            this.Controls.Add(this.txtKeyword);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.dgvCustomers);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.txtCustomerId);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtCustomerName);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtPhoneNumber);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.lblPoints);
            this.Controls.Add(this.txtRewardPoints);
            this.Controls.Add(this.lblRank);
            this.Controls.Add(this.cboMembershipRank);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Name = "FormCustomerManagement";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Quản lý khách hàng";
            this.Load += new System.EventHandler(this.FormCustomerManagement_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private DataGridView dgvCustomers;
        private TextBox txtCustomerId;
        private TextBox txtCustomerName;
        private TextBox txtPhoneNumber;
        private TextBox txtAddress;
        private TextBox txtRewardPoints;
        private TextBox txtKeyword;
        private ComboBox cboMembershipRank;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Label lblKeyword;
        private Label lblId;
        private Label lblName;
        private Label lblPhone;
        private Label lblAddress;
        private Label lblPoints;
        private Label lblRank;
    }
}