# Game Development Projects (Unreal Engine 5 C++ and Unity C#)

This repository collects the gameplay code I wrote for game-development coursework during my BSc in Computer Science (Video Game Development specialisation). My graduation project lives in its own repository: [bloodline-rpg](https://github.com/marwan-1246/bloodline-rpg).

| Folder | Engine | What it shows |
|---|---|---|
| [`unreal-ue5-third-person-action-cpp`](unreal-ue5-third-person-action-cpp) | Unreal Engine 5.5, C++ and Blueprints | Character controller, melee combat with overlap queries, an enemy that pathfinds with the navigation system, a pickup class hierarchy with virtual overlap handlers, a timed shield, and UPROPERTY/UFUNCTION exposure to Blueprints |
| [`unity-camera-modes-and-shader-graph`](unity-camera-modes-and-shader-graph) | Unity 6, C# and Shader Graph | First-person, third-person and top-down camera modes in one controller; physics pushing; particle trigger zones; two Shader Graph materials driven from script |
| [`unity-fps-shooting-range`](unity-fps-shooting-range) | Unity 6, C# | Raycast shooting with weapon switching, ammo and reload; NavMesh targets that chase the player; menus and a frame-rate cap setting |
| [`unity-action-rpg-prototype`](unity-action-rpg-prototype) | Unity 6, C# | NavMesh enemies that chase the player, contact damage, player health and death, portals, and a physics "grab and drag" interaction using spring forces |
| [`unity-rocket-boost-extended`](unity-rocket-boost-extended) | Unity 6, C# | A course project I extended with a fuel system with events, a fuel UI, and a scoring singleton (time and fuel bonus, best score saved) |
| [`unity-ar-image-tracking`](unity-ar-image-tracking) | Unity 6, AR Foundation | Spawning, updating and hiding content for each tracked image with `ARTrackedImageManager` |

## What is (and is not) in this repository

These are **selected source files**, not complete engine projects. The original projects are several gigabytes each. Most of that is third-party content from the Unity Asset Store and Fab/Marketplace (environments, characters, animations, skyboxes), which I am not allowed to redistribute. The repository therefore contains:

- **My own scripts and shaders**, with their Unity `.meta` files.
- **`Packages/manifest.json` and `ProjectSettings/ProjectVersion.txt`** for each Unity project, so the package set and editor version are documented.
- **For Unreal:** the C++ module, the `.uproject`, the project config and my own Blueprint assets.

The scenes, models, textures, audio, baked lighting and template content are not included, so the projects will not open as playable games straight from this repository. Each folder's README lists what the code expects.

## Honest notes

- All work here is individual coursework, written while learning the engines; it is not production code. Some small helper scripts follow standard tutorial patterns (for example mouse-look). The same helper appears in more than one project because I reused it.
- `unity-rocket-boost-extended` started from the GameDev.tv "Project Boost" course project. The folder README separates the course base from my additions.
- A group project for an advanced graphics course (an optimisation comparison) is **not** included, because it was team work and its contributors are not listed here.

## Licence

No licence is granted. All rights reserved. You may read the code; please ask before reusing it.
