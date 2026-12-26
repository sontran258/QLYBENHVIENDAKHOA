# Bàn giao nghiệp vụ nội trú

## Nhập viện đến ra viện

```mermaid
flowchart TD
    A[Admin đăng ký bệnh nhân và thẻ BHYT] --> B[Chọn giường trống và bác sĩ cùng khoa]
    B --> C[Nhập viện và giữ giường]
    C --> D[Bác sĩ lập bệnh án]
    D --> E[Điều trị, chăm sóc, xét nghiệm]
    E --> F[Đặt lịch phẫu thuật hoặc thủ thuật nếu có]
    F --> G{Đã tổng kết và xử lý hết lịch chờ?}
    G -- Chưa --> H[Hoàn thành hoặc hủy lịch, bổ sung tổng kết]
    H --> G
    G -- Rồi --> I[Ra viện, khóa hồ sơ, trả giường và lập hóa đơn]
    I --> J[Kế toán xác nhận thu tiền]
    J --> K[Bệnh nhân xem hồ sơ và hóa đơn]
```

Các đường dẫn bên dưới dùng tiền tố `/api`. `{id}` là mã đợt nhập viện trả về ở bước 2.

| Bước | Thao tác | Kết quả |
|---|---|---|
| 1 | Admin gọi `POST /patients`, tra `GET /doctors` và `GET /beds` | Hồ sơ bệnh nhân, tài khoản, danh sách bác sĩ và giường |
| 2 | `POST /admissions` với patientId, doctorId, bedId | Giữ giường, chốt đơn giá và mức hưởng BHYT cho đợt này |
| 3 | Bác sĩ gọi `PUT /admissions/{id}/record` với revision bằng 0 | Tạo phiên bản 1 và ghi audit |
| 4 | `POST /admissions/{id}/treatments` hoặc `POST /admissions/{id}/lab-results` | Ghi dịch vụ, chi phí và điều kiện hưởng |
| 5 | `POST /admissions/{id}/surgeries` và `PATCH /admissions/{id}/surgeries/{surgeryId}` | Tạo lịch Surgery hoặc Procedure, sau đó Completed hoặc Cancelled |
| 6 | Lấy revision từ `GET /admissions/{id}/record`, dùng PUT cập nhật tổng kết | Mỗi lần sửa tăng revision. Xem người sửa, thời gian, lý do và dữ liệu trước sau tại `GET /admissions/{id}/audit` |
| 7 | Bác sĩ gọi `POST /admissions/{id}/discharge` | Trả về invoiceId. Lập hóa đơn, trả giường và khóa hồ sơ cùng giao dịch |
| 8 | Kế toán tra `GET /invoices?id={invoiceId}` rồi `POST /invoices/{invoiceId}/pay` | Ghi người thu và thời điểm. Lần thu thứ hai trả 409 |

## Mẫu bệnh án điện tử

Ví dụ phần tổng kết gửi bằng PUT sau khi đã tạo phiên bản 1. Các nội dung minh họa không phải hướng dẫn điều trị.

```json
{
  "revision": 1,
  "symptoms": "Triệu chứng mô phỏng",
  "diagnosis": "Chẩn đoán cập nhật (mẫu)",
  "treatmentPlan": "Kế hoạch mô phỏng",
  "summary": "Đã hoàn tất đợt mô phỏng",
  "changeReason": "Bổ sung tổng kết"
}
```

Khi đọc, API ghép năm phần của hồ sơ.

| Phần | Nội dung mẫu |
|---|---|
| admission | Nguyễn An (mẫu), sinh 10/04/1995, phòng 101, giường 101-A, bác sĩ An, thời điểm vào và ra viện |
| record | Triệu chứng, chẩn đoán, kế hoạch, tổng kết, phiên bản, người cập nhật, thời gian và lý do |
| treatments | Chăm sóc mẫu, 100.000 đồng, có tính BHYT |
| labResults | Xét nghiệm mẫu, 50.000 đồng, ngoài phạm vi BHYT |
| surgeries | Một ca phẫu thuật đã hủy và một thủ thuật hoàn thành giá 200.000 đồng |

## Công suất giường

`GET /api/reports/occupancy` tính tại thời điểm gọi. Mỗi phòng có công suất bằng số giường có bệnh nhân chưa ra viện chia cho số giường đang hoạt động, nhân 100. Kết quả là null nếu phòng không có giường hoạt động.

| Thời điểm minh họa | Khoa | Phòng | Hoạt động | Đang dùng | Trống | Công suất |
|---|---|---|---:|---:|---:|---:|
| Sau nhập viện | Nội tổng hợp | 101 | 2 | 1 | 1 | 50% |
| Sau ra viện | Nội tổng hợp | 101 | 2 | 0 | 2 | 0% |
| Sau ra viện | Ngoại tổng hợp | 201 | 1 | 0 | 1 | 0% |

## Viện phí và chi phí theo khoa

`GET /api/reports/costs?from=2026-12-01T00:00:00Z&to=2027-01-01T00:00:00Z` lọc theo ngày lập hóa đơn từ mốc đầu đến trước mốc cuối, tối đa 366 ngày. Nếu không truyền tham số, API lấy từ đầu ngày UTC cách đây 30 ngày đến trước đầu ngày sau 31 ngày. Cùng quy ước áp dụng cho lịch tại `GET /api/surgeries`. File [BaoCao.sql](../Database/BaoCao.sql) lấy 30 ngày gần nhất đến thời điểm chạy.

Tiền giường tính theo mỗi 24 giờ bắt đầu, tối thiểu một ngày. Chỉ tính thủ thuật và phẫu thuật đã hoàn thành. Trong mô hình này tiền giường và dịch vụ có `covered=true` được nhân với mức hưởng của đợt nhập viện, sau đó làm tròn đến đồng. Đây là quy ước cho bài tập.

| Khoản mục một ca mẫu | Tổng (đồng) | Đủ điều kiện BHYT (đồng) |
|---|---:|---:|
| Giường | 250.000 | 250.000 |
| Chăm sóc | 100.000 | 100.000 |
| Xét nghiệm | 50.000 | 0 |
| Thủ thuật | 200.000 | 200.000 |
| Phẫu thuật đã hủy | 0 | 0 |
| **Tổng** | **600.000** | **550.000** |

Với mức hưởng 80%, BHYT mô phỏng chi trả 440.000 đồng. Bệnh nhân chịu 160.000 đồng. Chỉ tiêu PatientDue là phần bệnh nhân chịu ban đầu. Outstanding là phần chưa thu, về 0 sau khi kế toán xác nhận.
