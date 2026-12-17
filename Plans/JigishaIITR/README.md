# My Plan for The Silent Heist

**Name:** Jigisha Poonia
**GitHub:** JigishaIITR
**Year:** 1st year (Mechanical)

## Tracks I'm choosing

1. **Audio Design**
2. **Gameplay & AI**

I picked these two together because in this game the sound is the gameplay. Every system I build (footsteps, guards, throwing, cameras) both makes sound and reacts to it, so I want to design the sounds and write the code that drives them. I also found them to be the most interesting among the 4 tracks.

## What I will build

### Gameplay & AI
- **Player controller** using the README controls: move (WASD), turn (Q/E), crouch (slow and quiet), sprint (fast and loud)
- **Shared noise system:** every sound has a position and a radius, and anything inside the radius can hear it. Crouching shrinks the radius, sprinting grows it.
- **Guards:** patrol a route with NavMesh, hear noises and walk over to check, see the player within a view cone, chase, and return to patrol if they lose the player
- **Hiding spots:** press F to hide or leave; guards can't see a hidden player
- **Throwing:** press Space to throw an object; it makes a noise where it lands and pulls nearby guards away
- **Security cameras:** sweep back and forth and lock on if the player stays in view
- **Win and lose flow:** caught by a guard or camera means lose, reaching the exit with the object means win, R restarts

### Audio Design
- Player footsteps (different for walking, crouching and sprinting) and wall bumps
- Guard boot steps in 3D, so you can hear where a guard is and how close
- Rising tone as a guard starts to notice you
- Camera hum and servo whirr that fades at the ends of a sweep, plus fast rising beeps when it locks on
- Hiding-spot chime and the impact sound of thrown objects
- **N key audio ping** toward the current goal
- **Voice lines:** room announcements ("Entering the Vault") and win/lose messages
- **Mixing** so every cue is clear and easy to tell apart, then upgrading to **Steam Audio** so sounds in front and behind are distinct

## How I will build it

- **Engine:** Unity 6000.5.1f1 (URP), scripts in C#
- **Guards:** NavMesh (AI Navigation package) for walking, plus a state machine (Patrol → Investigate → Chase → Return)
- **Sight:** distance + view-angle check, then a raycast to make sure no wall is in the way
- **Sound:** Unity 3D spatial audio (Spatial Blend 3D, tuned distance rolloff), Steam Audio in Week 4
- **Audio files:** free sounds from freesound.org (CC0 where possible), edited in Audacity, saved as `.ogg`, all credited in `CREDITS.md`
- **Workflow:** my own test scene in `Assets/_Project/Scenes/JigishaIITR/`, features built as prefabs, one feature per PR, small commits with clear messages as mentioned by mentor.

## Timeline

| Week | Plan |
|---|---|
| 1 | Learn 3D spatial audio; player movement with crouch and sprint; footsteps and wall bumps; collect and edit first sounds |
| 2 | Noise system; guard patrol and hearing; hiding spots with chime; simple win/lose flow |
| 3 | Throwing; guard sight and chase; security cameras with their sounds; N ping; voice lines |
| 4 | Steam Audio and final mixing; "eyes closed" playtests with 3+ people; bug fixes; Windows build; demo video |

## Testing

Even though testing is not my track, I will run "eyes closed" playtests with at least 3 people in Week 4 and write short notes on what confused them, because the game has to be finishable by sound alone.

## Where I'm starting from

I know C++ and I'm new to Unity and C#. So far, I have set up Unity, GitHub Desktop and Visual Studio, learned the editor, and written my first scripts (timers, movement with `Time.deltaTime`, Inspector variables).
