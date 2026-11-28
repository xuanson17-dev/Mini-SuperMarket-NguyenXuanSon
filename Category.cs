namespace MiniSupermarket.API.Models
{
    // L?p bi?u di?n th?c th? Nhóm hàng hóa trong siêu th? mini
    public class Category
    {
        // Mã ??nh danh nhóm hàng (Khóa chính)
        public int CategoryId { get; set; }
        // Tên nhóm hàng (B?t bu?c, không ???c ?? tr?ng)
        public string CategoryName { get; set; } = string.Empty;
        // Mô t? chi ti?t v? nhóm hàng (Có th? ?? tr?ng)
        public string? Description { get; set; }
    }
}
