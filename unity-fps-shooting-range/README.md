# Unity: FPS shooting range

Individual coursework (Unity 6): a first-person shooting range with weapon handling, AI targets and a complete menu flow.

| File | What it does |
|---|---|
| `Assets/WeaponSwitching.cs` | Switches weapons with number keys and the mouse wheel. Each weapon has its own ammo and a coroutine reload. Raycast shooting applies damage, impact effects and physics force, and updates the score |
| `Assets/Target.cs` | A target with a `NavMeshAgent` that chases and faces the player within a radius, takes damage, plays its death animation and then loads the game-over scene |
| `Assets/FrameRateManager.cs` | Fills a UI dropdown and sets `Application.targetFrameRate` (uncapped, 240, 165, 144, …) |
| `Assets/PauseMenu.cs`, `Assets/MainMenu.cs` | Pause (time scale) and scene navigation |
| `Assets/PlayerMovment.cs`, `Assets/MouseLook.cs` | CharacterController movement and mouse-look |
| `Assets/SoundManger.cs`, `Assets/sound.cs` | A simple named-sound manager |

The weapon models, environment, particle effects, animations and menu artwork are licensed third-party content and are not included.
