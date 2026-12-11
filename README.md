

# HỆ THỐNG ĐĂNG KÝ SỰ KIỆN VÀ CHECK-IN

## 1. Giới thiệu

**Hệ thống đăng ký sự kiện và check-in** là dự án được xây dựng nhằm hỗ trợ tổ chức, quản lý sự kiện, tiếp nhận đăng ký của người tham gia và theo dõi hoạt động check-in.

Dự án sử dụng kiến trúc chia thành nhiều thành phần dịch vụ, kết hợp REST API, cơ sở dữ liệu PostgreSQL, RabbitMQ và SignalR để hướng tới khả năng xử lý nghiệp vụ và cập nhật dữ liệu theo thời gian thực.

Hiện tại, dự án đã hoàn thành nền tảng hạ tầng, cơ sở dữ liệu và chức năng quản lý sự kiện.

## 2. Công nghệ sử dụng

| Thành phần | Công nghệ |
|---|---|
| Ngôn ngữ lập trình | C# |
| Nền tảng | ASP.NET Core .NET 10 |
| ORM | Entity Framework Core 10 |
| Cơ sở dữ liệu | PostgreSQL 16 |
| Message Broker | RabbitMQ |
| Giao tiếp thời gian thực | SignalR (trong kế hoạch triển khai Dashboard) |
| Container | Docker, Docker Compose |
| Môi trường phát triển | Windows, Visual Studio Code |
| Môi trường chạy Docker | Ubuntu trên WSL 2 |

## 3. Kiến trúc và cấu trúc dự án

Dự án được tổ chức thành các project riêng biệt:

```text
HeThongDangKySuKienVaCheckIn/
│
├── EventSystem.slnx
├── docker-compose.yml
├── .env.example
├── .gitignore
├── README.md
│
├── EventApi/
│   ├── Controllers/
│   ├── Data/
│   ├── DTOs/
│   │   ├── Requests/
│   │   └── Responses/
│   ├── Exceptions/
│   ├── Middleware/
│   ├── Migrations/
│   ├── Services/
│   │   └── Interfaces/
│   ├── Program.cs
│   └── appsettings.json
│
├── DashboardService/
│
├── DashboardClient/
│
├── AuditWorker/
│
└── Shared/
    ├── DTOs/
    ├── Entities/
    ├── Enums/
    └── Events/
```

### Vai trò các thành phần

- **EventApi:** Cung cấp REST API và xử lý nghiệp vụ quản lý sự kiện.
- **DashboardService:** Thành phần dự kiến xử lý dữ liệu Dashboard và giao tiếp thời gian thực.
- **DashboardClient:** Ứng dụng client dự kiến kết nối DashboardService.
- **AuditWorker:** Dịch vụ nền dự kiến tiếp nhận sự kiện và ghi nhật ký hoạt động.
- **Shared:** Chứa các entity, enum và event được sử dụng chung giữa các project.

## 4. Chức năng hệ thống

### 4.1. Các chức năng đã hoàn thành

**Giai đoạn 1 – Xây dựng hạ tầng và cơ sở dữ liệu**

- Thiết lập PostgreSQL 16 bằng Docker Compose.
- Thiết lập RabbitMQ Management.
- Cấu hình volume để lưu trữ dữ liệu lâu dài.
- Xây dựng các entity chính:
  - Event
  - Participant
  - Registration
  - CheckIn
  - AuditLog
- Xây dựng ApplicationDbContext.
- Tạo và áp dụng EF Core Migration.
- Thiết lập các khóa chính, khóa ngoại, unique constraint và index.
- Cấu hình biến môi trường và thông tin kết nối.

**Giai đoạn 2 – Quản lý sự kiện**

- Tạo sự kiện.
- Xem danh sách sự kiện.
- Tìm kiếm sự kiện theo từ khóa.
- Lọc sự kiện theo địa điểm.
- Lọc sự kiện theo khoảng thời gian bắt đầu (`startFrom`, `startTo`) và thời gian kết thúc (`endFrom`, `endTo`), gồm biên, theo UTC.
- Lọc sự kiện theo trạng thái suy ra từ thời gian hiện tại (`status`: `upcoming` = chưa bắt đầu, `ongoing` = đang diễn ra, `completed` = đã kết thúc).
- Phân trang dữ liệu.
- Sắp xếp danh sách sự kiện.
- Xem chi tiết sự kiện.
- Cập nhật sự kiện.
- Xóa sự kiện theo các điều kiện nghiệp vụ.
- Kiểm tra dữ liệu đầu vào và xử lý lỗi tập trung.
- Tích hợp Swagger để kiểm thử REST API.

