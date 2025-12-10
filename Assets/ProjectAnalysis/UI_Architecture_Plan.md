# Kế Hoạch Thiết Kế Hệ Thống UI/Canvas Tái Sử Dụng

Để đảm bảo hệ thống UI có thể hoạt động hiệu quả ở cả Gameplay, MainMenu và các Scene khác, chúng ta sẽ áp dụng mô hình **Global Manager + Scene Controller**.

## 1. Cấu Trúc Hệ Thống

### A. Core Managers (Global - DontDestroyOnLoad)
Các Manager này tồn tại xuyên suốt game, không bị hủy khi load scene mới.
*   **`GameManager`**: Quản lý trạng thái game (Intro, Menu, Playing, Paused, GameOver).
*   **`GlobalUIManager`**: Quản lý các UI dùng chung (Loading Screen, Global Popups, Fading effects).

### B. Scene UI Controllers (Local - Theo Scene)
Mỗi Scene sẽ có một Canvas chính và một Controller điều khiển logic riêng cho Scene đó.
*   **`MainMenuUI`**: Quản lý các nút Play, Settings, Quit trong Main Menu.
*   **`GameplayUI` (Hiện tại là `UIManager`)**:
    *   Quản lý HUD (Health Bar, Ammo, Mini-map).
    *   Quản lý Menu Pause, Settings trong game.
    *   Lắng nghe sự kiện từ Player và Level Manager.

## 2. Quy Tắc Giao Tiếp (Event-Driven)
Để code không bị phụ thuộc chặt chẽ (Coupling), chúng ta sử dụng **C# Events** hoặc **Observer Pattern**.

*   **Player -> UI**:
    *   `PlayerHealth` không gọi trực tiếp `UIManager`.
    *   `PlayerHealth` bắn sự kiện: `event Action<float, float> OnHealthChanged`.
    *   `UIManager` đăng ký lắng nghe sự kiện này và cập nhật Slider.
    *   **Lợi ích**: Có thể test Player mà không cần UI, hoặc thay đổi UI mà không cần sửa code Player.

*   **UI -> Game**:
    *   Nút "Pause" trên UI gọi `GameManager.Instance.TogglePause()`.

## 3. Bản Thiết Kế Prefab (Reusable)

Chúng ta sẽ tạo các Prefab riêng biệt cho từng thành phần để dễ dàng lắp ghép vào Canvas của Scene mới.

1.  **Prefab `UI_HUD`**:
    *   Chứa Health Bar, Ammo Count, Score.
    *   Script: `HUDController` (Chỉ quản lý hiển thị).
    *   Dùng trong: Tất cả các Level Game.

2.  **Prefab `UI_PauseMenu`**:
    *   Chứa nút Resume, Restart, Quit.
    *   Script: `PauseMenuController`.
    *   Dùng trong: Tất cả các Level Game (thậm chí Main Menu nếu muốn dùng lại Settings).

3.  **Prefab `UI_System`**:
    *   Chứa Global Event System, Canvas Scaler (Setting chuẩn).
    *   Drop vào scene mới là có ngay chuẩn UI.

## 4. Lộ Trình Triển Khai

1.  **Hiện Tại (Done)**:
    *   Đã kết nối `PlayerHealth` tới `UIManager` thông qua Event.
    *   `UIManager` trong Scenes hiện tại đóng vai trò là `GameplayUI`.
    
2.  **Tương Lai**:
    *   Tách `UIManager` thành `GameplayUIManager`.
    *   Tạo `MainMenuScene` và script `MainMenuManager`.
    *   Đóng gói Canvas hiện tại thành Prefab `P_GameplayCanvas`.

## 5. Implementation Notes (Lưu ý cho Dev)
- Luôn sử dụng `Canvas Scaler` với chế độ "Scale With Screen Size" (Reference Resolution thường là 1920x1080).
- Các Script quản lý UI nên đặt trong namespace `Core.UI` hoặc `Manager.UI` để tránh trùng tên.
- Sử dụng `DOTween` (nếu có) cho các hiệu ứng UI (Fade, Slide) thay vì Animation Controller của Unity để tối ưu hiệu năng.
