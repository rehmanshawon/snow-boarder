# Snow Boarder

> **2D Physics Downhill Stunt & Speed Challenge**

A 3-stage 2D physics snowboarding game built with **Unity 6** (`SpriteShapeController` + `SurfaceEffector2D`) and **WebGL**, featured in the **Industrial Logic Magic** browser arcade.

---

## Play Live

- **Play Snow Boarder:** [https://games.industriallogicmagic.com/snow-boarder/](https://games.industriallogicmagic.com/snow-boarder/)
- **Industrial Logic Magic Games Portal:** [https://games.industriallogicmagic.com/](https://games.industriallogicmagic.com/)

---

## Features & Controls

- **3 Progressive Alpine Stages:** `Stage 1/3: Alpine Warmup`, `Stage 2/3: Glacier Ridge`, and `Stage 3/3: Avalanche Summit` generated via `SnowBoarderLevelBuilder`.
- **Mid-Air Flip & Trick System (`TrickTracker.cs`):** Tracks airborne rotation and awards **`+250 pts`** per full `360°` Backflip or Frontflip with floating world-space TextMeshPro popups.
- **Collectibles & Turbo Boost Gates:** Gold Coins (`+100 pts`) along jump arcs and Turbo Boost Gates (`+150 pts` + `+35%` `SurfaceEffector2D` speed boost for `2.0s`).
- **Competitive HUD & 3-Star Rating:** Live Timer vs. Par Time, Score, Flips counter, `R` quick-restart, and a 3-Star Stage Complete modal.

### Controls
| Action | Input |
| --- | --- |
| Spin / Air Control | `A / D` or `Left / Right Arrows` |
| Speed Boost | `W`, `Up Arrow`, or `Space` |
| Quick Restart | `R` |

---

## Tech Stack & Project Structure

- **Engine:** Unity `6000.5.1f1` (2D SpriteShape, `SurfaceEffector2D`, Cinemachine `2.10.7`, TextMeshPro)
- **Core Scripts:**
  - `Assets/Scripts/PlayerControlller.cs` — Torque rotation, boost input, and timed turbo multiplier
  - `Assets/Scripts/TrickTracker.cs` — Airborne `360°` flip detection and floating score popups
  - `Assets/Scripts/CollectibleItem.cs` — Gold coin pickups along jump trajectories
  - `Assets/Scripts/SpeedGate.cs` — Turbo boost gates with temporary speed multiplier
  - `Assets/Scripts/CompetitiveGameManager.cs` — `1920×1080` HUD, Par Time tracking, `R` restart, and 3-Star Stage Complete modal
  - `Assets/Scripts/CrashDetector.cs` & `Assets/Scripts/FinishLine.cs` — Crash reload and stage finish triggers
  - `Assets/Editor/SnowBoarderLevelBuilder.cs` — Programmatic 3-level spline, item, and build-settings generator
