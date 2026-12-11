# Game Development Projects (Unreal Engine 5 C++ and Unity C#)

Gameplay programming from the game-development courses of my BSc in Computer Science (Video Game Development specialisation). All projects are individual coursework. The emphasis is on engine architecture: the Unreal gameplay framework and reflection system, physics queries, navigation and AI, event-driven design, rendering features and AR tracking. My graduation project has its own repository: [bloodline-rpg](https://github.com/marwan-mshati/bloodline-rpg).

| Folder | Engine | Highlights |
|---|---|---|
| [`unreal-ue5-third-person-action-cpp`](unreal-ue5-third-person-action-cpp) | Unreal Engine 5.5, C++ and Blueprints | Character controller, melee combat with sphere overlap queries, an enemy that pathfinds with the navigation system, a pickup class hierarchy built on virtual overlap handlers, a timer-driven shield, and C++ systems exposed to Blueprints through `UPROPERTY`/`UFUNCTION` |
| [`unity-camera-modes-and-shader-graph`](unity-camera-modes-and-shader-graph) | Unity 6 (URP), C# and Shader Graph | First-person, third-person and top-down cameras in one controller; physics pushing; particle trigger zones; two Shader Graph materials driven from script |
| [`unity-fps-shooting-range`](unity-fps-shooting-range) | Unity 6, C# | Raycast shooting with weapon switching, per-weapon ammo and coroutine reloads; NavMesh targets that chase the player; menus and a frame-rate setting |
| [`unity-action-rpg-prototype`](unity-action-rpg-prototype) | Unity 6, C# | NavMesh enemies, combat and player health, portals, and a physics "grab and drag" interaction driven by damped spring forces |
| [`unity-rocket-boost-extended`](unity-rocket-boost-extended) | Unity 6, C# | The GameDev.tv "Project Boost" course project, extended with an event-driven fuel system, a fuel UI and a persistent scoring singleton |
| [`unity-ar-image-tracking`](unity-ar-image-tracking) | Unity 6, AR Foundation (ARCore) | Spawning, tracking and hiding content per detected image with `ARTrackedImageManager` |

## Repository scope

Each folder contains the source I wrote (C++ classes, C# scripts, shaders and my own Blueprints) together with the files that document its engine setup: `Packages/manifest.json` and `ProjectSettings/ProjectVersion.txt` for Unity, and the `.uproject`, module files and config for Unreal. Scenes, models, animations and other licensed marketplace assets are not redistributable and are therefore not included, so the folders are source showcases rather than playable builds. Each folder's README describes its classes and the content they expect.

## Licence

All rights reserved; no open-source licence is granted. Please ask before reusing the code.
