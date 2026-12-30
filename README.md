# Chai Dhaba Rush

A small time-management game made in Unity. Customers sit down at a roadside dhaba, each one asks for an item, and you make it and serve it before their patience runs out. The art is plain shapes for now.

[Watch the recording](Docs/gameplay.mp4) . [One-page design](Docs/DESIGN.md) . [Playtests](Docs/PLAYTESTS.md)

![A round in progress](Docs/screenshot.png)

## How to play

Earn Rs 600 in 90 seconds. If three customers leave annoyed, you lose.

1. See what a customer wants.
2. Tap that station to make it.
3. Tap the station again when it is ready, to put it on your tray. The tray holds two items.
4. Tap the customer to serve.

Serve quickly for a bigger tip. Tap an item on the tray to bin it. In the last 35 seconds the rush starts and customers come faster. Mouse and touch both work.

## How to run it

1. Open the folder in Unity 6000.4.1f1.
2. Open `Assets/Scenes/Dhaba.unity`.
3. Press Play.

## Folders

| Folder | What is in it |
| --- | --- |
| `Assets/Scripts` | The game code |
| `Assets/Data` | Menu items, level numbers and game feel, which can be changed without code. [Full list](Docs/DESIGNER_NUMBERS.md) |
| `Assets/Art` | Placeholder shapes |
| `Assets/Audio` | Placeholder sounds |
| `Assets/Scenes` | The level |
| `Assets/Prefabs` | The customer and the floating text |
| `Assets/Editor` | The auto-player used for testing and recording. It is not part of the game |

## How the code fits together

- `GameManager` runs the level: arrivals, money, timer, win and lose.
- `Customer` walks in, waits with a patience bar, then leaves happy or annoyed. `Seat` is where they sit.
- `CookingStation` makes one item. `Tray` and `TraySlot` hold finished items.
- `TapInput` turns a mouse click or a touch into one `OnTap` call on whatever was tapped.
- `Hud` shows the numbers and the start and result screens.
- `MenuItemData` and `LevelData` hold the balance numbers. `GameFeelData` holds the numbers shared by every level, like walking speed.
- If a data file is missing something the game cannot run without, the game does not start and the Console says what to fill in.

## About the recording

The recording was played by the auto-player through the game's own mouse input. The pale dot is its pointer. It loses one round by being too slow, then presses Play again and wins.
