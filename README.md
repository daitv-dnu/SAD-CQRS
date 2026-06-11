# CQRS Example Project

Một ví dụ đơn giản về kiến trúc CQRS:
- `CommandService` - nhận yêu cầu tạo người dùng
- `EventConsumerService` - Đồng bộ dữ liệu giữa WriteDB và ReadDB
- `QueryService` - truy vấn dữ liệu người dùng

## Yêu cầu

- .NET 9 SDK
- Docker và Docker Compose (nếu muốn chạy Kafka/Zookeeper)
- `git` (nếu cần sao chép mã nguồn)

## Cài đặt

1. Mở terminal hoặc PowerShell.
2. Điều hướng đến thư mục dự án:

```powershell
cd "d:\OLD\TEACHING\Sofware Architechture and Design - DOCS\LAB\CQRS\CQRS"
```

3. Kiểm tra cài đặt .NET:

```powershell
dotnet --version
```

## Chạy Kafka và Zookeeper bằng Docker Compose

Từ thư mục `CQRS`:

```powershell
docker compose up -d
```

Kiểm tra container đã chạy:

```powershell
docker compose ps
```

## Chạy dịch vụ .NET

Bạn có thể chạy từng dịch vụ riêng lẻ bằng `dotnet run` từ thư mục `CQRS`:

```powershell
dotnet run --project CommandService/CommandService.csproj
```

```powershell
dotnet run --project EventConsumerService/EventConsumerService.csproj
```

```powershell
dotnet run --project QueryService/QueryService.csproj
```

Hoặc mở solution `CQRS.sln` trong Visual Studio và chạy các dịch vụ tương ứng.

## Chạy tự động bằng `auto_run.bat` (Windows)

> Trước khi chạy, phải cấu hình lại các đường dẫn trong `auto_run.bat` nếu vị trí dự án của bạn khác.

1. Mở `auto_run.bat` bằng Notepad hoặc trình soạn thảo.
2. Sửa các đường dẫn nếu thư mục dự án của bạn khác:

```bat
start cmd /k "echo CommandService - RUNNING & cd D:\OLD\TEACHING\Sofware Architechture and Design - DOCS\LAB\CQRS\CQRS\CommandService & start msedge http://localhost:5179/swagger/index.html & dotnet run"
```

3. Lặp lại với `EventConsumerService` và `QueryService` nếu cần.
4. Lưu tệp và chạy:

```powershell
auto_run.bat
```

> Lưu ý: `auto_run.bat` sẽ mở nhiều cửa sổ CMD mới và khởi chạy từng dịch vụ.

## Chạy tự động bằng `running.sh` (Linux/macOS hoặc WSL)

> Trước khi chạy, phải cấu hình lại các đường dẫn trong `running.sh` nếu vị trí dự án của bạn khác.

1. Mở `running.sh` bằng trình soạn thảo.
2. Cập nhật các biến đường dẫn nếu vị trí dự án khác:

```bash
COMMAND_SERVICE_PATH="/mnt/d/OLD/TEACHING/Sofware Architechture and Design - DOCS/LAB/CQRS/CQRS/CommandService"
EVENT_CONSUMER_SERVICE_PATH="/mnt/d/OLD/TEACHING/Sofware Architechture and Design - DOCS/LAB/CQRS/CQRS/EventConsumerService"
QUERY_SERVICE_PATH="/mnt/d/OLD/TEACHING/Sofware Architechture and Design - DOCS/LAB/CQRS/CQRS/QueryService"
```

3. Chắc chắn `gnome-terminal` có sẵn hoặc dùng terminal phù hợp.
4. Chạy tệp:

```bash
bash running.sh
```

> Lưu ý: `running.sh` khởi chạy `dotnet run` cho mỗi dịch vụ và mở Microsoft Edge với Swagger UI.

## Cách dùng

- `CommandService` chịu trách nhiệm tạo người dùng.
- `EventConsumerService` lắng nghe sự kiện từ Kafka.
- `QueryService` cung cấp API truy vấn dữ liệu người dùng.

## Ghi chú

- Nếu bạn dùng Docker Compose, hãy đảm bảo `kafka` và `zookeeper` đã khởi động trước khi chạy dịch vụ.
- Nếu cần dừng Docker Compose:

```powershell
docker compose down
```
