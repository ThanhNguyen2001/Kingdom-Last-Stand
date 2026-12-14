# TECHNICAL & GAME DESIGN DOCUMENT: KINGDOM LAST STAND
**Thể loại:** Tower Defense (2D Top-Down)
**Engine:** Unity 6.3 LTS (C#)
**Mục đích tài liệu:** Đóng vai trò là "Hợp đồng kỹ thuật" (Single Source of Truth) giúp đội ngũ Code (GitHub Copilot) và đội ngũ Editor/Level Design (Microsoft Copilot) làm việc độc lập mà vẫn khớp nối 100%.

---

## 1. CẤU TRÚC THƯ MỤC DỰ ÁN (PROJECT FOLDER STRUCTURE)
Mọi file tạo ra bắt buộc phải tuân thủ đúng đường dẫn sau:

```text
Assets/
├── _Project/
│   ├── Art/                 # Sprites, Models, Materials, Animations
│   ├── Audio/               # SFX, BGM
│   ├── Data/                # Chứa các file ScriptableObject (.asset)
│   │   ├── Towers/          # SO_Tower_Archer, SO_Tower_Cannon, ...
│   │   ├── Enemies/         # SO_Enemy_Goblin, SO_Enemy_Orc, ...
│   │   ├── Buffs/           # SO_Buff_Burn, SO_Buff_Freeze, ...
│   │   └── Levels/          # SO_Level_01 đến SO_Level_20
│   ├── Prefabs/
│   │   ├── Towers/          # P_Tower_Archer, P_Tower_Cannon, ...
│   │   ├── Enemies/         # P_Enemy_Goblin, P_Enemy_Orc, ...
│   │   ├── Projectiles/     # P_Bullet_Arrow, P_Bullet_Cannon, ...
│   │   ├── Effects/         # P_VFX_Explosion, P_VFX_Freeze, ...
│   │   ├── Levels/          # P_Level_01 đến P_Level_20 (Đánh dấu Addressable)
│   │   └── UI/              # P_UI_TowerSlot, P_UI_HealthBar
│   ├── Scenes/
│   │   ├── MainMenu.unity
│   │   └── Gameplay.unity
│   └── Scripts/
│       ├── Core/            # Singleton, EventBus, ObjectPool, SaveSystem, GameManager
│       ├── Towers/          # TowerBase, TowerTargeting, Strategies (ITargetStrategy)
│       ├── Projectiles/     # ProjectileBase, Arrow, Cannonball, LightningChain
│       ├── Enemies/         # EnemyBase, EnemyFSM, States (Move, Attack, Die)
│       ├── Buffs/           # IBuffable, BuffDecorator, Burn, Freeze, Poison, Shock
│       ├── Waves/           # WaveSpawner, LevelDataSO, WaveDataSO
│       ├── UI/              # UIManager, HUDController, BuildMenuUI
│       └── Editor/          # CustomEditor tools (WaveEditor, LevelGenerator)
```

---

## 2. CÀI ĐẶT UNITY PROJECT (TAGS, LAYERS & SORTING LAYERS)
* **Tags:**
  * `Enemy` (Gán cho tất cả Prefab quái vật)
  * `TowerSpot` (Gán cho các ô đất trống cho phép xây tháp)
  * `Castle` (Gán cho nhà chính/điểm cuối đường đi)
* **Layers (Physics):**
  * Layer 6: `GroundEnemy` (Quái đi bộ: Goblin, Orc, Tank, Boss)
  * Layer 7: `FlyingEnemy` (Quái bay: Flying Bat)
  * Layer 8: `TowerSpot` (Dùng cho Raycast khi click chuột xây tháp)
  * Layer 9: `Projectile`
* **Layer Collision Matrix:** Chỉ cho phép `Projectile` va chạm với `GroundEnemy` và `FlyingEnemy`.

---

## 3. HỆ THỐNG THÔNG SỐ CÂN BẰNG GAME (GAME BALANCING DATA)

### 3.1. Thông số Tháp (Towers) - Cấp 1 (Cơ bản)
Mỗi tháp có 3 cấp độ nâng cấp. Khi nâng cấp: `Damage * 1.4`, `Range * 1.1`, `FireRate * 1.15`, `UpgradeCost = BaseCost * 0.8 * CurrentLevel`.

| Tên Tháp (ID) | Giá Xây (Gold) | Sát thương (Damage) | Tốc độ bắn (Attacks/s) | Tầm bắn (Range) | Mục tiêu (Target Layer) | Hiệu ứng đặc biệt |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **Archer Tower** (`Tower_Archer`) | 50 | 15 | 1.5 | 6.0 | Ground & Flying | Đơn mục tiêu, đạn bay nhanh. |
| **Cannon Tower** (`Tower_Cannon`) | 80 | 35 | 0.6 | 4.5 | Ground Only | Nổ diện rộng (AoE Radius: `1.8`). |
| **Ice Tower** (`Tower_Ice`) | 70 | 5 | 1.0 | 4.0 | Ground & Flying | Gây hiệu ứng **Freeze** (Làm chậm 40% trong 2.5s). |
| **Lightning Tower** (`Tower_Lightning`) | 100 | 25 | 0.8 | 5.0 | Ground & Flying | Giật sét chuỗi (Tối đa 3 mục tiêu, giảm 20% dmg mỗi lần nảy) + **Shock**. |

### 3.2. Thông số Quái vật (Enemies)
| Tên Quái (ID) | Máu (Max HP) | Tốc độ (Move Speed) | Giáp (Armor) | Vàng rơi (Gold Reward) | Sát thương vào Castle | Loại (Layer) |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **Goblin** (`Enemy_Goblin`) | 60 | 3.2 | 0 | 10 | 1 | GroundEnemy |
| **Orc** (`Enemy_Orc`) | 150 | 2.0 | 5 | 20 | 2 | GroundEnemy |
| **Tank** (`Enemy_Tank`) | 450 | 1.1 | 15 | 40 | 5 | GroundEnemy |
| **Flying Bat** (`Enemy_Bat`) | 80 | 2.8 | 0 | 15 | 1 | FlyingEnemy (Bay thẳng từ Spawn tới Castle) |
| **Boss (Orc Warlord)** (`Enemy_Boss`) | 2000 | 1.0 | 25 | 150 | 20 | GroundEnemy (Kỹ năng: Gầm thét tăng 30% tốc chạy cho đồng minh xung quanh mỗi 10s) |

### 3.3. Thông số Hiệu ứng (Buffs / Status Effects - Decorator Pattern)
* **Burn (Cháy):** Gây `5` sát thương chuẩn mỗi `0.5s` trong `3.0s`.
* **Freeze (Đóng băng):** Giảm `40%` tốc độ di chuyển trong `2.5s`.
* **Poison (Độc):** Gây `3%` máu hiện tại của quái mỗi `1.0s` trong `4.0s`, giảm `50%` hiệu quả hồi máu.
* **Shock (Tê liệt):** Làm choáng (Tốc độ = `0`) trong `0.5s` và tăng `15%` sát thương nhận vào trong `2.0s`.

---

## 4. HỢP ĐỒNG KỸ THUẬT (CLASS, INTERFACE & INSPECTOR FIELDS)
*Đây là phần bắt buộc phải khớp tên 100% giữa Code và Unity Inspector.*

### 4.1. Core Systems (`Namespace: KingdomLastStand.Core`)
1. **`EventBus` (Static Class):**
   * `Action<EnemyBase> OnEnemyDead`
   * `Action<int> OnWaveComplete` (int: waveIndex)
   * `Action OnGameOver`
   * `Action OnLevelWin`
   * `Action<int> OnGoldChanged` (int: currentGold)
   * `Action<int> OnLivesChanged` (int: currentLives)
2. **`ObjectPoolManager` (Singleton MonoBehaviour):**
   * Inspector Fields: `[SerializeField] private List<PoolItem> poolItems;` (Struct gồm: `string poolTag`, `GameObject prefab`, `int initialSize`).
   * Public Methods: `GameObject SpawnFromPool(string tag, Vector3 position, Quaternion rotation)`, `void ReturnToPool(string tag, GameObject obj)`.
   * *Quy ước Pool Tags:* `"Bullet_Arrow"`, `"Bullet_Cannon"`, `"Enemy_Goblin"`, `"Enemy_Orc"`, `"Enemy_Tank"`, `"Enemy_Bat"`, `"Enemy_Boss"`, `"VFX_Explosion"`.
3. **`SaveSystem` (Static Class):**
   * Lưu file JSON tại `Application.persistentDataPath + "/savegame.json"`.
   * Class `SaveData`: `int unlockedLevel` (mặc định 1), `int totalGems` (mặc định 0), `List<string> unlockedTowerIDs` (mặc định: `["Tower_Archer", "Tower_Cannon"]`).
4. **`GameManager` (Singleton MonoBehaviour):**
   * Inspector Fields: `[SerializeField] private int startingGold = 150;`, `[SerializeField] private int startingLives = 20;`, `[SerializeField] private Transform levelContainer;`
   * Sử dụng `UnityEngine.AddressableAssets` để load Prefab Level theo key `"Level_01"` -> `"Level_20"`.

### 4.2. ScriptableObjects (`Namespace: KingdomLastStand.Data`)
1. **`TowerDataSO`** (`[CreateAssetMenu(menuName = "KLS/Tower Data")]`):
   * `public string towerID;`
   * `public string towerName;`
   * `public Sprite icon;`
   * `public int buildCost;`
   * `public float baseDamage;`
   * `public float baseFireRate;`
   * `public float baseRange;`
   * `public LayerMask targetLayer;`
   * `public string projectilePoolTag;`
   * `public BuffDataSO applyBuff;` (Có thể null)
2. **`EnemyDataSO`** (`[CreateAssetMenu(menuName = "KLS/Enemy Data")]`):
   * `public string enemyID;`
   * `public string poolTag;`
   * `public float maxHP;`
   * `public float moveSpeed;`
   * `public float armor;`
   * `public int goldReward;`
   * `public int castleDamage;`
   * `public bool isFlying;`
3. **`BuffDataSO`** (`[CreateAssetMenu(menuName = "KLS/Buff Data")]`):
   * `public enum BuffType { Burn, Freeze, Poison, Shock }`
   * `public BuffType buffType;`
   * `public float duration;`
   * `public float value;` (Sát thương hoặc % làm chậm)
   * `public float tickInterval;`
4. **`LevelDataSO`** (`[CreateAssetMenu(menuName = "KLS/Level Data")]`):
   * `public int levelNumber;`
   * `public string levelAddressableKey;` (VD: `"Level_01"`)
   * `public int startingGold;`
   * `public List<WaveInfo> waves;` (Struct `WaveInfo`: `float delayBeforeWave`, `List<EnemyGroup> groups` -> Struct `EnemyGroup`: `EnemyDataSO enemyData`, `int count`, `float spawnInterval`).

### 4.3. Components & Prefab Hierarchy Quy Ước
1. **Prefab Level (`P_Level_01` ... `P_Level_20`):**
   * Root Object tên `Level_XX` gắn script `LevelController`:
     * `[SerializeField] private Transform spawnPoint;`
     * `[SerializeField] private Transform castlePoint;`
     * `[SerializeField] private List<Transform> waypoints;` (Các điểm rẽ trên đường đi).
2. **Prefab Tháp (`P_Tower_XXX`):**
   * Root Object gắn `TowerController`:
     * `[SerializeField] private TowerDataSO towerData;`
     * `[SerializeField] private Transform turretHead;` (Phần đầu tháp xoay theo quái)
     * `[SerializeField] private Transform firePoint;` (Điểm sinh ra đạn)
   * Child Object: `TurretHead` -> Child Object: `FirePoint`.
3. **Prefab Quái (`P_Enemy_XXX`):**
   * Root Object gắn `EnemyBase`, `EnemyFSM`, `Collider` (IsTrigger = true), `Rigidbody` (IsKinematic = true):
     * `[SerializeField] private EnemyDataSO enemyData;`
     * `[SerializeField] private Slider hpSlider;` (World Space Canvas gắn trên đầu quái).
4. **Prefab Đạn (`P_Bullet_XXX`):**
   * Root Object gắn `ProjectileBase`, `Collider` (IsTrigger = true):
     * `[SerializeField] private float speed = 15f;`
     * `[SerializeField] private bool isAoE = false;`
     * `[SerializeField] private float aoeRadius = 0f;`
     * `[SerializeField] private string hitVFXTag;`

---

## 5. TIẾN TRÌNH 20 LEVEL (PROGRESSION DESIGN)
* **Level 1 - 4:** Chỉ có Goblin và Orc (3 - 5 waves/level). Vàng khởi đầu: 150.
* **Level 5:** Xuất hiện **Boss 1** ở Wave cuối (Wave 5). Mở khóa `Tower_Ice` sau khi thắng.
* **Level 6 - 9:** Xuất hiện **Flying Bat** (Yêu cầu người chơi dùng Archer/Ice/Lightning vì Cannon không bắn được quái bay).
* **Level 10:** Xuất hiện **Boss 2** + đợt càn quét của Flying Bat. Mở khóa `Tower_Lightning` sau khi thắng.
* **Level 11 - 14:** Xuất hiện **Tank** (Giáp cao, cần Cannon hoặc Buff Poison/Burn để bào máu).
* **Level 15:** Xuất hiện **Boss 3** được hộ tống bởi Tank.
* **Level 16 - 19:** Kết hợp tổng lực tất cả các loại quái (6 - 8 waves/level).
* **Level 20 (Final):** 10 Waves, Wave 10 có **2 Boss** xuất hiện cùng lúc.