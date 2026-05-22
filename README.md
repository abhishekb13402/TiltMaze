# 🎮 TiltMaze

> A sensor-driven mobile maze game built with .NET MAUI — tilt your device, guide the ball, conquer the maze.

![Platform](https://img.shields.io/badge/Platform-Android-3DDC84?style=flat-square&logo=android&logoColor=white)
![Framework](https://img.shields.io/badge/.NET%20MAUI-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Language](https://img.shields.io/badge/C%23-239120?style=flat-square&logo=csharp&logoColor=white)

---

## 📖 Overview

**TiltMaze** is an Android platform mobile maze game where players physically tilt their device to roll a ball through dynamically rendered maze levels. Built entirely with **.NET MAUI** and **C#**, the game leverages the device's accelerometer to deliver an immersive, physics-feel gameplay experience — no joystick, no buttons, just motion.

---

## ✨ Features

- **🕹️ Accelerometer-Driven Movement** — Ball movement is controlled entirely by device tilt using MAUI's built-in Accelerometer sensor API
- **🧱 Wall-Sliding Physics** — Smooth collision response with wall-sliding so the ball glides along edges naturally instead of getting stuck
- **🔲 Coordinate-Based Rendering** — All maze walls and the ball are drawn on a canvas using a coordinate-based architecture for precise, resolution-independent layout
- **🧠 Game Engine Service** — A dedicated service manages all core game logic: level state, physics tick, pause/resume, and win detection
- **⏱️ Timer System** — Per-level countdown/stopwatch to track completion time
- **⏸️ Pause & Resume** — Full pause support that suspends the accelerometer and freezes game state
- **🏁 Level Completion Flow** — Detects when the ball reaches the goal and transitions to the next level with a completion screen

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| Framework | .NET MAUI |
| Language | C# |
| Sensor API | `Microsoft.Maui.Devices.Sensors.Accelerometer` |
| Rendering | MAUI Graphics / Canvas API |
| Architecture | Service-based Game Engine |
| Target Platform | Android |

---

## 🏗️ Architecture

```
TiltMaze/
├── Services/
│   └── GameEngineService.cs      # Core game loop, physics, state management
├── Models/
│   ├── Goal.cs                   # Goal 
│   ├── MazeWall.cs               # Wall segment definition (x1,y1 → x2,y2)
│   └── Player.cs                 # Player 
├── Views/
│   ├── GamePage.xaml             # Main game canvas & UI
│   └── GamePage.xaml.cs         # Accelerometer wiring & render loop
└── MauiProgram.cs
```

### Game Loop Flow

```
Accelerometer Reading
        │
        ▼
  GameEngineService
  ┌─────────────────────────────┐
  │  Apply tilt → velocity      │
  │  Move the ball by velocity  │
  │  Check wall collisions      │  ──→  Wall-slide response
  │  Check goal collision       │  ──→  Level complete
  │  Clamp to bounds            │
  └─────────────────────────────┘
        │
        ▼
   Redraw Canvas
```

---

## 👨‍💻 Author

**Abhishek Bhatt**
.NET Developer | Mobile & API Specialist

[![LinkedIn](https://img.shields.io/badge/LinkedIn-abhishek--bhatt-0A66C2?style=flat-square&logo=linkedin)](https://www.linkedin.com/in/abhishek-bhatt-1170971a8/)
[![Portfolio](https://img.shields.io/badge/Portfolio-abhishek--bhatt.netlify.app-FF6B6B?style=flat-square&logo=netlify)](https://abhishek-bhatt.netlify.app/)

---

<p align="center">Built with ❤️ and .NET MAUI</p>
