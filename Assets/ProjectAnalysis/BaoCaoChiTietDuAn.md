# BÁO CÁO KỸ THUẬT CHI TIẾT DỰ ÁN GAME 2D UNITY

Tài liệu này cung cấp cái nhìn toàn diện về kiến trúc, nguyên lý hoạt động và cách triển khai các hệ thống trong dự án.

---

## MỤC LỤC

1.  **KIẾN TRÚC TỔNG THỂ**
    -   Các Pattern Sử Dụng
2.  **CHI TIẾT CÁC HỆ THỐNG**
    -   Hệ Thống Người Chơi (Player)
    -   Hệ Thống Camera
    -   Trí Tuệ Nhân Tạo (AI & Enemy)
    -   Môi Trường & Tương Tác
    -   Hệ Thống UI & UX
    -   Quản Lý Game (Manager)
    -   Hệ Thống Vũ Khí
    -   Hệ Thống Nhắm Bắn (Aim)
    -   Hệ Thống Âm Thanh
    -   Chi Tiết Camera Control
3.  **HƯỚNG DẪN NGƯỜI CHƠI (USER GUIDE)**
    -   Mục Tiêu
    -   Bảng Điều Khiển
    -   Mẹo Chơi
4.  **CÁCH THIẾT LẬP (SETUP & CONFIGURATION)**
    -   Thêm Kẻ Địch Mới
    -   Thiết Lập Scene Mới
    -   Cấu Hình Camera Aim
    -   Cấu Hình UI Leaderboard
5.  **KỸ THUẬT NỔI BẬT**

---

## 1. KIẾN TRÚC TỔNG THỂ (SOFTWARE ARCHITECTURE)

Dự án sử dụng kiến trúc **Component-Based** đặc trưng của Unity kết hợp với các mẫu thiết kế (Design Patterns) phổ biến để quản lý luồng dữ liệu và trạng thái game.

### Các Pattern Sử Dụng:

-   **Singleton Pattern**:
    -   Áp dụng cho các Manager (`GameManager`, `UIManager`, `SoundManager`).
    -   Đảm bảo chỉ có một instance duy nhất tồn tại và dễ dàng truy cập từ bất kỳ đâu thông qua `Instance`.

-   **Finite State Machine (FSM)**:
    -   Áp dụng cho AI (`EnemyBase`).
    -   Quản lý các trạng thái hành vi: `Idle` <-> `Patrol` <-> `Chase` <-> `Attack`.

-   **Observer/Event Pattern**:
    -   Sử dụng C# Events (`Action`) để liên kết lỏng lẻo giữa các module.
    -   Ví dụ: `PlayerHealth` bắn sự kiện `OnHealthChanged`, và `UIManager` lắng nghe để cập nhật thanh máu mà không cần tham chiếu ngược.

-   **Persistent Objects**:
    -   Sử dụng `DontDestroyOnLoad` để giữ các object quan trọng (Player, Camera, UI, Managers) sống sót qua các màn chơi (Scene).

---

## 2. CHI TIẾT CÁC HỆ THỐNG (SYSTEM BREAKDOWN)

### 2.1. Hệ Thống Người Chơi (Player System)

Các script xoay quanh GameObject Player:

-   **`PlayerMovement.cs`**:
    -   **Nguyên lý**: Sử dụng `Rigidbody2D` để vật lý hóa di chuyển.
    -   **Kỹ thuật**: Check chạm đất (`GroundCheck`) bằng `Physics2D.Raycast`. Xử lý Jump và Double Jump.

-   **`PlayerHealth.cs`**:
    -   **Chức năng**: Quản lý HP, sát thương, hồi máu.
    -   **Cơ chế Bất tử (Invulnerability)**: Coroutine `ImmunityRoutine` ngắn sau khi dính đòn.
    -   **Cơ chế Chết**: Kích hoạt Animation -> Disable Input -> Fade màn hình -> Hồi sinh tại `RespawnPoint` hoặc Game Over.

-   **`PlayerCombat.cs`**:
    -   **Hệ thống Bomb**: Lưu trữ số lượng bomb (Max 3). Sử dụng timer (`recoilTimer`) để hồi phục bomb theo thời gian thực.
    -   **Ném Bomb**: Instantiate Prefab bomb, thêm lực `AddForce` và `Torque` để tạo hiệu ứng vật lý rơi tự do.

### 2.2. Hệ Thống Camera (Camera System)

