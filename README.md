# Apocalypse
 
A third-person zombie shooter built in Unity in one weekend (May 24–25, 2025) at the Hack to the Future (H2TF) hackathon in Brambleton, VA, where our three-person team placed 2nd. I wrote the game's code and built it in Unity.
 
This repository is the hackathon build. I substantially improved the game after the hackathon, but the files for that version were lost when the school computer it lived on was wiped.
 
## Gameplay
 
- Zombies spawn every 5 seconds, turn to face the player, and attack when they get close.
- A bullet hit triggers the zombie's death animation, and the zombie is removed after it plays.
- The player runs in four directions with separate run animations for each.
- The gun fires with a muzzle flash and a bullet trail, with a short cooldown between shots.
- The camera follows the mouse. The scroll wheel zooms, and holding right-click aims down sights with a crosshair.
 
## Later version (files lost)
 
After the hackathon, I extended the game beyond this build. That version added:
 
- On-screen resource tracking (HUD)
- A downloaded world landscape in place of this build's basic terrain
- Expanded enemy behavior and game logic
- Fixed any buggy game logic
 
Gameplay footage of the later version is in my portfolio. The code here is only the hackathon build.
 
## Controls
 
| Input | Action |
|---|---|
| W / A / S / D | Run forward / left / back / right |
| Mouse | Turn |
| Left click | Shoot |
| Right click (hold) | Aim |
| Scroll wheel | Zoom camera |
 
## Running it
 
1. Install **Unity 6000.1.3f1** (Unity 6) through Unity Hub. The project uses the Universal Render Pipeline (URP).
2. In Unity Hub, choose **Add project from disk** and select this folder. The first import takes a few minutes.
3. Open `Assets/Scenes/SampleScene.unity` and press **Play**.
 
## Code
 
The game's scripts are in `Assets/`:
 
| Script | What it does |
|---|---|
| `MyCam.cs` | Mouse turning, scroll zoom, and aim-down-sights camera with smoothing and crosshair |
| `Animations.cs` | Drives the player's run animations from WASD input |
| `Gun.cs` | Fires bullets on left click with a cooldown, muzzle flash, and fire animations |
| `Bullet.cs` | Bullet lifetime and destruction on impact |
| `BulletTrail.cs` | Draws a trail behind each bullet with a LineRenderer |
| `Zombie.cs` | Zombie facing, attack, and death on bullet hit |
| `ZombieSpawn.cs` | Spawns a zombie every 5 seconds |
| `BossControl.cs` | Unfinished stub for a boss enemy |
 
## Third-party assets
 
The models, effects, and animations come from free third-party sources. They are not my work and keep their own licenses.
 
- **Particle Pack** by Unity Technologies (`Assets/UnityTechnologies/ParticlePack`): muzzle flash and effects
- **Modern Guns: Handgun** by Nokobot (`Assets/Nokobot`)
- **Bullets Pack** by DuNguyn (`Assets/DuNguyn`)
- **Low Poly Weapons VOL.1** (`Assets/Low Poly Weapons VOL.1`)
- **Mixamo** (Adobe): the Swat player character, the Zombiegirl W Kurniawan zombie, and their animations
- Crosshair image (`circle-outline-xxl.png`)
- Unity's URP project template (`Assets/TutorialInfo`, `Assets/Settings`)
- Later version only: the world landscape, from an online asset library
 
## License
 
The scripts listed under **Code** are released under the MIT License. Third-party assets are covered by their own licenses and are not included in that grant.

This README was created by Claude. I verified its accuracy.
