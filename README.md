# Flappy Bird Unity Project

## Tổng quan dự án
Đây là một dự án game Flappy Bird đơn giản được phát triển bằng Unity Engine, sử dụng C# programming language. Game có cơ chế điều khiển chú chim bay qua các chướng ngại vật và ghi điểm.

## Kiến thức đã học được từ project

### 1. Unity Game Development Fundamentals

#### Project Structure
- **Assets/**: Chứa tất cả tài nguyên game (scripts, sprites, scenes)
- **Scripts/**: Tổ chức các C# scripts logic game
- **ProjectSettings/**: Cấu hình project Unity
- Unity Version: `6000.2.5f1` (Unity 2024.2.5f1)

#### MonoBehaviour Lifecycle
- `Start()`: Khởi tạo một lần khi object được tạo
- `Update()`: Chạy mỗi frame, xử lý logic game
- `FixedUpdate()`: Dành cho physics updates (được comment trong BirdScript)

### 2. C# Programming trong Unity

#### Input System
**BirdScript.cs** - Sử dụng Unity Input System mới:
```csharp
public InputActionReference flapAction; // Hành động flap
public InputActionReference fireAction; // Hành động fire
_moveDirection = flapAction.action.ReadValue<Vector2>();
```
- Đọc input từ Input Action References
- Xử lý trigger events: `fireAction.action.triggered`

#### Physics 2D
**Rigidbody2D Control**:
```csharp
rb.bodyType = RigidbodyType2D.Dynamic;    // Cho phép physics
rb.bodyType = RigidbodyType2D.Kinematic;  // Tắt physics
rb.linearVelocity = Vector2.up * moveSpeed; // Điều khiển velocity
```

### 3. Game Mechanics Implementation

#### Bird Movement (BirdScript.cs)
- **Flap Mechanism**: Khi nhấn input, bird được đẩy lên bởi force
- **Gravity**: Sử dụng Dynamic Rigidbody để bird tự rơi xuống
- **Stop Mechanism**: Fire action để dừng bird (Kinematic mode)
- **Game State Management**: `birdAlive` flag để kiểm soát input
- **Collision Detection**: `OnCollisionEnter2D` để xử lý va chạm

#### Pipe System
**PipeSpawnScript.cs** - Sinh chướng ngại vật:
```csharp
public float spawnRate = 4;  // Khoảng thời gian spawn
public float heightOffset = 10; // Độ cao ngẫu nhiên
```
- Timer-based spawning system
- Random height generation: `Random.Range(lowestPoint, highestPoint)`
- Object instantiation: `Instantiate(pipe, position, rotation)`

**PipeMoveScript.cs** - Di chuyển pipes:
```csharp
transform.position += Vector3.left * moveSpeed * Time.deltaTime;
```
- Smooth movement sử dụng `Time.deltaTime`
- Object destruction khi ra khỏi deadZone: `Destroy(gameObject)`

#### Scoring System
**LogicScript.cs** - Quản lý điểm số:
```csharp
public void IncrementScore(int amount = 1)
{
    playerScore += amount;
    RenderScore();
}

public void RestartGame()
{
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}

public void GameOver()
{
    gameOverScreen.SetActive(true);
}
```
- UI Text integration để hiển thị score
- Context Menu để test trong Editor: `[ContextMenu("Increment Score")]`
- Game Over screen management
- Scene restart functionality với `SceneManager.LoadScene()`

**MiddlePipeScript.cs** - Trigger scoring:
```csharp
private void OnTriggerEnter2D(Collider2D collision)
{
    if (collision.gameObject.layer == 3) // Player Layer
    {
        logic.IncrementScore();
    }
}
```
- Collision detection với layer system
- FindGameObjectWithTag để tìm Logic object

### 4. Unity Features Sử Dụng

#### Component System
- Mỗi script là một component độc lập
- Public fields tự động hiện trong Inspector
- Component communication qua references

#### GameObject Management
- Naming objects: `gameObject.name = "Joe Birdington"`
- Tag system: `FindGameObjectWithTag("Logic")`
- Layer system cho collision detection

#### Debug System
- `Debug.Log()` statements để theo dõi game flow
- Context Menu cho testing functions

### 5. Game Design Patterns

#### Separation of Concerns
- **BirdScript**: Chỉ xử lý player control
- **PipeSpawnScript**: Chỉ sinh obstacles
- **PipeMoveScript**: Chỉ di chuyển objects
- **LogicScript**: Chỉ quản lý scoring
- **MiddlePipeScript**: Chỉ detect scoring triggers

#### Object Pooling Concept
- Destroy objects khi không cần thiết để tối ưu performance
- Spawn/Destroy pattern thay vì object pooling (cơ bản)

### 6. Performance Considerations

#### Frame-Independent Movement
```csharp
Time.deltaTime // Đảm bảo movement nhất quán ở mọi framerate
```

#### Efficient Object Management
- DeadZone system để cleanup objects
- Timer-based spawning thay vì spawn mỗi frame

### 7. Unity Editor Integration

#### Inspector Workflow
- Public variables tự động xuất hiện trong Inspector
- Dễ dàng tweak parameters không cần code
- Context Menu cho testing

#### Prefab System
- Pipe prefab để spawn multiple instances
- Reusable components

## Kỹ năng phát triển từ project

1. **Unity Basics**: Navigation, component system, prefabs
2. **C# Programming**: OOP concepts, Unity API usage
3. **Physics 2D**: Rigidbody, collision detection, layers
4. **Input System**: Modern Unity Input System
5. **Game Loop**: Update patterns, timing
6. **UI Programming**: Text components, score display
7. **Object Management**: Instantiation, destruction, finding objects
8. **Debugging**: Log statements, testing methods
9. **Scene Management**: Loading/reloading scenes, game state control
10. **Game Over Logic**: Collision detection và state management

## Assets Structure

### Scripts (.cs files)
- `BirdScript.cs`: Player control, input handling, collision detection
- `LogicScript.cs`: Score management, game over/restart logic
- `PipeSpawnScript.cs`: Procedural pipe generation với timer
- `PipeMoveScript.cs`: Object movement và cleanup
- `MiddlePipeScript.cs`: Score trigger detection

### Art Assets
- `unitytut-birdbody.png`: Bird sprite chính
- `unitytut-birdwingup.png`, `unitytut-birdwingdown.png`: Animation frames
- `unitytut-pipe.png`: Pipe obstacle sprite
- `unitytut-cloud.png`: Background element

### Prefabs
- `Pipe.prefab`: Reusable pipe obstacle với colliders

### Input Actions
- `PlayerActions.inputactions`: Unity Input System configuration

## Game Features Implemented

### Core Gameplay
- ✅ Bird flying với gravity simulation
- ✅ Flap input control
- ✅ Pipe obstacles với random heights
- ✅ Collision detection
- ✅ Score system
- ✅ Game Over screen
- ✅ Restart functionality

### Technical Features
- ✅ Object spawning/destruction
- ✅ Timer-based mechanics
- ✅ Input System integration
- ✅ Layer-based collision
- ✅ Scene management
- ✅ UI integration

## Cải tiến có thể thực hiện

1. **Object Pooling**: Thay vì Destroy/Instantiate liên tục
2. **Animation System**: Bird wing flapping animations
3. **Audio System**: Sound effects và background music
4. **Particle Effects**: Death effects, score effects
5. **Save System**: High score persistence
6. **Menu System**: Main menu, settings menu
7. **Mobile Controls**: Touch input support
8. **Visual Polish**: Parallax scrolling backgrounds