Camera được thiết kế để dynamic và bám theo người chơi qua các Scene.

-   **`CameraAimController.cs`**:
    -   **Cinemachine**: Tích hợp `CinemachineCamera` để follow mục tiêu.
    -   **Dynamic Target**: Khi load Scene mới, tự động tìm `GameObject` có tag "CameraTarget" hoặc fallback về Player.
    -   **Aiming**: Dịch chuyển tâm Camera về phía con chuột khi nhấn chuột phải (Lerp position).

-   **`SceneCameraConfiner.cs`**:
    -   **Mục đích**: Giới hạn Camera không quay ra ngoài map.
    -   **Hoạt động**: Mỗi Scene có một `PolygonCollider2D` bao quanh map. Script này tự động tìm Camera và gán Collider đó vào `CinemachineConfiner2D` khi Scene load.

### 2.3. Trí Tuệ Nhân Tạo (AI & Enemy)

Kẻ địch kế thừa từ class cha `EnemyBase.cs`.

-   **Cơ chế Tìm Player**:
    -   **Tối ưu**: Không tìm `GameObject.Find` mỗi frame. AI tìm Player ở `Start()` và định kỳ (mỗi khóa 60 frames) nếu mất dấu.

-   **Trạng Thái (States)**:
    1.  **Patrol**: Di chuyển qua lại giữa điểm, check tường/vực thẳm bằng Raycast.
    2.  **Chase**: Khi Player vào `detectionRange` và `CanSeePlayer()` (không bị tường che), chuyển sang đuổi.
    3.  **Attack**: Khi đủ gần (`attackRange`), dừng lại và tấn công (Animation Trigger).

-   **Drone AI**:
    -   Biến thể bay, bỏ qua trọng lực (GravityScale = 0), di chuyển theo đường chim bay.

### 2.4. Môi Trường & Tương Tác (Environment & Interaction)

-   **Rương Báu (`InteractableChest.cs`)**:
    -   **Logic**: Khi lại gần, hiển thị nhắc nhở "Press F to Open".
    -   **Cơ chế Rơi đồ (Loot Explosion)**: Sử dụng lực đẩy (`AddForce` + `Random Direction`) để bắn các vật phẩm ra khỏi rương, tạo cảm giác phần thưởng "bung lụa".
    -   **Loot Table**: Có thể cấu hình tỷ lệ rớt các loại item khác nhau (Health, Money, Weapon).

-   **Vật Phẩm (`PickupItem.cs`)**:
    -   **Phân Loại**:
        -   **Health**: Hồi máu ngay lập tức.
        -   **Money/Card**: Cộng tài nguyên vào `GameManager`.
        -   **Weapon**: Mở khóa súng mới trong `WeaponSwitcher`.
    -   **Safety Delay**: Có một khoảng thời gian chờ (`delayPickupTime = 3s`) sau khi spawn ra từ rương mới có thể nhặt, ngăn chặn việc người chơi spam loot mà không nhìn rõ vật phẩm.

### 2.5. Hệ Thống UI & UX

Tập trung tại `UIManager.cs`.

-   **Overlay Leaderboard**:
    -   Menu Leaderboard hiển thị đè lên MainMenu nhưng hoạt động độc lập.

-   **Animation**:
    -   Hàm `AnimateText` dùng Coroutine để tăng số dần dần (Score, Money) với bước nhảy (`step = 125`), tạo cảm giác phấn khích.

-   **Weapon HUD**:
    -   Hiển thị slot súng, đạn, icon súng đang cầm.

### 2.6. Quản Lý Game (Game Management)

-   **`GameManager.cs`**: "Bộ não" của game.
    -   **Lưu trữ**: Score, Lives, Money.
    -   **Chuyển cảnh**: Xử lý logic `OnSceneLoaded`, đặt vị trí Player tại SpawnPoint chính xác.
    -   **High Score**: Logic so sánh và lưu Top 5 điểm cao vào `PlayerPrefs` (Cục bộ).

### 2.7. Hệ Thống Vũ Khí (Weapon System)

Tập trung tại `GunController.cs` và `BulletBehavior.cs`.

-   **Các Chế Độ Bắn (`FireType`)**:
    -   **Single**: Bắn từng viên.
    -   **Burst**: Bắn loạt 3 viên (dùng Coroutine `ShootBurst` với delay nhỏ).
    -   **Auto**: Bắn liên thanh khi giữ chuột.
    -   **Shotgun**: Bắn nhiều viên (`pelletCount`) cùng lúc với góc lệch ngẫu nhiên (`spreadAngle`).

