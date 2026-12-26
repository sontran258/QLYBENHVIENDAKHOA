# Tra cứu mã nguồn theo chức năng

Mở [QLYBENHVIENDAKHOA.sln](../QLYBENHVIENDAKHOA.sln) trong Visual Studio. Khi sửa một chức năng, tìm dòng tương ứng và mở liên kết tới file cần chỉnh.

| Nghiệp vụ | API | BLL | DAL | Model tiêu biểu |
|---|---|---|---|---|
| Đăng nhập | [AuthController](../API/Controllers/AuthController.cs) | [AccountService](../BLL/Services/AccountService.cs) | [AccountRepository](../DAL/Repositories/AccountRepository.cs) | [Account](../Model/Security/Account.cs) |
| Nhân viên | [StaffController](../API/Controllers/StaffController.cs) | [StaffService](../BLL/Services/StaffService.cs) | [StaffRepository](../DAL/Repositories/StaffRepository.cs) | [Nurse](../Model/Entities/Nurse.cs) |
| Khoa | [DepartmentsController](../API/Controllers/DepartmentsController.cs) | [DepartmentService](../BLL/Services/DepartmentService.cs) | [DepartmentRepository](../DAL/Repositories/DepartmentRepository.cs) | [Department](../Model/Entities/Department.cs) |
| Phòng | [WardsController](../API/Controllers/WardsController.cs) | [WardService](../BLL/Services/WardService.cs) | [WardRepository](../DAL/Repositories/WardRepository.cs) | [Ward](../Model/Entities/Ward.cs) |
| Giường | [BedsController](../API/Controllers/BedsController.cs) | [BedService](../BLL/Services/BedService.cs) | [BedRepository](../DAL/Repositories/BedRepository.cs) | [Bed](../Model/Entities/Bed.cs) |
| Bệnh nhân | [PatientsController](../API/Controllers/PatientsController.cs) | [PatientService](../BLL/Services/PatientService.cs) | [PatientRepository](../DAL/Repositories/PatientRepository.cs) | [Patient](../Model/Entities/Patient.cs) |
| Nhập viện | [AdmissionsController](../API/Controllers/AdmissionsController.cs) | [AdmissionService](../BLL/Services/AdmissionService.cs) | [AdmissionRepository](../DAL/Repositories/AdmissionRepository.cs) | [Admission](../Model/Entities/Admission.cs) |
| Bệnh án và audit | [MedicalRecordsController](../API/Controllers/MedicalRecordsController.cs) | [MedicalRecordService](../BLL/Services/MedicalRecordService.cs) | [MedicalRecordRepository](../DAL/Repositories/MedicalRecordRepository.cs) | [PatientChart](../Model/Responses/PatientChart.cs) |
| Điều trị | [TreatmentsController](../API/Controllers/TreatmentsController.cs) | [TreatmentService](../BLL/Services/TreatmentService.cs) | [TreatmentRepository](../DAL/Repositories/TreatmentRepository.cs) | [Treatment](../Model/Entities/Treatment.cs) |
| Xét nghiệm | [LabResultsController](../API/Controllers/LabResultsController.cs) | [LabResultService](../BLL/Services/LabResultService.cs) | [LabResultRepository](../DAL/Repositories/LabResultRepository.cs) | [LabResult](../Model/Entities/LabResult.cs) |
| Phẫu thuật, thủ thuật | [SurgeriesController](../API/Controllers/SurgeriesController.cs) | [SurgeryService](../BLL/Services/SurgeryService.cs) | [SurgeryRepository](../DAL/Repositories/SurgeryRepository.cs) | [Surgery](../Model/Entities/Surgery.cs) |
| Ra viện và viện phí | [BillingController](../API/Controllers/BillingController.cs) | [BillingService](../BLL/Services/BillingService.cs) | [BillingRepository](../DAL/Repositories/BillingRepository.cs) | [Invoice](../Model/Entities/Invoice.cs) |
| Báo cáo | [ReportsController](../API/Controllers/ReportsController.cs) | [ReportService](../BLL/Services/ReportService.cs) | [ReportRepository](../DAL/Repositories/ReportRepository.cs) | [BedOccupancy](../Model/Reports/BedOccupancy.cs) |
| Kiểm tra kết nối | [HealthController](../API/Controllers/HealthController.cs) | [SystemService](../BLL/Services/SystemService.cs) | [SystemRepository](../DAL/Repositories/SystemRepository.cs) | [HealthStatus](../Model/Responses/HealthStatus.cs) |

