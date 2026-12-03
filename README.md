# VR Lever & Door Puzzle

IN309 Virtual Reality, Week 11 project.
Kyaw Zin Khant (張守忠), s1133584, Yuan Ze University

Pull the lever down and the door opens. Pull it again and the door closes.

## How to open
1. Create a new Unity 3D project with **XR Interaction Toolkit 2.5.4** and OpenXR installed.
2. **Assets → Import Package → Custom Package** → `1133584_fixed.unitypackage`.
3. Open `Assets/Scenes/puzzle.unity` and press Play.
4. XR Device Simulator: press Tab to switch to a hand, hold **G** and drag the mouse down to pull the lever.

## Contents
- `Assets/Scenes/puzzle.unity`: the puzzle room
- `Assets/LeverDoorTrigger.cs`: opens and closes the door when the lever is pulled
- `Assets/Sounds/`: lever and door sounds