-   **Cơ Chế Bắn**:
    -   **Recoil & Accuracy**: Có độ lệch tâm (`inaccuracy`) và độ giật khi zoom (`zoomSpreadMultiplier`).
    -   **Reload**: Coroutine `Reload` animate giá trị đạn trên UI từ 0 -> Max giúp người chơi cảm nhận tiến độ nạp đạn trực quan.

-   **Đạn Vật Lý (`BulletBehavior`)**:
    -   **Normal**: Bay thẳng, hủy khi chạm tường/địch.
    -   **Chase (Homing)**: Tự động tìm target gần nhất trong `detectRadius`. Điều chỉnh hướng bay (`angularVelocity`) để đuổi theo mục tiêu.
    -   **Blast (Explosive)**: Khi chạm mục tiêu kích hoạt nổ diện rộng (`Physics2D.OverlapCircleAll`).

### 2.8. Hệ Thống Nhắm Bắn (Aiming System)

Xử lý tại `PlayerAim.cs`.

-   **Nguyên Lý**:
    -   Lấy vị trí chuột trong World Space (`Camera.main.ScreenToWorldPoint`).
    -   Tính góc quay (`Mathf.Atan2`) giữa chuột và Pivot súng.

-   **Flip Logic**:
    -   Khi chuột di chuyển sang trái nhân vật (Mouse.x < Player.x), xoay nhân vật 180 độ.
    -   **Vấn đề Flipping Súng**: Khi xoay súng quá 90 độ, súng sẽ bị lộn ngược. Script xử lý bằng cách lật Scale Y (`localScale.y = -initialScale.y`) để súng luôn hiển thị đúng chiều, không bị lộn ngược Sprite.

### 2.9. Hệ Thống Âm Thanh (Sound System)

Xử lý tại `SoundManager.cs` (Singleton).

-   **Audio Pooling**:
    -   Tạo sẵn một hồ (Pool) các AudioSource (`sfxPoolSize = 10`) để tái sử dụng, tránh việc `Instantiate/Destroy` liên tục gây Garbage Collection.
    -   Nếu hết Source trống trong Pool, tạo Source tạm và tự hủy sau khi phát.

-   **Dynamic Sound**:
    -   **Random Pitch**: Mỗi âm thanh súng/nổ có độ cao (Pitch) thay đổi ngẫu nhiên (0.9 - 1.1) để tạo sự đa dạng, tránh máy móc.
    -   **Volume Control**: Quản lý từng kênh âm lượng: Master, BGM, SFX và lưu vào `PlayerPrefs`.

-   **Background Music**:
    -   Tự động chuyển nhạc nền dựa trên Scene (`MainMenuBGM`, `Scene1BGM`).

### 2.10. Chi Tiết Camera Control (Aim Shift)

-   **Logic**:
    -   Tại `CameraAimController.cs`, khi giữ chuột phải, Camera không chỉ Zoom (`aimSize`) mà còn **dịch tâm** về phía con chuột (`panSpeed`).
    -   **Kỹ thuật**: `targetLocalPos` được cộng dồn thêm `Vector3` hướng từ Player đến Chuột (được giới hạn bởi `maxLookDistance`).
    -   **Mục đích**: Giúp người chơi nhìn xa hơn về hướng định bắn (cơ chế "Shift to Aim"), hỗ trợ quan sát kẻ địch ngoài màn hình trước khi lao vào.

---

## 3. HƯỚNG DẪN NGƯỜI CHƠI (USER GUIDE)

### 3.1. Mục Tiêu Trò Chơi
Người chơi điều khiển nhân vật đặc nhiệm xâm nhập vào căn cứ địch, tiêu diệt kẻ thù, thu thập tài nguyên và sống sót qua các màn chơi đầy rẫy hiểm nguy là các Drone tự sát và lính canh gác.

