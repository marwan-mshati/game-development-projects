# Unity: action RPG prototype

An individual coursework project (Unity 6): a third-person action prototype.

| File | What it does |
|---|---|
| `Assets/Scripts/EnemeyController.cs` | NavMesh enemy that chases the player inside a look radius and turns to face them at stopping distance (radius drawn as a gizmo) |
| `Assets/Scripts/PlayerMovment.cs` | Player movement with sprint and jump, a click attack, and damage taken on contact with enemies |
| `Assets/Scripts/death.cs`, `Assets/Scripts/Kill1.cs` | Death handling and animation; clicking kills enemies |
| `Assets/Scripts/PortalTeleport.cs` | Teleports the player through portals on trigger |
| `Assets/Scripts/HealthBar.cs` | UI slider wrapper for health |
| `Assets/SimpleBarrowGrabDragger.cs` | Physics interaction: grab a wheelbarrow handle (E) and pull it with a damped spring force applied at the grip point (`AddForceAtPosition`), plus yaw torque to steer it |

The environment, characters, animations and portal effects are third-party Asset Store content and are not included. `MouseLook.cs` and `PlayerManger.cs` are reused from my FPS project.
