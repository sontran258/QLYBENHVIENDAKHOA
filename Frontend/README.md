# Giao diện quản lý bệnh viện

React 19, Vite, Axios và Tailwind CSS. Tên bệnh viện An Khang là tên minh họa. Giao diện dùng chung dữ liệu SQL Server với Postman qua API của dự án. Chỉ dùng dữ liệu giả lập khi chạy thử trên máy cá nhân.

![Màn hình đăng nhập](../docs/DangNhap.png)

## 1. Chạy API bằng Visual Studio 2022 (biểu tượng tím)

1. Mở `QLYBENHVIENDAKHOA.sln`. Nếu cần, nhấp phải dự án web `QLYBENHVIENDAKHOA` và chọn **Set as Startup Project**.
2. Chọn **http** cạnh nút tam giác xanh rồi nhấn **F5**. Giữ API chạy trong lúc sử dụng giao diện.
3. Truy cập [kiểm tra API](http://localhost:5264/api/health). Kết quả cần có `status` bằng `ok` và `databaseVersion` bằng `2`. Có thể kiểm tra thêm ở [Swagger](http://localhost:5264/swagger).

Nếu chuyển sang máy mới, làm theo [hướng dẫn tạo cơ sở dữ liệu và tài khoản](../README.md#cài-trên-máy-windows-khác) trước. Nếu API đã chạy ở cổng 5264, chỉ dùng một phiên. Dừng lệnh chạy thử bằng Ctrl+C trong terminal của lệnh đó trước khi chuyển sang F5.

## 2. Mở giao diện bằng Live Server trong VS Code

1. Sau khi chạy API bằng **F5**, mở VS Code → **File → Open Folder** và chọn thư mục `Frontend`.
2. Chọn **Go Live** ở góc dưới bên phải. Hoặc nhấp chuột phải vào `dist/index.html` và chọn **Open with Live Server**. Nếu thiếu nút này, cài tiện ích **Live Server** của Ritwick Dey.
3. Mở [http://127.0.0.1:5500](http://127.0.0.1:5500). Bản ZIP đã có sẵn `dist`, nên không cần mở Terminal khi chạy. Nếu Live Server đang phục vụ cả thư mục `Frontend` từ trước, mở [http://127.0.0.1:5500/dist/](http://127.0.0.1:5500/dist/) hoặc bấm **Port: 5500** để tắt rồi **Go Live** lại. Nếu bị chuyển sang 5501, hãy giải phóng cổng 5500 trước.

Live Server dùng bản React đã biên dịch trong `dist`. Tệp `index.html` ở thư mục nguồn dành cho Vite. Khi sửa mã, nhấn **Ctrl + Shift + B** trong thư mục `Frontend` để tạo lại bản Live Server. Khi mới tải mã nguồn chưa có thư viện, chọn **Terminal → Run Task → Cài thư viện giao diện** trước khi biên dịch. Nếu thiếu `dist`, hãy biên dịch trước khi bật Go Live.

Trình duyệt gọi trực tiếp API tại `http://127.0.0.1:5264/api/`. API cho phép hai nguồn `http://127.0.0.1:5500` và `http://localhost:5500` khi chạy ở chế độ Development. Chỉ dùng dữ liệu mẫu khi trình diễn.

### Cách khác khi cần tự cập nhật sau mỗi lần lưu mã

1. Mở **File → Open Folder** và chọn thư mục `Frontend`. Cũng có thể chọn **File → Open Workspace from File** và mở `GiaoDien.code-workspace` ở thư mục chứa solution.
2. Mở **Terminal → New Terminal**. Dùng Node.js 22.12 trở lên thuộc nhánh 22 hoặc Node.js 24. Lần đầu trên máy mới, chạy `npm.cmd ci` để cài thư viện theo tệp khóa. Máy đã có thư viện có thể bỏ qua bước này.
3. Chạy lệnh sau hoặc chọn **Terminal → Run Task → Chạy giao diện bệnh viện**.

```powershell
npm.cmd run dev
```

4. Mở [http://localhost:5173](http://localhost:5173). Khi cần dừng, nhấn **Ctrl+C** tại terminal. Nếu cổng 5173 đang dùng, hãy kiểm tra đường dẫn này trước khi khởi động thêm.

## 3. Đăng nhập và thử nghiệp vụ

Nhập đúng tên và mật khẩu đã dùng với Postman. Trong môi trường **Bệnh viện - Local**, tra biến tương ứng như `adminPassword` cho tài khoản `admin`. File môi trường nằm riêng trên máy trong `Postman/Hospital.local.postman_environment.json`. Không đưa file này vào thư mục web hay gửi kèm mã nguồn. Giao diện tự gửi Bearer token. Khi phiên hết hạn, đăng nhập lại.

| Tài khoản mẫu | Thao tác gợi ý |
| --- | --- |
| `admin` | Vào **Giường bệnh → Thêm giường bệnh**, chọn phòng, nhập mã chưa dùng và đơn giá. Tại **Bệnh nhân**, đăng ký bệnh nhân, chọn **Nhập viện**, chọn bác sĩ phụ trách và giường trống. |
| `bacsi` | Vào **Nhập viện → Hồ sơ** của ca được phân công. Lập bệnh án, ghi điều trị, kết quả xét nghiệm, đặt lịch phẫu thuật, kiểm tra tạm tính và cho ra viện khi đủ điều kiện. |
| `yta`, `dieuduong` | Tra cứu bệnh nhân, giường bệnh và theo dõi các đợt điều trị theo quyền được cấp. |
| `ketoan` | Mở **Hóa đơn viện phí**, kiểm tra các khoản, phần BHYT, số phải trả rồi chọn **Thu tiền**. |
| `benhnhan` | Xem thông tin, lịch sử nhập viện, hồ sơ và hóa đơn của chính tài khoản này. Để xem ca vừa tạo, dùng tài khoản bệnh nhân vừa đăng ký. |

Các mục **Báo cáo** và **Nhật ký thay đổi** hiển thị theo quyền. API quyết định thao tác nào được phép, kể cả hạn chế sửa hoặc xóa sau khi ra viện. Xem [bảng quyền](../docs/CRUD.md).

## 4. Kết nối và kiểm tra

- Khi dùng Vite, [vite.config.js](vite.config.js) chuyển các yêu cầu `/api` đến `http://127.0.0.1:5264`. Mở [kiểm tra qua Vite](http://localhost:5173/api/health) để kiểm tra kết nối. Nếu đổi cổng API, cập nhật cả `target` trong Vite và địa chỉ Live Server ở [src/api.js](src/api.js), rồi biên dịch lại.
- [src/api.js](src/api.js) phụ trách HTTP, phiên đăng nhập và thông báo lỗi. [src/main.jsx](src/main.jsx) quản lý menu và điều hướng. Các màn hình nằm trong `Home.jsx`, `Management.jsx`, `Clinical.jsx` và `Finance.jsx`.
- `npm.cmd run build` tạo thư mục `dist`. Khi triển khai riêng, máy chủ web cần chuyển tiếp đường dẫn `/api` tới ASP.NET Core.
- Khi đã chạy API, đã cài Chrome và có tệp môi trường mẫu, chạy `node tests/smoke.mjs --live-server` để kiểm tra sáu vai trò trên Live Server hoặc `node tests/smoke.mjs` nếu đang dùng Vite.
- **Chỉ trên cơ sở dữ liệu thử nghiệm** — `node tests/flow.mjs --demo` tạo một bệnh nhân và một đợt nội trú, lập hồ sơ, đặt và hủy lịch, cho ra viện rồi thu tiền. Bản ghi và nhật ký vẫn còn sau khi chạy. Kịch bản dùng khoa 1, phòng 1, bác sĩ mẫu và cần một giường trống có giá 250.000 đồng/ngày.
