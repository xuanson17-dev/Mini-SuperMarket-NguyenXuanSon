# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)


> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 1 – Xây dựng RESTful Web API (In-Memory) & Kết nối WinForms Client (CRUD)


---


## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)
Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm 2 project độc lập trong cùng một Solution:
* **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 8.0) chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ và cung cấp các RESTful API chuẩn hóa (GET, POST, PUT, DELETE, Search).
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0) đóng vai trò giao diện quản lý tại quầy, sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API và hiển thị dữ liệu trực quan lên `DataGridView`.


---


## 🛠️ 2. Công nghệ & Công cụ Sử dụng
* **Ngôn ngữ lập trình:** C# (.NET 8.0)
* **Backend:** ASP.NET Core Web API, Controllers, In-Memory Data, LINQ
* **Frontend:** Windows Forms App (.NET 8.0), `System.Net.Http.Json`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`)
* **Môi trường phát triển:** Visual Studio 2022 / 2026


---


## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành
```text
Mini-SuperMarket-NguyenXuanSon-2124110317/
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   └── Customer.cs                 # Thực thể Khách hàng thân thiết
│   ├── Controllers/
│   │   ├── CategoriesController.cs     # API CRUD & Tìm kiếm Nhóm hàng
│   │   ├── CustomersController.cs      # API CRUD, Tìm kiếm & Kiểm tra trùng SĐT
│   │   └── AuthController.cs           # API Đăng nhập và cấp JWT
│   └── Program.cs                      # Cấu hình dịch vụ & Swagger UI
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── FormCategoryManagement.cs       # Giao diện Quản lý Nhóm hàng (CRUD & Search)
│   ├── FormCustomerManagement.cs       # Giao diện Quản lý Khách hàng (CRUD & Search)
│   ├── FormLogin.cs                    # Giao diện Đăng nhập
│   └── SessionManager.cs               # Quản lý phiên làm việc
│
└── README.md                           # Tài liệu mô tả dự án

```


---


## 📅 4. Tính năng Mới (Buổi 2 – Bảo mật và phân quyền JWT)
Trong buổi thực hành thứ hai, các tính năng bảo mật và phân quyền đã được triển khai:
- Thêm `AuthController` với chức năng đăng nhập và cấp JWT cho tài khoản `admin` và `cashier`.
- Bảo vệ API bằng `[Authorize]` và phân quyền theo vai trò `Admin`/`Cashier`.
- Bổ sung validation bằng Data Annotations cho thực thể Khách hàng.
- Thêm màn hình `FormLogin` và `SessionManager` trên WinForms.
- WinForms tự động đính kèm Bearer Token khi gọi API và khóa chức năng xóa khách hàng đối với Cashier.


---


## 📜 5. Hướng dẫn Cài đặt và Chạy Dự án
1. Clone repository về máy của bạn.
2. Mở Solution trong Visual Studio.
3. Chạy dự án `MiniSupermarket.API` để khởi động Web API.
4. Chạy dự án `MiniSupermarket.WinForms` để mở ứng dụng quản lý.
5. Sử dụng tài khoản `admin` hoặc `cashier` để đăng nhập và trải nghiệm các tính năng.


---


## 📞 6. Liên hệ
Nguyễn Xuân Sơn
mssv 2124110317
ccq2124F

Nếu bạn có bất kỳ câu hỏi nào về dự án, vui lòng liên hệ với tôi qua email: [nguyenxuanson11072005@gmail.com].
