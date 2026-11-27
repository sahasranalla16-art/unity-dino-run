# 2D Chrome Dino Run Clone (Unity)

A 2D endless runner inspired by Chrome's Dino Run, built from scratch in **Unity 6** with C# and custom pixel art sprites.

## Gameplay Preview

https://github.com/sahasranalla16-art/unity-dino-run/raw/main/gameplay.mp4

## Features & Mechanics
* **Animated Character Controller:** Two-frame running leg sprite animation with grounded jump physics and collider alignment.
* **Procedural Obstacle Spawner:** Randomized multi-variant cactus spawning with progressive speed scaling and a maximum speed cap.
* **Seamless Parallax Environment:** Continuous scrolling ground loop paired with drifting sky elements (clouds, moon, and stars).
* **Dynamic Day/Night Cycle & Audio:** Automatic background color toggling and `.wav` milestone sound effects triggered every 200 points via TextMeshPro (`TMPro`) score tracking.

## Controls
* **Spacebar / Up Arrow:** Jump

## Tech Stack
* **Engine:** Unity 6 (2D Core)
* **Language:** C# & TextMeshPro

## How to Run Locally
1. Clone the repository:
   ```bash
   git clone [https://github.com/sahasranalla16-art/unity-dino-run.git](https://github.com/sahasranalla16-art/unity-dino-run.git)
   ```
2. Open **Unity Hub**, click **Add > Add project from disk**, and select the cloned folder.
3. Open the main scene inside `Assets/Scenes/` and press **Play**.
