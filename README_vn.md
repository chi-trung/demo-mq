
README - RabbitMQ demo (Tiếng Việt)

Mục tiêu
- Demo nhanh Producer → Queue → Consumer bằng RabbitMQ + Docker.
- Bạn sẽ thấy Producer gửi message, Consumer nhận xử lý, và quản lý queue bằng RabbitMQ Management UI.

Yêu cầu
- Docker Desktop (hoặc Docker) đang chạy trên máy.
- (Tùy chọn) .NET 8 SDK nếu muốn chạy cục bộ thay vì Docker.

Cấu trúc dự án
- `src/Producer` - ứng dụng .NET 8 gửi message vào queue.
- `src/Consumer` - ứng dụng .NET 8 nhận message từ queue.
- `docker-compose.yml` - định nghĩa RabbitMQ + Producer + Consumer.

Quick start (Docker) - lệnh copy/paste
1) Chạy (foreground, thấy logs):

```powershell
docker compose up --build
```

2) Chạy background (detached) và xem logs:

```powershell
docker compose up --build -d
docker compose logs -f producer consumer rabbitmq
```

3) Dừng và dọn sạch (xóa images build và volumes do compose tạo):

```powershell
docker compose down --rmi all --volumes
```

4) Build sạch (bỏ cache) khi cần:

```powershell
docker compose build --no-cache
docker compose up --force-recreate -d
```

Chạy cục bộ (không dùng Docker)
1) Chạy RabbitMQ bằng Docker (chỉ broker):

```powershell
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
```

2) Trong project (cần .NET 8 SDK):

```powershell
dotnet run --project src/Producer/Producer.csproj
dotnet run --project src/Consumer/Consumer.csproj
```

Minh hoạ scale-out (tăng số consumer)
```powershell
docker compose up -d --scale consumer=3
docker compose logs -f consumer
```

Thay đổi tốc độ gửi (ví dụ để demo backlog)
- Mở `src/Producer/Program.cs`, tìm `await Task.Delay(2000);` và sửa thời gian (ms) theo ý bạn (ví dụ `500` để gửi nhanh hơn).
- Sau đó rebuild producer:

```powershell
docker compose build producer --no-cache
docker compose up -d producer
```

Ví dụ payload JSON (tùy chọn)
- Bạn có thể sửa Producer để gửi JSON như: `{ "id": 1, "text": "Hello" }` và sửa Consumer để parse JSON (tôi có thể làm giúp nếu bạn muốn).

Lệnh kiểm tra & debug hữu dụng
- Xem logs RabbitMQ:

```powershell
docker compose logs -f rabbitmq
```

- Kiểm tra containers:

```powershell
docker ps
```

Troubleshooting nhanh
- Lỗi `Cannot reach broker`: RabbitMQ chưa khởi xong — chờ vài giây và xem `docker compose logs rabbitmq`.
- Ports 15672/5672 đang bị chiếm: đổi port trong `docker-compose.yml` hoặc tắt service khác.
- Lỗi restore/build NuGet: chạy `dotnet restore` hoặc kiểm tra `Producer.csproj`/`Consumer.csproj`.
- Docker Desktop không chạy: bật Docker Desktop trước khi chạy compose.

Kịch bản thuyết trình (script, copy/paste khi nói)
Thời lượng gợi ý: 6–8 phút

- Mở đầu (30s): "Mục tiêu demo hôm nay: cho thấy Producer gửi message, queue lưu trữ, Consumer nhận xử lý." 
- Lý thuyết ngắn (60s): "RabbitMQ là message broker dùng AMQP. Producer gửi, Consumer nhận. Lợi ích: decoupling, reliability, scalability." 
- Kiến trúc (30s): Hiện sơ đồ Producer → Queue → Consumer, nói 1 câu lợi ích chính.
- Demo live (3–4 min):
	1) Chạy `docker compose up --build -d`.
	2) Mở RabbitMQ UI: http://localhost:15672 (guest/guest). Vào tab Queues, click `demo-queue`.
	3) Mở terminal và `docker compose logs -f producer consumer` — cho khán giả thấy Producer in "Sent" và Consumer in "Received".
	4) (Tùy chọn) `docker compose up -d --scale consumer=3` để minh họa phân phối message.
- Kết luận (30s): "Message queue giúp tách rời hệ thống, dễ scale và tăng khả năng chịu lỗi. Cảm ơn, tôi sẵn sàng trả lời." 

Checklist trước demo (copy/paste)
- [ ] Docker Desktop bật
- [ ] Ở thư mục: `C:\Users\Trung\Downloads\demo`
- [ ] Mở 1 terminal để tail logs, 1 trình duyệt mở RabbitMQ UI
- [ ] Slide (nếu có) sẵn sàng

Backup plan (nếu có sự cố)
- Nếu Docker không chạy: mở slide và trình bày lý thuyết, hoặc chạy cục bộ với .NET nếu có SDK.
- Nếu build quá lâu: dùng Docker compose đã build sẵn trước giờ thuyết trình hoặc show recorded logs.

Muốn tôi giúp thêm gì?
- Tôi có thể cập nhật README này nữa (thêm JSON example, healthchecks, API trigger) hoặc tạo slide PowerPoint 3 slide sẵn dùng.
- Trả lời: "Tạo slide" hoặc "Thêm JSON" để tôi làm tiếp.

