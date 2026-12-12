# Coastal Rush — Đồ án Tương tác Đối tượng trong Môi trường Ảo (Unity)

**Môn học:** Đồ án tương tác đối tượng trong MTA — Lớp TH29.30  
**Đề tài:** Lập trình game đua xe địa hình 3D Coastal Rush sử dụng Unity

## Công nghệ sử dụng
- **Unity Editor:** `6000.3.30f1` (Unity 6)
- **Render Pipeline:** High Definition Render Pipeline (`HDRP 17.3.0`)
- **Packages chính:** Input System (`1.20.1`), Cinemachine (`3.1.8`), glTFast (`6.21.0`), UGUI (`2.0.0`), TextMeshPro
- **Ngôn ngữ:** C#

## Tính năng chính
- **3 chế độ chơi (`RaceDirector.Mode`):**
  - **Đua hạng (`Race`):** Thi đấu 2 vòng cùng các đối thủ AI sử dụng các dòng siêu xe khác nhau.
  - **Đua tính giờ (`TimeTrial`):** Chạy đơn qua toàn bộ cột mốc trong giới hạn 4 phút để lập kỷ lục cá nhân.
  - **Lái tự do (`FreeDrive`):** Tự do khám phá cung đường và luyện kỹ năng Drift tích điểm.
- **5 mẫu siêu xe thực tế & Gara 3D (`CarCatalog`, `GarageShowroom`):**
  - `Porsche 911 GT3 RS (992)`, `McLaren Senna`, `Ferrari SF90 XX Stradale`, `Aston Martin Valkyrie`, `McLaren 750S`.
  - Hỗ trợ gói độ động cơ theo hãng (`Zin`, `Stage 1`, `Stage 2`), nâng cấp Lốp & Phanh, chuyển 3 chế độ phuộc (`TRACK` / `SPORT` / `DRIFT`), đổi màu sơn và khí động học chủ động (DRS, Active Wing, Ground-Effect).
- **4 tay đua & 3 đường đua địa hình HDRP (`DriverCatalog`, `TrackCatalog`):**
  - 4 tay đua (`KAI VANCE`, `MARCUS COLE`, `ALEX MERCER`, `CHLOE REID`) với kỹ năng bổ trợ riêng.
  - 3 cung đường địa hình: `ĐÈO RỪNG THÔNG VEN BIỂN`, `HẺM NÚI ĐỎ HOÀNG HÔN` (địa hình dốc tới 30m) và `ĐÈO ĐÊM NEON TOUGE` (mặt đường ướt phản chiếu đèn đêm).
- **Hệ thống tương tác vật lý & sự kiện:**
  - Mô phỏng 4 bánh `WheelCollider`, Drift nối chuỗi điểm nhân hệ số tới `x5.0`, kiểm tra cột mốc `CheckGate` chống đi ngược/bỏ trạm, cứu xe về `LastSafeNode`, khói lốp & tia lửa (`TireEffects`, `VehicleImpactEffects`) và âm thanh tổng hợp (`CoastalAudio`).

## Điều khiển cơ bản
- `W` / `Mũi tên lên`: Tăng ga
- `S` / `Mũi tên xuống`: Phanh / Lùi xe
- `A` / `D` hoặc `Mũi tên trái` / `phải`: Đánh lái
- `Space`: Phanh tay / Drift
- `C`: Đổi góc nhìn Camera
- `T`: Đổi chế độ phuộc (`TRACK` / `SPORT` / `DRIFT`)
- `R`: Cứu xe về điểm đường đua an toàn gần nhất
- `Esc`: Tạm dừng / Đóng Gara

## Hướng dẫn mở dự án
1. Cài đặt **Git LFS** (`git lfs pull`) nếu clone trực tiếp từ GitHub để tải đầy đủ asset nhị phân lớn.
2. Mở **Unity Hub**, chọn **Add project from disk** và trỏ tới thư mục dự án (`CoastalRush`).
3. Mở bằng **Unity `6000.3.30f1`**, mở scene `Assets/Scenes/CoastalRush.unity` và nhấn **Play**.
