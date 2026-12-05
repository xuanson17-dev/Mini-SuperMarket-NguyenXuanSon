using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    // Form menu chính: mở 2 form quản lý
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();   // gọi phần do Designer sinh ra

            Text = "Mini SuperMarket";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(360, 180);

            var btnCategory = new Button
            {
                Text = "Quản lý nhóm hàng",
                Location = new Point(60, 30),
                Size = new Size(240, 45)
            };
            btnCategory.Click += (s, e) => new FormCategoryManagement().Show();

            var btnCustomer = new Button
            {
                Text = "Quản lý khách hàng",
                Location = new Point(60, 95),
                Size = new Size(240, 45)
            };
            btnCustomer.Click += (s, e) => new FormCustomerManagement().Show();

            Controls.Add(btnCategory);
            Controls.Add(btnCustomer);
        }
    }
}