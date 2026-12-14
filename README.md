# 10 Numbers Game

![Gameplay](10numbers_gameplay.gif)

A 2D puzzle game made in Unity. Find pairs of numbers that add up to 10 before time runs out.

## Requirements

- Unity 6.3 LTS (6000.3.x). Check the exact version in `ProjectSettings/ProjectVersion.txt`.
- Universal Render Pipeline (URP) with 2D lighting.

## How to open

1. Clone this repository.
2. Open Unity Hub, click **Add**, and select the project folder.
3. Open `Assets/Scenes/GameScene.unity` and press Play.

## How to play

- You have **60 seconds** to clear as many pairs as you can.
- The board shows numbers from **1 to 9**.
- Select two numbers that add up to **10**.
- A correct pair disappears, and a new number appears in its place.
- A wrong selection costs you **1 life**. You start with **3 lives**.
- The game ends when the timer runs out or you lose all 3 lives.

## Game over

The game over screen shows your final score. Click **Play Again** to reset the game and start a new round.
