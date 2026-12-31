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
    <li><a href="#project-breakdown">Project Breakdown</a></li>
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

<div align="center">
  <a href="https://github.com/belarminooO/TrapRun/releases/download/gameplay-demo/TrapRunVideo.mp4"><img src="docs/figures/TrapRun.jpg" alt="TrapRun gameplay" width="800"></a>
  <br>
  <a href="https://github.com/belarminooO/TrapRun/releases/download/gameplay-demo/TrapRunVideo.mp4">Click here to watch/download the video demo »</a>
</div>

This repository contains **TrapRun**, a 3D platform and obstacle game developed with Unity and C#.

The primary goal of this project is to build a complete playable level: the player must reach the end as fast as possible, avoiding falls, cannons and an enemy that patrols the course.

> [!NOTE]
> The messages in the game are in Portuguese. The scripts were revised after the course: checkpoints are never counted twice, the player returns to the right place without the old speed, and the messages show accents correctly.

<p align="right">(<a href="#readme-top">back to top</a>)</p>

---

### Built With

![Unity](https://img.shields.io/badge/Unity-000000?style=for-the-badge&logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)

<p align="right">(<a href="#readme-top">back to top</a>)</p>

---

### Features & Key Highlights

**Checkpoints:** falling for more than half a second, or being hit, sends the player back to the last checkpoint.

**Timer and Progress:** the interface shows the time and the checkpoints already collected.

**Cannons:** shots are synchronised with the animation, with physics, particles and sound.

**Enemy with AI:** the enemy patrols between points and chases the player when it finds a path.

<p align="right">(<a href="#readme-top">back to top</a>)</p>

---

<!-- PROJECT BREAKDOWN -->
## Project Breakdown

```mermaid
stateDiagram-v2
    [*] --> Patrol
    Patrol --> Chase: player is close and the path is valid
    Chase --> Patrol: player escapes
```

| Location | Content |
| --- | --- |
| `Assets/onlyup.unity` | Main scene |
| `Assets/scripts/` | Checkpoints, cannons, enemy and interface |
| `Assets/Prefabs/` | Reusable level objects |
| `Assets/Settings/` | Universal Render Pipeline settings |

<p align="right">(<a href="#readme-top">back to top</a>)</p>

---

<!-- LESSONS LEARNED -->
## Lessons Learned

* **Triggers and physics:** checkpoints and projectiles depend on correct colliders and rigid bodies.
* **Navigation:** `NavMeshAgent` finds the path, while the animator controls the state of the enemy.
* **Large files:** Git LFS keeps models and textures out of the normal Git history.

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

Belarmino Sacate - [LinkedIn Profile](https://www.linkedin.com/in/belarmino-sacate-1b830037b/) - [GitHub Profile](https://github.com/belarminooO)

Project Link: [https://github.com/belarminooO/TrapRun](https://github.com/belarminooO/TrapRun)

<p align="right">(<a href="#readme-top">back to top</a>)</p>

---

<!-- ACKNOWLEDGMENTS -->
## Acknowledgments

* [Unity documentation](https://docs.unity3d.com/)
* The authors of the third-party assets in the `Assets` folder

<p align="right">(<a href="#readme-top">back to top</a>)</p>
