# Unity: Rocket Boost, extended

This started from the **GameDev.tv "Project Boost"** course project, a physics rocket you fly through obstacle levels. The course base is basic thrust, rotation and collision handling. I extended it with:

| File | My additions |
|---|---|
| `Assets/Scripts/Movement.cs` | A fuel system: consumption while thrusting, refuelling, and `UnityEvent`s for fuel changed, empty and refilled |
| `Assets/Scripts/FuelUI.cs` | A fuel slider and text that subscribe to the rocket's fuel events |
| `Assets/Scripts/CollisionHandler.cs` | Fuel pickups and out-of-fuel handling added to the crash, success and next-level sequences |
| `Assets/Scripts/ScoreManager.cs` | A persistent singleton (`DontDestroyOnLoad`, re-binds on `sceneLoaded`). The score has a completion bonus, a time bonus and a bonus for remaining fuel. The best score is saved with `PlayerPrefs` |
| `Assets/Scripts/Moving.cs` | Moving and rotating obstacle platforms |

The course assets, space skyboxes, asteroid and planet packs are not included (third-party; several files exceed 100 MB).
