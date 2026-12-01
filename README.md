<div align="center">

# The Origami Game

**Escape the room. The only way out is paper.**

![Unity](https://img.shields.io/badge/Unity-gray?style=for-the-badge&logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-purple?style=for-the-badge&logo=csharp&logoColor=white)
[![GarbageJam](https://img.shields.io/badge/GarbageJam_%238-orange?style=for-the-badge)](https://itch.io/jam/garbage-jam-8)

<br>

[How to play](#how-to-play) · [Controls](#controls) · [Quick Start](#quick-start) · [Project structure](#project-structure)

</div>

## About

The Origami Game was made for **GarbageJam #8**. Theme: *"Paper & Pencil"*.

You're locked in a room, and the only way out is paper.

It's a Portal-style puzzle game where you escape by collecting scattered sheets of paper and folding them into useful objects. There are 3 objects to fold and 3 types of paper, told apart by color. Each paper behaves differently, so experiment to find out what each one can do. Choosing the right paper for the right job is the puzzle.

All levels are possible to complete. Even though tried to remove as much, however soft-lock is possible!

## How to play

1. Look at a sheet of paper or a folded object and press `E` to pick it up.
2. Open the folding menu with `C` and choose a paper color before crafting.
3. Scroll to select a folded object, then place it on the placement box with `C`.
4. Use your folded objects to get through each room.

### Tips

- Not every paper survives every situation.
- After an object is destroyed, its paper is returned to the storage.
- In case of a soft lock, there is a restart button in the pause menu.

## Features

- Portal-style puzzle gameplay
- Fold paper into 3 different objects
- 3 paper types with different properties
- 3 levels

## Quick Start

**Requirements:** Unity (version used for the project, e.g. `6000.6.01f`)

```bash
git clone https://github.com/Issiins/GameJam2.git
```

1. Open **Unity Hub** → **Add** → **Add project from disk**
2. Select the cloned project folder
3. Open it with the required Unity version
4. Open the scene `Assets/Scenes/MainMenu` and press **Play**

## Controls

| Action                     | Key                    |
|----------------------------|------------------------|
| Move                       | `W` `A` `S` `D`        |
| Jump                       | `Space`                |
| Fold / Craft               | `C`                    |
| Interact / Pick up / Place | `E`                    |
| Scroll inventory           | `Mouse Wheel Up/Down`  |
| Pause                      | `P`                    |

## Project Structure

```
Assets/
├── Animation/              # animation clips and controllers
│   └── Door/
├── Art/                    # masks and textures
├── Material/               # materials for buttons, walls, table, placing box
├── Meshes/
├── Prefabs/
│   └── UI/
├── Resources/
│   ├── Origami/            # foldable object data
│   └── Paper/              # paper type data
├── Scenes/
│   ├── Level1/
│   ├── Level2/
│   └── Level3/
├── Scripts/
│   ├── Enviroment/         # environment scripts
│   ├── GameManagement/     # game flow and management
│   ├── Interactable/
│   │   ├── Crafting/       # folding and crafting logic
│   │   ├── Paper/          # paper behavior
│   │   └── States/         # state scripts
│   ├── Math/               # math helpers
│   └── Player/             # player controls
├── Sounds/
└── _ThirdParty/
    ├── Fonts/
    └── SFX/
```

## Credits

### Third-party assets

| Asset | Used for | Link |
|-------|----------|------|
| Colorfiction Sketch Font | Font | [itch.io](https://colorfiction.itch.io/handdrawnfonts) |
| Button Press SFX | Button sound | [Pixabay](https://pixabay.com/sound-effects/film-special-effects-button-press-3-386171/) |
| Folding Paper Rustle SFX | Folding sound | [Pixabay](https://pixabay.com/sound-effects/film-special-effects-paper-rustle-81855/) |
| "Heavy Sliding Door" | Door sound | [Mixkit](https://mixkit.co/free-sound-effects/doors/) |
| "Paper Slide" | Paper pick up sound | [Mixkit](https://mixkit.co/free-sound-effects/slide/) |
| "Quick Paper Movement" | Paper pick up sound | [Mixkit](https://mixkit.co/free-sound-effects/paper/) |

## Developer notes

This was a rushed jam project, and I'm not fully happy with how it turned out. It feels unpolished in places, but I hope you still find something fun in it.

Feedback is very welcome.
