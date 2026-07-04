## 📋 Giới thiệu
**DiepCMS Solution** là một hệ thống CMS (Content Management System) tích hợp nền tảng thương mại điện tử thời trang, bao gồm:
- 🛒 **Trang khách hàng** (React.js): Xem sản phẩm, thêm vào giỏ hàng, đặt hàng, đọc blog.
- 🔧 **Trang quản trị Admin** (ASP.NET MVC): Quản lý sản phẩm, đơn hàng, bài viết, banner, người dùng.
- 🔌 **REST API** (ASP.NET Core Web API): Cung cấp dữ liệu cho React frontend.
---
## 🗂️ Cấu trúc dự án
DiepCMS_Solution/ │ ├── CMS.Backend/ # ASP.NET Core 8 - Web API + MVC Admin │ ├── Controllers/ # API Controllers & MVC Controllers │ ├── Views/ # Razor Views (Admin UI) │ ├── wwwroot/ # Static files (CSS, JS, uploads) │ └── Program.cs # Cấu hình ứng dụng, Swagger, JWT... │ ├── CMS.Data/ # Class Library - Data Access Layer │ ├── Entities/ # Entity models (Product, Post, Order, User...) │ └── ApplicationDbContext.cs │ └── cms.frontend/ # React.js 18 - Trang khách hàng ├── src/ │ └── App.js # Toàn bộ UI khách hàng └── .env # Cấu hình API URL

---
## ✨ Tính năng chính
### 🛒 Trang khách hàng (React)
| Tính năng | Mô tả |
|-----------|-------|
| Danh sách sản phẩm | Hiển thị sản phẩm theo danh mục, tìm kiếm |
| Giỏ hàng | Thêm/xóa/cập nhật số lượng sản phẩm |
| Đặt hàng | Form đặt hàng, gửi email xác nhận tự động |
| Blog / Tin tức | Đọc bài viết, lọc theo danh mục, phân trang |
| Đăng ký / Đăng nhập | Xác thực người dùng, quên mật khẩu qua email |
| Banner slider | Hiển thị banner động |
### 🔧 Trang Admin (ASP.NET MVC)
| Tính năng | Mô tả |
|-----------|-------|
| Quản lý sản phẩm | CRUD sản phẩm, upload ảnh |
| Quản lý bài viết | CRUD bài viết, phân trang, lọc danh mục |
| Quản lý đơn hàng | Xem, duyệt, cập nhật trạng thái đơn hàng |
| Quản lý người dùng | Phân quyền Admin / Editor / Customer |
| Quản lý banner | Upload và hiển thị banner trang chủ |
| Dashboard | Thống kê tổng quan |
---
## 🚀 Cài đặt & Chạy dự án
### Yêu cầu hệ thống
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/)
- SQL Server (LocalDB hoặc Express)
### 1. Backend (ASP.NET Core)
```bash
cd CMS.Backend
dotnet restore
dotnet run
Backend: http://localhost:5008
Swagger: http://localhost:5008/swagger

2. Frontend (React)
bash
cd cms.frontend
npm install
npm start
Frontend: http://localhost:3000

🔑 Tài khoản mặc định
Role	Username	Password
Admin	admin	admin123
🛠️ Công nghệ sử dụng
Backend: ASP.NET Core 8 · Entity Framework Core 8 · SQL Server · Swagger · MailKit · SHA256 Auth
Frontend: React.js 18 · Vanilla CSS · Fetch API

📁 Các nhánh học tập
Nhánh	Nội dung
main	Code chính, đầy đủ tính năng
BUOI01	Buổi 1 - Khởi tạo project
BUOI02	Buổi 2 - Cấu hình Entity Framework
BUOI03	Buổi 3 - CRUD sản phẩm
BUOI04	Buổi 4 - Authentication & Authorization
BUOI05	Buổi 5 - REST API
BUOI06	Buổi 6 - React Frontend
BUOI07	Buổi 7 - Giỏ hàng & Đặt hàng
BUOI08	Buổi 8 - Email & Thông báo
BUOI09	Buổi 9 - Blog & Bài viết
BUOI10	Buổi 10 - Phân trang & Hoàn thiện
👨‍💻 Tác giả
Nguyễn Tấn Diệp
