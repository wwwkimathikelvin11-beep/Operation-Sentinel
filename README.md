# Operation Sentinel

A Unity-based FPS game featuring player combat, enemy AI, and dynamic gameplay mechanics.

## Project Structure

```
Assets/
├── Scripts/
│   ├── PlayerController.cs      # Player movement and camera control
│   ├── PlayerHealth.cs          # Player health and damage system
│   ├── Weapon.cs                # Weapon firing and damage mechanics
│   ├── EnemyAI.cs               # Enemy detection and attack behavior
│   ├── EnemyHealth.cs           # Enemy health and death system
│   ├── GameManager.cs           # Game state and kill tracking
│   └── BulletImpact.cs          # Bullet impact effects
├── Prefabs/
│   ├── Player/
│   ├── Enemy/
│   └── Weapon/
└── Scenes/
    └── MainScene/
```

## Game Features

### Player System
- **PlayerController**: First-person movement with sprint capability
  - WASD for movement
  - Left Shift for sprinting
  - Mouse for camera control
  - Configurable move/sprint speed and mouse sensitivity

- **PlayerHealth**: Health management and death system
  - Max health: 100 HP
  - Takes damage from enemies
  - Triggers game over on death

- **Weapon**: Raycast-based shooting system
  - 100m range
  - 25 damage per hit
  - 0.15s fire rate
  - Left Click to fire

### Enemy System
- **EnemyAI**: NavMesh-based pathfinding and combat
  - Detection range: 20m
  - Attack range: 10m
  - 1s attack cooldown
  - 10 damage per attack
  - Autonomous enemy navigation

- **EnemyHealth**: Enemy health and destruction
  - Max health: 100 HP
  - Dies when health reaches 0
  - Increments kill counter

### Game Management
- **GameManager**: Singleton pattern game state management
  - Kill tracking
  - Game over handling
  - Level restart after 3 seconds

### Visual Effects
- **BulletImpact**: Temporary bullet impact objects
  - Auto-destroys after 3 seconds

## Setup Instructions

1. **Create a new Unity project** (3D)
2. **Import all scripts** into `Assets/Scripts/`
3. **Configure NavMesh**:
   - Bake NavMesh for your level
   - Ensure enemies are on the NavMesh
4. **Set up Player Prefab**:
   - Add CharacterController component
   - Attach PlayerController, PlayerHealth, Weapon scripts
   - Assign camera holder transform
5. **Set up Enemy Prefab**:
   - Add NavMeshAgent component
   - Attach EnemyAI, EnemyHealth scripts
   - Assign player transform reference
6. **Create GameManager** in scene:
   - Attach GameManager script
7. **Configure Input Settings**:
   - Ensure "Fire1" and movement axes are set

## Configuration

### PlayerController
- `moveSpeed`: 5 units/sec
- `sprintSpeed`: 8 units/sec
- `mouseSensitivity`: 2

### Weapon
- `range`: 100 units
- `damage`: 25 HP
- `fireRate`: 0.15 seconds

### EnemyAI
- `detectionRange`: 20 units
- `attackRange`: 10 units
- `attackCooldown`: 1 second
- `damage`: 10 HP

### PlayerHealth / EnemyHealth
- `maxHealth`: 100 HP

## Controls

| Key | Action |
|-----|--------|
| W/A/S/D | Move |
| Left Shift | Sprint |
| Mouse | Look Around |
| Left Click | Fire Weapon |
| ESC | Unlock Cursor (in editor) |

## Development

This project demonstrates:
- Character controller implementation
- Raycast-based shooting mechanics
- NavMesh AI pathfinding
- Health/damage systems
- Singleton pattern for game management
- Scene reloading on game over

## License

Open source - feel free to modify and extend!

## Author

Created for Operation Sentinel
