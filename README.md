# Chrono-Log
It's the Time Turner from Harry Potter, turned into a game.

Heavily inspired by [Chronoportals](https://chronoportals.com/). Super cool game, go check it out! (It was made with Claude though, for those that care)

Made for Terra week #9 & #10!

Made with Godot C#

![preview](devlog_pics/2026-12-27_2.png)
![preview2](devlog_pics/2026-12-27.png)
[*!LATEST RELEASE!*](https://github.com/Alex-SJuice/Self-Consistent-Time-Travel-Game/releases/tag/v0.0.2) 

## Brief(ish) Explanation of the core game mechanic
This game is a 3D, first person, puzzle platformer where you need to make the past come true in the present

Said differently, your goal is to beat a puzzle and then satisfy the [Novikov self-consistency principle](https://en.wikipedia.org/wiki/Novikov_self-consistency_principle) for said puzzle

What?

Self consistent time travel is a version of time travel where anything that happens because of a future actor in the past, must have happened in the time-traveller's past. For example, if you travel back into the past and move the books on your shelf, you would have seen the books in the new position before you traveled back. Inversely, if someone throws a rock and breaks a vase next to you, there's a chance that it was you from the future who threw that rock, and you will later throw that rock at the vase in your future.

So the game loop consists of
1. Enter a puzzle chamber and complete whatever puzzle is in there
2. Enter the same chamber a few seconds before your past self entered it
3. move objects, hit buttons, generally set the level to how you found it when you first entered
	- Beware! you may have to set things up and move objects while your past self is actively solving the puzzle!
	- You also need to make sure that your past self sees everything exactly how you saw it; Even if the chamber is solvable, if the key is to the right instead of the left, you changed the past!
4. Repeat

## Features

### Ship #1
 - functional prototype of player movement recording
 - player position desync detection
 	- the game records both the player's position and inputs
 	- when replayed, the inputs are used on a simulated player, and if the recorded position and simulated position mismatch, a desync is detected and the level resets

Not a game yet, but it's a proof of concept for the main mechanic. Now that I can record the player's movement, the next steps will be to add objects and interactibles and track those to.

Then I can actually build a game around the core system!

### Ship #2
- Title screen
- an actual level (only a demo)
- functioning time travel

A functioning demo for the game! Like most demos however, the code is really bad, so everything is getting rewritten for the actual game.
The first (and only) level is just a hallway with a door. You need to go through the door to reach the time portal, then travel back to open the door for you past self to beat the level. Very simple, but it introduces the main mechanic well enough.

## How to Use
### Controls
 - Aim camera with mouse
 - WASD to move player
 - Space to jump
 - ESC to pause and release mouse
 - Click to interact with objects like switches

### Windows
- Download the zip for your architecture of choice, unzip it, and then run the executable
- It takes a few seconds to load btw

### Linux
- Download the zip, unzip it, and run it

### Mac
- No Mac support yet :(
- I'll figure out the gatekeeper stuff at some point