Trong Swagger và Postman, tên chức năng dùng tiếng Việt có dấu. Trong mã C#, các hàm nghiệp vụ dùng tiếng Việt không dấu. Ví dụ, tìm `TraCuuBenhNhan` để xem chức năng tra cứu bệnh nhân ở API, BLL và DAL. Tên nhóm và thao tác trên Swagger lấy từ thuộc tính `DisplayName` trong từng controller.

## Cách dữ liệu đi qua bốn project

Ví dụ khi gọi `PUT /api/admissions/{id}/record`, API nhận [SaveRecordRequest](../Model/Requests/SaveRecordRequest.cs) và kiểm tra vai trò bác sĩ. BLL kiểm tra bác sĩ phụ trách, trạng thái ra viện và phiên bản. DAL ghi bệnh án trong giao dịch SQL. Trigger lưu lịch sử thay đổi. API trả về [SavedRevision](../Model/Responses/SavedRevision.cs) để dùng cho lần sửa tiếp theo.

Project [Model](../Model/Model.csproj) không tham chiếu API, BLL hoặc DAL. Các kiểu trong Model được ba project này dùng chung.

| Thư mục | Nội dung |
|---|---|
| [Entities](../Model/Entities/) | Dữ liệu nghiệp vụ đọc từ SQL. Một số kiểu bao gồm thông tin liên kết từ nhiều bảng. |
| [Requests](../Model/Requests/) | Tham số đăng nhập, tạo, sửa và đăng ký dữ liệu. Các thuộc tính kiểm tra đầu vào được API sử dụng. |
| [Responses](../Model/Responses/) | Kết quả tạo mới, phiên bản bệnh án, hồ sơ tổng hợp, tạm tính phí và kết quả ra viện. |
| [Billing](../Model/Billing/) | Đợt nằm viện, tổng dịch vụ và số tiền dùng khi lập hóa đơn. |
| [Reports](../Model/Reports/) | Công suất giường và chi phí theo khoa. |
| [Security](../Model/Security/) | Tài khoản nội bộ và nhóm vai trò. API thông tin cá nhân chỉ trả về CurrentUser. |
| [Validation](../Model/Validation/) | Quy tắc kiểm tra số tiền nguyên theo VNĐ. |

## Sáu API tra cứu bổ sung

Các đường dẫn dùng GET và Bearer token. Mã `{id}` trong đường dẫn admissions là mã đợt nhập viện.

| Đường dẫn | Nội dung | Quyền |
|---|---|---|
| `/api/nurses` | Y tá và điều dưỡng đang hoạt động, kèm khoa | Admin và nhân viên lâm sàng |
| `/api/beds/available?departmentId=1` | Giường đang hoạt động và chưa có người nằm. Bỏ departmentId để xem tất cả khoa | Admin và nhân viên lâm sàng |
| `/api/patients/{patientId}/admissions` | Lịch sử các đợt nhập viện mà người gọi được phép xem | Admin, bác sĩ phụ trách, y tá hoặc điều dưỡng cùng khoa trong đợt đang mở, chính bệnh nhân |
| `/api/admissions/{id}/treatments` | Danh sách điều trị và chăm sóc | Người có quyền đọc bệnh án |
| `/api/admissions/{id}/lab-results` | Danh sách kết quả xét nghiệm | Người có quyền đọc bệnh án |
| `/api/admissions/{id}/fee-estimate` | Số tiền tạm tính theo dịch vụ đã ghi nhận, tiền giường và mức BHYT mô phỏng. Không ghi hóa đơn. Sau ra viện trả 409 | Bác sĩ phụ trách hoặc chính bệnh nhân |

## Các file dùng chung

- [HospitalRegistration.cs](../API/Configuration/HospitalRegistration.cs) đăng ký service, repository và kết nối theo từng yêu cầu.
- [AdmissionAccessService.cs](../BLL/Services/AdmissionAccessService.cs) kiểm tra quyền theo người bệnh, bác sĩ, khoa và trạng thái nội trú.
- [DbSession.cs](../DAL/Data/DbSession.cs) chia sẻ kết nối và giao dịch giữa các repository.
- [DemoService.cs](../BLL/Services/DemoService.cs) tạo tài khoản thử khi chạy tùy chọn `--seed-demo` lần đầu.
- [Postman Collection](../Postman/Hospital.postman_collection.json) chạy cả luồng chính và các trường hợp bị từ chối.
