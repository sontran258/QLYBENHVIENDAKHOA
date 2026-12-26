# Thêm, sửa, xóa và tìm kiếm trong Postman

## Chạy ngay trên máy đã cài

1. Mở [kiểm tra kết nối](http://localhost:5264/api/health) và kiểm tra `databaseVersion` bằng 2. Nếu API đã chạy, không cần mở thêm tiến trình cùng cổng. Trên máy mới, xem [hướng dẫn cài đặt](../README.md).
2. Import [collection](../Postman/Hospital.postman_collection.json) mới và chọn môi trường **Bệnh viện - Local** tương ứng với database. File môi trường nằm ở `Postman/Hospital.local.postman_environment.json` trên máy đã tạo tài khoản.
3. Chọn **Bệnh viện đa khoa | Quản lý và điều trị nội trú** → **Run collection** → chọn cả 9 thư mục theo thứ tự → **Run**. Dùng một lượt chạy, không chạy nhiều lượt song song trên cùng bệnh nhân hoặc giường. Collection dùng token và ID tạm trong cùng lượt.
4. Xem **Test Results**. Mỗi yêu cầu có kiểm tra mã HTTP. Nhiều bước còn kiểm tra chi phí, phiên bản, dữ liệu sau khi sửa và quyền truy cập. Các bước có tên “Chặn” hoặc “Không cho” mong đợi phản hồi lỗi.

Collection ghi dữ liệu thật vào database đang kết nối. Chỉ dùng với dữ liệu thử. Mỗi lượt để lại một đợt điều trị đã ra viện và thanh toán, lịch sử chỉnh sửa và tài khoản thử. Tài khoản thử đã vô hiệu hóa vẫn chiếm tên đăng nhập. Mã ngẫu nhiên tránh trùng giữa các lượt.

## Tra cứu API

Các đường dẫn trong bảng đều có tiền tố `/api`. Với mỗi dòng trong bảng, dùng GET trên đường dẫn danh sách để tìm, POST để thêm và PUT hoặc DELETE trên đường dẫn bản ghi. Trong bảng, `{stay}` là mã đợt nhập viện và `{id}` là mã bản ghi của chính dòng đó.

| Phần | Danh sách và thêm | Sửa và xóa | Nội dung tìm bằng q |
|---|---|---|---|
| Khoa | `/departments` | `/departments/{id}` | Mã hoặc tên khoa |
| Phòng | `/wards` | `/wards/{id}` | Mã hoặc tên phòng |
| Giường | `/beds` | `/beds/{id}` | Mã, ký hiệu giường hoặc tên phòng |
| Nhân viên | `/staff` | `/staff/{id}` | Mã, họ tên, tên đăng nhập, vai trò. Thêm `role=Doctor`, `Nurse`, `Caregiver` hoặc `Accountant` |
| Bệnh nhân | `/patients` | `/patients/{id}` | Mã, họ tên, điện thoại, số thẻ BHYT |
| Nhập viện | `/admissions` | `/admissions/{stay}` | Mã đợt, tên, giường, phòng. Có thêm `active=true` hoặc `false` và `patientId` |
| Bệnh án | GET `/medical-records`, POST `/admissions/{stay}/record` | `/admissions/{stay}/record` | Mã đợt, họ tên, chẩn đoán, triệu chứng |
| Điều trị | `/admissions/{stay}/treatments` | `/admissions/{stay}/treatments/{id}` | Mã, mô tả |
| Xét nghiệm | `/admissions/{stay}/lab-results` | `/admissions/{stay}/lab-results/{id}` | Mã, tên, kết quả |
| Phẫu thuật, thủ thuật | GET `/surgeries`, POST `/admissions/{stay}/surgeries` | `/admissions/{stay}/surgeries/{id}` | Mã, tên, loại, phòng, trạng thái. Hỗ trợ `from` và `to` |
| Hóa đơn | `/invoices` | `/invoices/{id}` | Mã hóa đơn, đợt nhập viện, tên, thẻ, ghi chú. Có thêm `paid` và `id` |

Ví dụ tìm theo từng phần khi đã đăng nhập đúng vai trò. Tham số `q` có thể để trống, hỗ trợ chuỗi con và không phân biệt chữ hoa thường.

```http
GET {{baseUrl}}/api/staff?role=Nurse&q=Hoa
GET {{baseUrl}}/api/patients?q=Nguyen
GET {{baseUrl}}/api/admissions?active=true&q=101
GET {{baseUrl}}/api/surgeries?q=Scheduled
GET {{baseUrl}}/api/invoices?paid=false&q=An
GET {{baseUrl}}/api/reports/occupancy?q=101
GET {{baseUrl}}/api/reports/costs?q=Noi
```

## Quy tắc khi chỉnh sửa

- Admin quản lý danh mục và tài khoản. Khoa, phòng, giường đã có tham chiếu không thể xóa. Với giường đã có lịch sử, có thể đặt `isActive=false` khi trống. Nhân viên dùng chung `/staff`. Hai danh sách `/doctors` và `/nurses` hỗ trợ GET với `q`.
- Xóa nhân viên hoặc bệnh nhân sẽ vô hiệu hóa tài khoản, ẩn khỏi danh sách. Không thể vô hiệu hóa bác sĩ đang điều trị hoặc bệnh nhân chưa hoàn tất điều trị và thanh toán. Cập nhật BHYT bệnh nhân áp dụng cho đợt nhập viện tiếp theo.
- Admin chỉ sửa bác sĩ, giường hoặc hủy đợt nhập viện khi chưa có dữ liệu lâm sàng. Khi đã ra viện, hồ sơ và dịch vụ bị khóa.
- Bác sĩ phụ trách lập hồ sơ với `revision=0`. Khi sửa, dùng revision hiện tại. DELETE bệnh án cần body JSON, ví dụ `{"revision":2,"changeReason":"Thu hồi bản nhập nhầm"}`. Bản thu hồi được ẩn. Dùng PUT với revision mới nhận từ DELETE và nội dung đầy đủ để khôi phục. Hệ thống không cho ra viện khi thiếu tổng kết đang hiệu lực.
- Người tạo dịch vụ hoặc bác sĩ phụ trách có thể sửa, xóa điều trị và xét nghiệm theo quyền. Dịch vụ bị xóa không còn tính phí. Lịch chỉ sửa được khi chờ thực hiện. DELETE lịch chuyển trạng thái sang Cancelled, lịch vẫn xuất hiện trong lịch sử.
- Ra viện tự tạo hóa đơn. Kế toán có thể PUT hóa đơn chưa thu với `{"coveragePercent":70,"note":"Điều chỉnh mức hưởng"}`. DELETE lưu bản cũ rồi hủy hóa đơn chưa thu. POST `/invoices` với `{"admissionId":1}` lập lại theo mức hưởng đã chốt khi nhập viện, dịch vụ thực tế và thời điểm ra viện. Thay 1 bằng mã ca thật. Không thể tạo trùng hoặc sửa, hủy hóa đơn đã thu.
- Báo cáo và nhật ký do hệ thống sinh, chỉ hỗ trợ đọc và tìm kiếm. Xem lịch sử bệnh án tại `/admissions/{stay}/audit?q=...`, thay đổi dịch vụ tại `/admissions/{stay}/changes?q=...`, hóa đơn tại `/admissions/{stay}/invoice-history`. Truy cập tùy vai trò. Các bản lưu trước thay đổi nằm trong RecordAudit và ChangeHistory.
