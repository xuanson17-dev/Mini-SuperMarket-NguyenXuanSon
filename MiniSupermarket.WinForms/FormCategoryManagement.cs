
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        private readonly HttpClient _client = new HttpClient 
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7123/api/")
        };

        public FormCategoryManagement()
        {
            InitializeComponent();

            // Cấu hình DataGridView
            dgvCategories.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvCategories.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvCategories.MultiSelect = false;
            dgvCategories.ReadOnly = true;
            dgvCategories.AllowUserToAddRows = false;

            txtId.ReadOnly = true;

            // Đặt nội dung giao diện
            taidulieu.Text = "Tải dữ liệu";
            them.Text = "Thêm";
            sua.Text = "Sửa";
            xoa.Text = "Xóa";
            search.Text = "Tìm kiếm";

            madanhmuc.Text = "Mã danh mục";
            tendanhmuc.Text = "Tên danh mục";
            mota.Text = "Mô tả";
            timkiem.Text = "Từ khóa";

            // Đăng ký sự kiện
            Load += FormCategoryManagement_Load;

            taidulieu.Click += btnLoad_Click;
            them.Click += btnAdd_Click;
            sua.Click += btnUpdate_Click;
            xoa.Click += btnDelete_Click;
            search.Click += btnSearch_Click;

            dgvCategories.CellClick += dgvCategories_CellClick;
        }

        // Tự động tải dữ liệu khi mở Form
        private async void FormCategoryManagement_Load(
            object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // GET: api/categories
        private async Task LoadDataAsync()
        {
            try
            {
                var categories =
                    await _client.GetFromJsonAsync<List<CategoryDto>>(
                        "categories");

                dgvCategories.DataSource = categories;
                dgvCategories.ClearSelection();

                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối Server: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // TẢI DỮ LIỆU
        private async void btnLoad_Click(
            object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // CHỌN DÒNG TRÊN DATAGRIDVIEW
        private void dgvCategories_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvCategories.Rows[e.RowIndex];

            txtId.Text =
                row.Cells["CategoryId"].Value?.ToString() ?? "";

            txtCategoryName.Text =
                row.Cells["CategoryName"].Value?.ToString() ?? "";

            txtDescription.Text =
                row.Cells["Description"].Value?.ToString() ?? "";
        }

        // THÊM DANH MỤC
        // POST: api/categories
        private async void btnAdd_Click(
            object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên danh mục!");
                txtCategoryName.Focus();
                return;
            }

            try
            {
                var newCat = new
                {
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                var response =
                    await _client.PostAsJsonAsync(
                        "categories", newCat);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm mới thành công!");

                    await LoadDataAsync();
                }
                else
                {
                    string error =
                        await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "Thêm thất bại!\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // CẬP NHẬT DANH MỤC
        // PUT: api/categories/{id}
        private async void btnUpdate_Click(
            object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn danh mục cần sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên danh mục!");
                return;
            }

            try
            {
                var updateCat = new
                {
                    CategoryId = id,
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                var response =
                    await _client.PutAsJsonAsync(
                        $"categories/{id}", updateCat);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật thành công!");

                    await LoadDataAsync();
                }
                else
                {
                    string error =
                        await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "Cập nhật thất bại!\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // XÓA DANH MỤC
        // DELETE: api/categories/{id}
        private async void btnDelete_Click(
            object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn danh mục cần xóa!");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa danh mục ID = {id}?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                var response =
                    await _client.DeleteAsync($"categories/{id}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa thành công!");

                    await LoadDataAsync();
                }
                else
                {
                    string error =
                        await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "Xóa thất bại!\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // TÌM KIẾM DANH MỤC
        // GET: api/categories/search?keyword=abc
        private async void btnSearch_Click(
            object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadDataAsync();
                return;
            }

            try
            {
                string url =
                    "categories/search?keyword=" +
                    Uri.EscapeDataString(keyword);

                var result =
                    await _client.GetFromJsonAsync<List<CategoryDto>>(url);

                dgvCategories.DataSource =
                    result ?? new List<CategoryDto>();

                dgvCategories.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm: " + ex.Message);
            }
        }

        // XÓA TRẮNG Ô NHẬP
        private void ClearInputs()
        {
            txtId.Clear();
            txtCategoryName.Clear();
            txtDescription.Clear();
            txtKeyword.Clear();
        }

        // SỰ KIỆN TEXTCHANGED TRONG DESIGNER
        private void textBox1_TextChanged(
            object sender, EventArgs e)
        {
            // Không cần xử lý
        }
    }

    // DTO nhận dữ liệu từ API
    public class CategoryDto
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