### 4.2. Các chức năng dự kiến triển khai

**Giai đoạn 3 – Quản lý người tham gia và đăng ký**

- Quản lý thông tin người tham gia.
- Đăng ký tham gia sự kiện.
- Kiểm tra điều kiện đăng ký và sức chứa sự kiện.
- Ngăn đăng ký trùng lặp.
- Hủy đăng ký.
- Phát thông điệp đăng ký và hủy đăng ký qua RabbitMQ.

**Giai đoạn 4 – Check-in và xử lý thông điệp**

- Tạo mã check-in cho đăng ký.
- Xác thực thông tin đăng ký.
- Ngăn check-in nhiều lần.
- Lưu thời gian check-in.
- Phát thông điệp khi người tham gia check-in.
- Hoàn thiện cơ chế trao đổi thông điệp qua RabbitMQ.

**Giai đoạn 5 – Dashboard thời gian thực**

- Xây dựng DashboardService.
- Tích hợp SignalR Hub.
- Xây dựng DashboardClient.
- Cập nhật số lượng đăng ký và check-in theo thời gian thực.

**Giai đoạn 6 – Audit và hoàn thiện hệ thống**

- Hoàn thiện AuditWorker.
- Tiếp nhận các thông điệp nghiệp vụ.
- Lưu nhật ký hoạt động vào PostgreSQL.
- Kiểm thử tích hợp toàn hệ thống.
- Hoàn thiện tài liệu và hướng dẫn triển khai.

## 5. Yêu cầu môi trường

Trước khi chạy dự án, cần chuẩn bị:

- Windows.
- .NET SDK 10.
- Visual Studio Code.
- Ubuntu trên WSL 2.
- Docker Engine.
- Docker Compose.
- Git.

Lưu ý: Mã nguồn và các lệnh .NET được thực hiện trên Windows. Docker Engine và Docker Compose chạy bên trong Ubuntu WSL 2.

## 6. Hướng dẫn cài đặt và chạy

### Bước 1. Tải mã nguồn

```powershell
git clone https://github.com/thanhtung151666/HeThongDangKySuKienVaCheckIn.git

cd HeThongDangKySuKienVaCheckIn
```

### Bước 2. Cấu hình biến môi trường

Tạo file `.env` từ file mẫu:

```powershell
Copy-Item .env.example .env
```

Mở file `.env`, điền các giá trị cấu hình phù hợp với môi trường của bạn.

Không đưa mật khẩu thật hoặc thông tin bí mật lên GitHub.

### Bước 3. Khởi động PostgreSQL và RabbitMQ

Mở PowerShell và chạy:

```powershell
wsl -d Ubuntu -- docker compose up -d --wait
```

Kiểm tra trạng thái container:

```powershell
wsl -d Ubuntu -- docker compose ps
```

### Bước 4. Cấu hình thông tin kết nối cho ứng dụng

Ứng dụng .NET chạy trên Windows nên sử dụng `localhost` để kết nối đến các cổng đã được Docker Compose công bố.

Ví dụ:

- PostgreSQL: `localhost:5432`
- RabbitMQ: `localhost:5672`
- RabbitMQ Management: `http://localhost:15672`

Đảm bảo các biến môi trường hoặc User Secrets đã được cấu hình theo tên mà ứng dụng đang sử dụng.

Lưu ý: .NET không tự động đọc file `.env`. Cần nạp biến môi trường vào phiên PowerShell hoặc sử dụng User Secrets/Environment Variables.

### Bước 5. Khôi phục package và build dự án

Tại thư mục gốc dự án, chạy:

```powershell
dotnet restore EventSystem.slnx

dotnet build EventSystem.slnx
```

### Bước 6. Chạy EventApi

```powershell
dotnet run --project EventApi -- --urls http://localhost:5041
```

Nếu cổng 5040 khả dụng, có thể sử dụng cổng mặc định của ứng dụng.

### Bước 7. Truy cập API và Swagger

Khi EventApi đã khởi động thành công:

- Swagger UI: `http://localhost:5041/`
- Swagger JSON: `http://localhost:5041/swagger/v1/swagger.json`
- OpenAPI JSON: `http://localhost:5041/openapi/v1.json`

## 7. Danh sách API hiện tại

