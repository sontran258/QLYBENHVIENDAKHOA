# Quản lý bệnh viện đa khoa

Giao diện ReactJS bằng tiếng Việt, API ASP.NET Core 8, SQL Server và bộ kiểm thử Postman. Dùng dữ liệu giả lập để trình diễn luồng nội trú.

**Chạy bằng hai ứng dụng** — Trong Visual Studio, mở [solution](QLYBENHVIENDAKHOA.sln), chọn cấu hình **http** và nhấn **F5**. Trong VS Code, mở thư mục [Frontend](Frontend/) và bấm **Go Live** để mở [giao diện](http://127.0.0.1:5500). Bản ZIP đã có sẵn `Frontend/dist`. Xem [hướng dẫn Live Server, Vite và các vai trò](Frontend/README.md).

Xem [bảng chức năng, phân quyền và cách tìm kiếm](docs/CRUD.md). Cần database phiên bản 2. Nếu đang dùng bản 1, chạy lại [script SQL](Database/QLYBENHVIENDAKHOA.sql) bằng SSMS trước khi chạy API mới. Giữ nguyên môi trường Postman nếu vẫn dùng cùng database.

## Chạy trên máy đã khởi tạo

1. Nếu [kiểm tra kết nối](http://localhost:5264/api/health) trả về `{"status":"ok","databaseVersion":2}`, API đã chạy. Mở [Swagger](http://localhost:5264/swagger).
2. Khi cần khởi động lại, mở solution `QLYBENHVIENDAKHOA.sln` trong Visual Studio, chọn project web API và profile **http**, nhấn **F5**. Hoặc chạy lệnh sau trong thư mục chứa solution.

```powershell
dotnet run --launch-profile http
```

3. Trong Postman Desktop, chọn **Import** và chọn hai file trong [Postman](Postman/).
   - [Hospital.postman_collection.json](Postman/Hospital.postman_collection.json) chứa 152 yêu cầu theo luồng nghiệp vụ.
   - `Hospital.local.postman_environment.json` chứa mật khẩu mẫu ngẫu nhiên. Giữ riêng trên máy. Không đưa lên Git, không gửi kèm source, không chia sẻ lên workspace chung.
4. Chọn môi trường **Bệnh viện - Local**. Chọn collection → **Run collection** → chọn toàn bộ yêu cầu theo thứ tự có sẵn → **Run**. Mỗi lượt thêm một ca thử đã thanh toán, bốn tài khoản nhân viên và một tài khoản bệnh nhân tạm bị vô hiệu hóa, cùng lịch sử thay đổi. Các bản ghi danh mục tạm được xóa sau kiểm thử. Token và mã phát sinh dùng biến tạm của lượt chạy. Gửi từng yêu cầu rời sẽ không giữ các biến này.
5. Kết quả mong đợi mỗi lượt gồm 152 yêu cầu, 207 kiểm tra thành công. Các phản hồi 400, 401, 403, 409 ở bước kiểm tra dữ liệu và quyền là có chủ đích.

Để thử riêng từng endpoint, mở Swagger, chạy `POST /api/auth/login` với `username` trong bảng dưới và `password` lấy từ môi trường Postman. Dán giá trị `accessToken` vào **Authorize**. Trong Postman chọn **Bearer Token** và dán cùng giá trị. Đăng nhập lại sau 30 phút. Không dùng trường refreshToken vì dự án chưa có endpoint làm mới.

## Cài trên máy Windows khác

Cần SDK .NET 8 hoặc 9 với runtime ASP.NET Core 8, SQL Server 2019 trở lên, Windows Authentication và quyền tạo database lần đầu. Lệnh tự động cần thêm sqlcmd. Mở PowerShell tại thư mục solution.

```powershell
.\Run-Demo.ps1
```

Script dùng SQL Server mặc định `.`, tạo database, build, tạo tài khoản mẫu lần đầu và chạy API. Nhấn Ctrl+C trong cửa sổ chạy lệnh để dừng. Không chạy hai bản API cùng cổng.

### Cài thủ công hoặc dùng instance khác

1. Trong SSMS, kết nối instance mong muốn và mở [Database/QLYBENHVIENDAKHOA.sql](Database/QLYBENHVIENDAKHOA.sql). Chạy toàn bộ bằng **Execute**. Script tạo database `QLYBENHVIENDAKHOA`, 15 bảng, chỉ mục, trigger và dữ liệu hai khoa, hai phòng, ba giường. Với database v1, script nâng cấp lên v2. Chạy lại trên v2 sẽ bỏ qua phần khởi tạo. Không có thao tác xóa dữ liệu.
2. Nếu dùng instance khác, thay `Server=.` trong [appsettings.Development.json](appsettings.Development.json) hoặc đặt biến môi trường cho phiên PowerShell, ví dụ với SQL Express đang chạy.

```powershell
$env:ConnectionStrings__Hospital = 'Server=.\SQLEXPRESS;Database=QLYBENHVIENDAKHOA;Integrated Security=True;Encrypt=True;TrustServerCertificate=True'
```

3. Từ thư mục solution, chạy lần lượt các lệnh sau trên database mới, chưa có tài khoản. File môi trường Postman phải thuộc đúng database. Không sao chép file mật khẩu từ máy khác.

```powershell
dotnet build QLYBENHVIENDAKHOA.sln
dotnet run --no-build --launch-profile http -- --seed-demo
dotnet run --no-build --launch-profile http
```

Lệnh tạo tài khoản chỉ dùng trong Development, không ghi đè file môi trường đã có và không đặt lại mật khẩu trong database đã có tài khoản. Sau đó làm theo hướng dẫn Postman ở trên.

## Phân lớp

Mở [solution](QLYBENHVIENDAKHOA.sln) để xem đủ bốn project. Xem [bảng tra cứu theo chức năng](docs/CauTruc.md) để tìm controller, service, repository và model liên quan.

| Project | Trách nhiệm |
|---|---|
| API, file [QLYBENHVIENDAKHOA.csproj](QLYBENHVIENDAKHOA.csproj) | [Program.cs](Program.cs) khởi tạo dịch vụ, xác thực và Swagger. [Controllers](API/Controllers/) tiếp nhận HTTP, kiểm tra vai trò và gọi BLL. |
| [BLL](BLL/) | Kiểm tra dữ liệu, quyền trên từng đợt nhập viện, trạng thái hồ sơ, lịch, phí và BHYT. |
| [DAL](DAL/) | Dapper và Microsoft.Data.SqlClient, truy vấn có tham số, giao dịch và khóa dữ liệu. |
| [Model](Model/) | Các kiểu dữ liệu C# cho API, BLL và DAL, gồm dữ liệu đầu vào, kết quả trả về, hóa đơn, báo cáo và các quy tắc kiểm tra dữ liệu. |

## Tài khoản và quyền

| Vai trò | Tài khoản | Biến mật khẩu | Quyền chính |
|---|---|---|---|
| Admin | admin | adminPassword | Khoa, phòng, giường, tài khoản nhân viên, tiếp nhận, nhập viện, xem audit và báo cáo |
| Bác sĩ | bacsi | bacsiPassword | Bệnh án được phân công, điều trị, lịch, tổng kết và ra viện |
| Y tá | yta | ytaPassword | Xem ca đang nằm trong khoa, ghi điều trị và xét nghiệm |
| Điều dưỡng | dieuduong | dieuduongPassword | Xem ca đang nằm trong khoa, ghi chăm sóc |
| Kế toán | ketoan | ketoanPassword | Hóa đơn, xác nhận thu tiền và báo cáo chi phí |
| Bệnh nhân | benhnhan | benhnhanPassword | Chỉ xem thông tin, lịch, hồ sơ và hóa đơn của mình |

Bác sĩ, y tá và điều dưỡng mẫu thuộc khoa Nội tổng hợp. Admin có thể tạo nhân viên cho khoa khác tại `POST /api/staff` với role `Doctor`, `Nurse`, `Caregiver` hoặc `Accountant`. Tài khoản `benhnhan` dùng để kiểm tra quyền riêng tư. Ca nhập viện tự động dùng tài khoản mới được tạo trong lượt chạy. Admin được xem nội dung trước và sau sửa qua audit. Kế toán không được đọc bệnh án.

## Bàn giao và phạm vi

- [Luồng nhập viện, mẫu hồ sơ và báo cáo](docs/BanGiao.md)
- [Báo cáo SQL chạy trong SSMS](Database/BaoCao.sql)
- Swagger hiển thị 14 nhóm chức năng và 61 thao tác bằng tiếng Việt. Ví dụ, trong **Bệnh nhân**, chọn **Tra cứu bệnh nhân** và điền từ khóa vào `q`. Đường dẫn API, tên trường JSON và giá trị vai trò được giữ nguyên. Ngày giờ nghiệp vụ dùng UTC và chi phí dùng VNĐ nguyên.
- Đây là bản thực hành trên localhost. Cách tính BHYT và dữ liệu y tế là mô phỏng, chưa kết nối hệ thống BHYT hoặc cổng thanh toán. Xác nhận thu tiền là thao tác kế toán nội bộ.
- Mật khẩu trong SQL được băm bằng ASP.NET Core Identity. Bearer token có thời hạn. API kiểm tra lại tài khoản đang hoạt động trên mỗi yêu cầu có token. Profile Development chỉ nhận kết nối loopback, dùng HTTP và tin cậy chứng chỉ SQL cục bộ.
- Trước khi dùng dữ liệu thật cần quy trình quản trị tài khoản, cấu hình HTTPS và chứng chỉ SQL được xác minh, cấp quyền SQL tối thiểu, bảo vệ khóa và bản sao lưu, kiểm tra audit và đánh giá bảo mật. Bản này chưa đánh giá cho triển khai y tế thực tế.

## Xử lý nhanh

- **Không kết nối SQL** — kiểm tra service, tên instance, quyền Windows và đã chạy SQL trước khi seed. `GET /api/health` kiểm tra được phiên bản schema.
- **401 hoặc 403** — kiểm tra môi trường, tài khoản, hạn token, bác sĩ phụ trách và khoa.
- **409** — xem thông báo phản hồi, kiểm tra giường, lịch còn chờ, phiên bản hồ sơ và thanh toán. Nếu lượt demo bị ngắt khi đang nhập viện, hoàn tất ca cũ hoặc bổ sung giường hoạt động ở khoa Nội giá 250.000 đồng.
- **429** — tối đa 30 lượt đăng nhập mỗi phút trên một địa chỉ IP. Đợi sang cửa sổ kế tiếp.
