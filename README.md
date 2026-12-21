# Self-Consistent-Time-Travel-Game
It's the Time Turner from Harry Potter, turned into a game.

Heavily inspired by [Chronoportals](https://chronoportals.com/). Super cool game, go check it out! (It was made with Claude though, for those that care)

Made for Terra week #9!

Made with Godot C#

![preview](devlog_pics/2026-12-20_2.png)
[*!LATEST RELEASE!*](https://github.com/Alex-SJuice/Self-Consistent-Time-Travel-Game/releases/tag/v0.0.1) 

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

### For Ship #1
 - functional prototype of player movement recording
 - player position desync detection
 	- the game records both the player's position and inputs
 	- when replayed, the inputs are used on a simulated player, and if the recorded position and simulated position mismatch, a desync is detected and the level resets

Not a game yet, but it's a proof of concept for the main mechanic. Now that I can record the player's movement, the next steps will be to add objects and interactibles and track those to.

Then I can actually build a game around the core system!

## How to Use
### Controls
 - Aim camera with mouse
 - WASD to move player
 - Space to jump
 - ESC to pause and release mouse
 - J and L to cycle through recordings (You can have multiple recordings and replay several at the same time!)
 - I to start recording
 - K to stop recording
 - O to replay currently selected recording 

***Warning: If a desync occurs, the level will reset!***

### Windows
- Download the zip for your architecture of choice, unzip it, and then run the console.exe
- There will be a console as well which tells you what's happening
- It takes a few seconds to load btw

### Linux
- Download the zip, unzip it, and run it
- Not sure if this one comes with a console, so uh, sorry.
- I mean you run it in a console, so it should be fine

### Mac
- No Mac support yet :(
- I'll figure out the gatekeeper stuff at some point