| Phương thức | Endpoint | Chức năng |
|---|---|---|
| POST | `/events` | Tạo sự kiện |
| GET | `/events` | Lấy danh sách sự kiện |
| GET | `/events/{id}` | Xem chi tiết sự kiện |
| PUT | `/events/{id}` | Cập nhật sự kiện |
| DELETE | `/events/{id}` | Xóa sự kiện |

API danh sách hỗ trợ phân trang, tìm kiếm, lọc địa điểm và sắp xếp.

### Tham số của `GET /events`

| Tham số | Mô tả |
|---|---|
| `page`, `pageSize` | Phân trang (trang bắt đầu từ 1, `pageSize` tối đa 100). |
| `keyword` | Tìm kiếm theo tên sự kiện, không phân biệt hoa thường. |
| `location` | Lọc theo địa điểm, không phân biệt hoa thường. |
| `startFrom` / `startTo` | Lọc theo thời gian bắt đầu: `StartTime >= startFrom`, `StartTime <= startTo` (gồm biên, ISO 8601, theo UTC). |
| `endFrom` / `endTo` | Lọc theo thời gian kết thúc: `EndTime >= endFrom`, `EndTime <= endTo` (gồm biên, ISO 8601, theo UTC). |
| `status` | Lọc theo trạng thái tính từ thời gian hiện tại (UTC): `upcoming` (`StartTime > now`), `ongoing` (`StartTime <= now < EndTime`), `completed` (`EndTime <= now`). Không phân biệt hoa thường. |
| `sortBy`, `descending` | Sắp xếp: `startTime` (mặc định), `endTime`, `createdAt`, `capacity`, `name`; `descending=true` để giảm dần. |

Validation: định dạng ngày giờ sai, `startFrom > startTo`, `endFrom > endTo` hoặc `status` không thuộc ba giá trị trên đều trả lỗi **400** theo JSON lỗi thống nhất `ApiErrorResponse`. `totalCount` được tính sau khi áp dụng toàn bộ bộ lọc, nên phân trang luôn đúng với dữ liệu đã lọc.

## 8. Cấu trúc cơ sở dữ liệu

Các bảng chính hiện có:

| Bảng | Mô tả |
|---|---|
| Events | Lưu thông tin sự kiện |
| Participants | Lưu thông tin người tham gia |
| Registrations | Lưu thông tin đăng ký |
| CheckIns | Lưu thông tin check-in |
| AuditLogs | Lưu nhật ký hoạt động |
| __EFMigrationsHistory | Theo dõi lịch sử Migration của EF Core |

Cơ sở dữ liệu sử dụng các ràng buộc khóa ngoại, unique constraint, index và check constraint để bảo đảm tính toàn vẹn dữ liệu.

## 9. Kiểm thử

Trong giai đoạn 2, các API quản lý sự kiện đã được kiểm thử với kết quả:

- Tổng số trường hợp kiểm thử: 27.
- Số trường hợp thành công: 27.
- Số trường hợp thất bại: 0.

Kiểm thử bổ sung cho `GET /events` (lọc theo khoảng thời gian và trạng thái, 2026-12-11):

- Tổng số trường hợp kiểm thử: 26.
- Số trường hợp thành công: 26.
- Số trường hợp thất bại: 0.

Bao gồm: lọc theo từng khoảng (`startFrom`, `startTo`, `endFrom`, `endTo`, cả hai biên), biên gồm trọn hai đầu, từng trạng thái `upcoming`/`ongoing`/`completed` (kể cả viết hoa), không có kết quả phù hợp, các trường hợp lỗi 400 (khoảng nghịch `From > To`, định dạng ngày giờ sai, `status` lạ), kết hợp nhiều bộ lọc, phân trang sau khi lọc và hồi quy các API cũ (keyword/location, sắp xếp, `POST`/`GET by id`/`PUT`/`DELETE`).

Các nội dung kiểm thử bao gồm tạo, xem, tìm kiếm, lọc, phân trang, cập nhật, xóa sự kiện, kiểm tra dữ liệu đầu vào và xử lý các trường hợp vi phạm quy tắc nghiệp vụ.

## 10. Quản lý phiên bản

Dự án sử dụng Git và GitHub để quản lý mã nguồn.

Repository:

https://github.com/thanhtung151666/HeThongDangKySuKienVaCheckIn


## 11. Tác giả

**Dự án:** Hệ thống đăng ký sự kiện và check-in

**Nền tảng:** ASP.NET Core .NET 10

**Ngôn ngữ:** C#

**Cơ sở dữ liệu:** PostgreSQL

**Quản lý mã nguồn:** Git và GitHub

