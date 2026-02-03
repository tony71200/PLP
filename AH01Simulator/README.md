# AH01 Simulator

## Mục tiêu
- Mô phỏng vai trò **AH01 (client)** để kết nối đến ISP host qua TCP/IP.
- Gửi các lệnh chính của protocol: `AH01.LINK.START`, `AH01.STITCH.START`, `AH01.STITCH.END`.
- Cho phép cấu hình payload, IP/Port local (bind) và theo dõi log TX/RX.

## Các hàm/khối quan trọng
- `Simulator` (UI chính)
  - `BuildSimulateCases()`: tạo danh sách lệnh mô phỏng cho combobox.
  - `InitParamsGrid()`: khởi tạo bảng cấu hình payload cho `STITCH.START`.
  - `ConnectUiAsync()` / `DisconnectUiAsync()`: kết nối/ngắt kết nối host.
  - `CheckClientEndpoint()`: kiểm tra IP/Port local (Auto/Manual).
  - `UpdateUiConnected()` + `_blinkTimer`: cập nhật trạng thái kết nối.
- `AH01Client` (TCP client)
  - `ConnectAsync()` / `DisconnectAsync()`: quản lý vòng đời kết nối.
  - `SendHeartbeatAsync()`: gửi `AH01.LINK.START`.
  - `SendStitchStartAsync()` / `SendStitchEndAsync()`: gửi lệnh stitching.
  - `SendLinkEndAsync()`: thông báo host khi client ngắt kết nối.
  - `SetLocalEndpoint()`: bind IP/Port cục bộ trước khi connect (manual).

## Lưu đồ hoạt động
```mermaid
flowchart TD
    A[Start AH01 Simulator] --> B[Chọn Auto/Manual IP/Port]
    B --> C[Check IP/Port (nếu cần)]
    C --> D[Connect to Host]
    D --> E{Kết nối thành công?}
    E -- No --> F[Hiển thị lỗi / log]
    E -- Yes --> G[Chọn lệnh mô phỏng]
    G --> H[Send LINK.START / STITCH.START / STITCH.END]
    H --> I[Nhận phản hồi từ Host]
    I --> J{Ngắt kết nối?}
    J -- Yes --> K[Send LINK.END]
    K --> L[Disconnect]
    J -- No --> G
