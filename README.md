# The Silent Heist

An accessibility-first 3D stealth game built in Unity, designed to be played **without looking at the screen**. Sneak into a heavily guarded building, steal a valuable object, and escape using only your ears. Guards are tracked by their footsteps, security cameras by their mechanical hum, hiding spots by a soft chime, and a thrown object can lure guards away. Everything the game tells you, it tells you with sound.

## The Game at a Glance

Three large rooms:

1. **Room 1: The Guard Hall.** Guards patrol here. Find hiding spots (they chime when you reach them) and slip through the door to the vault.
2. **Room 2: The Vault.** The object is here, watched by sweeping security cameras. Time your moves by their hum and servo sounds.
3. **Room 3: The Escape.** Reach the exit carrying the object without being caught.

| You hear... | It means... |
|---|---|
| Heavy boot steps, getting louder | A guard is getting closer |
| A tone rising in pitch | A guard is starting to notice you |
| A steady hum and a whirr that fades at the ends of a sweep | A security camera, and where it is in its sweep |
| Fast beeping, rising in pitch | A camera is locking onto you |
| A soft chime | You have reached a hiding spot |
| A ping from one direction (press N) | Where your next goal is |

### Controls

| Key | Action |
|---|---|
| W / S or Up / Down | Move forward / back |
| A / D | Strafe |
| Q / E or Left / Right arrows | Turn |
| Left Ctrl or C | Crouch (slow and quiet) |
| Left Shift | Sprint (fast and loud) |
| Space | Throw an object to distract guards |
| F | Hide / leave a hiding spot |
| E | Pick up the object |
| N | Audio ping toward the current goal |
| R | Restart after win or loss |

Headphones are required: stereo sound is how you tell left from right.

## Tech Stack

* Engine: Unity 6 LTS, Universal Render Pipeline (URP). Use the exact version listed in `ProjectSettings/ProjectVersion.txt`
* Language: C#
* AI: Unity NavMesh (AI Navigation package)
* Audio: Unity 3D spatial audio, with Steam Audio as a Week 3 upgrade
* Art and audio tools: Blender, Mixamo, ProBuilder, Audacity, freesound.org
* Version control: Git and GitHub Desktop, with Git LFS for large files
* Or any other tool you are comfortable with for art and audio

## 4-Week Roadmap (Learn + Build)

* **Week 1: Foundations and First Sounds.** Set up Unity and git, block out the three rooms, get player movement working with footsteps and wall bumps, make a guard patrol with 3D footsteps, and do a first lighting and mood pass.
* **Week 2: Stealth Core (MVP).** Build hiding spots, guard hearing, sight and chase, and throwing objects to distract guards. All of it runs on a shared noise system, so every sound has a radius that guards can hear.
* **Week 3: Cameras, Objective and Polish.** Add sweeping security cameras with audio cues, the object pickup and the exit, voice narration and room announcements, and the audio ping. Upgrade to a spatial audio plugin and polish visuals.
* **Week 4: Testing, Stretch and Demo.** Playtest with at least 3 people, including blind or low-vision players if possible and "eyes closed" testers otherwise. Tune difficulty, fix edge cases, build the game, and record a 2-minute demo video. (Optional stretch: a high-contrast visual mode for low-vision players, difficulty settings, or an extra room.)

## Contributor Tracks

Pick the track you want to own. You can mix tracks if you want, but tell us in your initial plan.

* **Gameplay and AI (C#):** guard behaviour, hiding, throwing, cameras, win and lose flow.
* **Audio Design:** footsteps, hums, chimes, tones, voice lines, and mixing so every cue is clear and distinct.
* **Level and Visual Design:** room layouts, lighting, materials, models and animation (Blender, Mixamo, URP).
* **Accessibility and Testing:** playtest sessions, feedback notes, difficulty tuning, menus that work by audio alone.

A starter codebase (noise system, player controller, guard AI, security camera, hiding spot and more) is already in `main`. Read it first, understand it, then extend it.

## How to Get Started and Contribute

1. **Fork** this repository to your own GitHub account.
2. Open an initial **Pull Request (PR)** against `main` containing just a `README.md` with your brief plan: which track you want, what you will build, and how. It does not need to be final yet.
3. Once your initial PR is submitted, a separate branch named after your GitHub username will be created in this repository, and your PR will be redirected to that branch.
4. For all subsequent work, submit PRs targeting **your own branch** (not `main`) with small, clear commits.

### Working with Unity and Git

* Install the Unity version from `ProjectSettings/ProjectVersion.txt`, GitHub Desktop and Git LFS before you start.
* Save in Unity (Ctrl+S) before every commit.
* Never delete `.meta` files, and move or rename assets only inside the Unity editor.
* Do not commit `Library/`, `Temp/` or `Logs/`. The `.gitignore` handles this, so if thousands of files show up in your changes, stop and ask.
* Scenes are hard to merge. Build your work as **prefabs** or in your **own test scene** under `Assets/_Project/Scenes/<your-username>/`, and do not edit the main level scenes unless you have agreed it first.
* Keep audio as compressed `.ogg` where possible. Add the source and license of every free asset to `CREDITS.md`.
* Keep PRs small: one feature or fix per PR, with a short description of what changed and how to test it.

## Deliverables

* A playable Windows build of The Silent Heist with three rooms, patrolling guards, hiding spots, security cameras, object retrieval and an exit
* A game that can be completed using audio alone
* A clean GitHub repository with this `README.md`, short project notes (tools used, what broke, what you learned), and playtest notes from at least 3 testers
* A 2-minute demo video


## My plan

### Track:
Level and visual design

### What I plan to build:
I would like to contribute to the 3D environment and level design of The Silent Heist.I aim to work on a small environment section such as walls, doors, corridors and hiding-place structure etc. 

### how I plan to build it?

I have experience with cad software and architectural spatial planning so I would like to further extend this 2-D knowledge to build something in 3-D for the very first time. 

My main focus will be on:
* Architectural space planning.
* 3-D environment modelling.
* Modular assets.
* Materials and lighting.


I plan to explore unity's probuilder for basic environment construction and blender for 3-D modelling.

## My learning goals

I would like to get experience of 3d modeling and working in blender through this project.

since this is my first experience with 3D game environment creation, I am open to learning from the maintainers

that's all thankyou!! 😀