### 3.2. Bảng Điều Khiển (Controls)
| Hành Động | Phím (Keyboard/Mouse) | Mô Tả |
| :--- | :--- | :--- |
| **Di chuyển** | `W`, `A`, `S`, `D` hoặc `Arrow Keys` | Điều khiển nhân vật chạy trái/phải. |
| **Nhảy (Jump)** | `Space` | Nhảy lên (Có hỗ trợ **Double Jump**). |
| **Chạy nhanh (Run)** | Giữ `Left Shift` | Tăng tốc độ di chuyển nhưng tiêu hao thể lực (Stamina). |
| **Bắn (Shoot)** | `Chuột Trái` (Left Click) | Khai hỏa vũ khí hiện tại. |
| **Ngắm (Aim)** | Giữ `Chuột Phải` (Right Click) | Zoom camera và dịch tâm nhìn về phía trước (Shift Camera). |
| **Nạp Đạn (Reload)** | `R` | Nạp lại băng đạn. |
| **Đổi Súng** | `1`, `2` | `1`: Súng Chính (Nếu đã nhặt), `2`: Súng Lục (Mặc định). |
| **Ném Bomb** | `Q` | Ném lựu đạn gây nổ diện rộng (Tối đa 3 quả, tự hồi phục). |
| **Tương Tác** | `F` | Mở rương, nhặt súng, tương tác với môi trường. |
| **Menu Tạm Dừng** | `Esc` | Mở menu Pause/Settings. |

### 3.3. Mẹo Chơi
-   **Tiết kiệm Bomb**: Bạn chỉ có 3 quả bom và thời gian hồi phục là 7 giây/quả. Hãy dùng chúng để dọn dẹp đám đông quái vật.
-   **Aim Shift**: Sử dụng Chuột phải để nhìn xa hơn, phát hiện kẻ địch trước khi lao vào chiến đấu.
-   **Hit & Run**: Drone Kamikaze sẽ lao vào bạn và nổ tung. Hãy dụ chúng lại gần rồi nhanh chóng lùi lại hoặc bắn hạ từ xa.
-   **Stamina Management**: Đừng chạy liên tục, bạn cần thể lực để nhảy thoát khỏi các tình huống nguy hiểm.

---

## 4. CÁCH THIẾT LẬP (SETUP & CONFIGURATION)

### 4.1. Thêm Kẻ Địch Mới
1.  Tạo Prefab Enemy mới.
2.  Gán script kế thừa từ `EnemyBase` (hoặc dùng sẵn `EnemyBase`).
3.  Thiết lập: `Attack Range` (tầm đánh), `Detection Range` (tầm nhìn), `Cooldown`.
4.  Gán Animator Controller với các Parameter chuẩn: `IsMoving` (Bool), `Attack` (Trigger), `Die` (Trigger).

### 4.2. Thiết Lập Scene Mới
1.  Tạo Tilemap ranh giới map -> Add component `PolygonCollider2D` (Tick `IsTrigger` để Player không đụng đầu vào biên giới hạn ảo).
2.  Tạo GameObject rỗng tên `SceneBounds`, gán component `SceneCameraConfiner`, kéo Collider kia vào.
3.  Đặt `SpawnPoint` (Prefab) tại vị trí Player xuất hiện.

### 4.3. Cấu Hình Camera Aim
1.  Prefab `MainCamera` + `CameraAim` phải có trong Scene đầu tiên (`DontDestroyOnLoad`).
2.  Trên `CameraAimController`, chỉnh:
    -   `Aim Size`: Độ zoom khi ngắm.
    -   `Pan Speed`: Tốc độ liếc camera.

### 4.4. Cấu Hình UI Leaderboard
1.  Trong `MainMenuManager` tại Inspector:
    -   Kéo Panel Leaderboard vào.
    -   Kéo 5 TextMeshProUGUI tương ứng 5 vị trí Rank vào slot.

---

## 5. KỸ THUẬT NỔI BẬT

-   **Scene Persistence Handling**:
    -   Khắc phục lỗi Player/Camera mất kết nối khi đổi màn bằng cách dùng các sự kiện `SceneManager.sceneLoaded` để binding lại tham chiếu (`EnsureBrain`, `FindPlayer`).

-   **Performance**:
    -   Dùng `sqrMagnitude` thay vì `Distance` để so sánh khoảng cách (nhanh hơn do không khai căn).
    -   Throttling (giới hạn tần suất) các hàm nặng như `FindGameObjectWithTag`.

-   **Game Feel (Juice)**:
    -   Hiệu ứng Screen Shake (với Cinemachine Impulse - *nếu đã setup*).
    -   Freeze Frame (Hit Stop) khi trúng đòn mạnh (chưa implement nhưng architecture hỗ trợ).
    -   UI "chạy số" thay vì hiện ngay kết quả.

---

*Tài liệu được cập nhật ngày 22/12/2025.*
