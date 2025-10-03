# Demo RabbitMQ với Producer & Consumer (.NET + Docker)

Dự án minh họa Message Queue bằng RabbitMQ với hai dịch vụ:
- Producer: gửi message vào queue.
- Consumer: nhận và xử lý message từ queue.

---

## Yêu cầu
- Docker & Docker Compose
- .NET 6+ (nếu chạy Producer/Consumer bên ngoài Docker)

---

## Chạy nhanh bằng Docker

Build và chạy (chạy toàn bộ stack: RabbitMQ + Producer + Consumer)
```bash
docker compose build
docker compose up 
```

Docker sẽ khởi chạy:

RabbitMQ (UI tại http://localhost:15672
, user/pass: guest/guest)

Producer

Consumer




