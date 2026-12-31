<a id="readme-top"></a>

<!-- PROJECT HEADER -->
<div align="center">
  <h3 align="center">TrapRun</h3>

  <p align="center">
    A 3D platform game full of traps, cannons and falls, made with Unity
    <br />
    <a href="#about-the-project"><strong>Explore the Documentation »</strong></a>
    <br />
    <br />
    <a href="https://github.com/belarminooO/TrapRun/issues">Report Bug</a>
    ·
    <a href="https://github.com/belarminooO/TrapRun/issues">Request Feature</a>
  </p>
</div>

<!-- TABLE OF CONTENTS -->
<details>
  <summary>Table of Contents</summary>
  <ol>
    <li>
      <a href="#about-the-project">About The Project</a>
      <ul>
        <li><a href="#built-with">Built With</a></li>
        <li><a href="#features--key-highlights">Features & Key Highlights</a></li>
      </ul>
    </li>
    <li><a href="#project-structure">Project Structure</a></li>
    <li>
      <a href="#how-it-works">How It Works</a>
      <ul>
        <li><a href="#how-the-parts-work-together">How the Parts Work Together</a></li>
        <li><a href="#enemy-behaviour">Enemy Behaviour</a></li>
      </ul>
    </li>
    <li><a href="#lessons-learned">Lessons Learned</a></li>
    <li>
      <a href="#getting-started">Getting Started</a>
      <ul>
        <li><a href="#prerequisites">Prerequisites</a></li>
        <li><a href="#installation--running-locally">Installation & Running Locally</a></li>
      </ul>
    </li>
    <li><a href="#usage">Usage</a></li>
    <li><a href="#contact">Contact</a></li>
    <li><a href="#acknowledgments">Acknowledgments</a></li>
  </ol>
</details>

---

<!-- ABOUT THE PROJECT -->
## About The Project

**TrapRun** is a 3D platform game about speed and precision. The player jumps from platform to platform, avoids cannons and escapes from an enemy that patrols the course, always against the clock.

It is a complete playable level developed with **Unity** and **C#**, from the first checkpoint to the finish. Each fall or hit sends the player back to the last checkpoint, but the timer never stops, so every mistake has a price.

The project covers the main parts of a small 3D game: physics and collisions, animation, particles and sound, an interface that follows the state of the game, and an enemy with a simple artificial intelligence that finds its own path.

<div align="center">
  <a href="https://github.com/belarminooO/TrapRun/releases/download/gameplay-demo/TrapRunVideo.mp4"><img src="docs/figures/TrapRun.jpg" alt="TrapRun gameplay" width="800"></a>
  <br>
  <a href="https://github.com/belarminooO/TrapRun/releases/download/gameplay-demo/TrapRunVideo.mp4">Click here to watch/download the video demo »</a>
</div>

### Built With

* ![Unity](https://img.shields.io/badge/Unity-000000?style=for-the-badge&logo=unity&logoColor=white)
* ![C#](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)

<p align="right">(<a href="#readme-top">back to top</a>)</p>

---

### Features & Key Highlights

**Checkpoints:** falling for more than half a second, or being hit, sends the player back to the last checkpoint.

**Timer and Progress:** the interface shows the time and the checkpoints already collected.

**Cannons:** shots are synchronised with the animation, with physics, particles and sound.

**Enemy with AI:** the enemy patrols between points and chases the player when it finds a path.

**Moving Obstacles:** oscillating objects change the course and force the player to wait for the right moment.

<p align="right">(<a href="#readme-top">back to top</a>)</p>

---

<!-- PROJECT STRUCTURE -->
## Project Structure

| Location | Content |
| --- | --- |
| `Assets/onlyup.unity` | Main scene |
| `Assets/scripts/` | Checkpoints, cannons, enemy and interface |
| `Assets/Prefabs/` | Reusable level objects |
| `Assets/Settings/` | Universal Render Pipeline settings |

<p align="right">(<a href="#readme-top">back to top</a>)</p>

---

<!-- HOW IT WORKS -->
## How It Works

### How the Parts Work Together

```mermaid
flowchart LR
    P[Player] -- enters --> C[CheckPoint]
    K[Cannon] -- projectile hits --> P
    E[Enemy: patrol and chase] -- catches --> P
    P -- falls or is hit --> R[Return to the last checkpoint]
    C --> R
    C --> I[Canvas: timer and progress]
```

### Enemy Behaviour

```mermaid
stateDiagram-v2
    [*] --> Patrol
    Patrol --> Chase: player is close and the path is valid
    Chase --> Patrol: player escapes
```

<p align="right">(<a href="#readme-top">back to top</a>)</p>

---

<!-- LESSONS LEARNED -->
## Lessons Learned

* **Triggers and physics:** checkpoints and projectiles depend on correct colliders and rigid bodies.
* **Navigation:** `NavMeshAgent` finds the path, while the animator controls the state of the enemy.
* **Large files:** Git LFS keeps models and textures out of the normal Git history.
* **Reset everything:** after a fall, the position is not enough. The old speed must also be removed, or the player falls again.

<p align="right">(<a href="#readme-top">back to top</a>)</p>

---

<!-- GETTING STARTED -->
## Getting Started

### Prerequisites

* Unity 6 (6000.0.39f1)
* [Git LFS](https://git-lfs.com/)

### Installation & Running Locally

1. Clone the repository
   ```bash
   git clone https://github.com/belarminooO/TrapRun.git
   cd TrapRun
   ```
2. Download the large files
   ```bash
   git lfs install
   git lfs pull
   ```
3. Add the folder to Unity Hub and open it with Unity 6000.0.39f1.

<p align="right">(<a href="#readme-top">back to top</a>)</p>

---

<!-- USAGE -->
## Usage

Open `Assets/onlyup.unity` and press **Play**. Collect the first checkpoint to start the timer, then follow the course to the last one.

<p align="right">(<a href="#readme-top">back to top</a>)</p>

---

<!-- CONTACT -->
## Contact

Belarmino Sacate

<img src="https://skillicons.dev/icons?i=linkedin" width="20" alt="LinkedIn"/> [LinkedIn Profile](https://www.linkedin.com/in/belarmino-sacate-1b830037b/)

<img src="https://skillicons.dev/icons?i=gmail" width="20" alt="Email"/> [belarmino.s.bs@gmail.com](mailto:belarmino.s.bs@gmail.com)

Project Link: [https://github.com/belarminooO/TrapRun](https://github.com/belarminooO/TrapRun)

<p align="right">(<a href="#readme-top">back to top</a>)</p>

---

<!-- ACKNOWLEDGMENTS -->
## Acknowledgments

* [Unity documentation](https://docs.unity3d.com/)
* The authors of the third-party assets in the `Assets` folder

<p align="right">(<a href="#readme-top">back to top</a>)</p>
