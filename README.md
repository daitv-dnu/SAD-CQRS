# CQRS Example Project

Một ví dụ đơn giản về kiến trúc CQRS:
- `CommandService` - Xử lý các request ghi dữ liệu POST PUT PATCH DELETE
- `EventConsumerService` - Đồng bộ dữ liệu giữa WriteDB và ReadDB
- `QueryService` - Xử lý các request đọc dữ liệu GET

## Yêu cầu

- .NET 9 SDK
- Docker và Docker Compose (nếu bạn dùng Kafka/Zookeeper)

## Chạy dự án

### 1. Chuẩn bị môi trường

Mở terminal và vào thư mục gốc của dự án:

```powershell
cd "./CQRS"
```

```powershell
docker compose up -d
```

Kiểm tra trạng thái:

```powershell
docker ps
```

Truy cập vào container Kafka:

```powershell
docker exec -it kafka bash
```

Tạo topic user-events trên Kafka:

```powershell
kafka-topics \
--create \
--bootstrap-server kafka:9092 \
--replication-factor 1 \
--partitions 1 \
--topic user-events
```



### 2. RUNNING
### 2.1. Chạy từng dịch vụ

Từ thư mục `CQRS`, bạn có thể chạy từng dịch vụ riêng:

```powershell
dotnet run --project CommandService/CommandService.csproj
```

```powershell
dotnet run --project EventConsumerService/EventConsumerService.csproj
```

```powershell
dotnet run --project QueryService/QueryService.csproj
```

Hoặc mở `CQRS.sln` trong Visual Studio và chạy từng project.

## 2.2. Chạy tự động

### Windows

Sửa lại các đường dẫn đến project trong file `auto_run.bat`

`auto_run.bat` có thể mở nhiều cửa sổ CMD và chạy các dịch vụ. Nếu đường dẫn trong file không đúng, hãy sửa lại trước khi chạy.

### Linux/macOS/WSL

Sửa lại các đường dẫn đến project trong file `running.sh`

`running.sh` dùng cho môi trường tương tự Unix. Nếu bạn chạy trong WSL, cập nhật biến đường dẫn cho đúng.

## Dừng Docker

Nếu dùng Docker Compose, dừng bằng:

```powershell
docker compose down
```
