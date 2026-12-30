# Chai Dhaba Rush

A small time-management game made in Unity. Customers sit down at a roadside dhaba, each one asks for an item, and you make it and serve it before their patience runs out. The art is plain shapes for now.

[Watch the recording](Docs/gameplay.mp4) . [One-page design](Docs/DESIGN.md) . [Playtests](Docs/PLAYTESTS.md) . [Designer numbers](Docs/DESIGNER_NUMBERS.md)

![A round in progress](Docs/screenshot.png)

## How to play

Earn Rs 600 in 90 seconds. If three customers leave annoyed, you lose.

1. See what a customer wants.
2. Tap that station to make it.
3. Tap the station again when it is ready, to put it on your tray. The tray holds two items.
4. Tap the customer to serve.

| Customer | What is different |
| --- | --- |
| Regular | Orders one item and waits a normal time |
| Office worker | Orders one item, is impatient, and tips up to three times as much |
| Truck driver | Orders two items, waits longer, and pays when both are served |

Serve quickly for a bigger tip. Tap an item on the tray to bin it. In the last 35 seconds the rush starts and customers come faster. Mouse and touch both work.

## How to run it

1. Open the folder in Unity 6000.4.1f1.
2. Open `Assets/Scenes/Dhaba.unity`.
3. Press Play.

## Change the game without code

The numbers that decide how the game plays are in data files (ScriptableObjects) in `Assets/Data`. Click one in Unity, change it in the Inspector and press Play.

| Data file | What you can change |
| --- | --- |
| `Chai`, `Samosa`, `Paratha` | Name, picture, colour, cook time and price |
| `Customers/Regular`, `OfficeWorker`, `TruckDriver` | Patience, order size, tip, eating time and shirt colour |
| `Level1` | Length, money target, menu, which customers come and how often, customer patience, time between customers, the rush, the biggest tip, and how many annoyed customers lose the level |
| `GameFeel` | Things shared by the whole game, such as walking speed, how long customers react, and how long messages stay |

[Every number and its current value](Docs/DESIGNER_NUMBERS.md)

The scripts hold no stand-in values for these. If a number the game cannot run without is empty, the level does not start, and the Console names the file and the number, for example `Level1: Money Target must be above 0.`

## Folders

| Folder | What is in it |
| --- | --- |
| `Assets/Scripts` | The game code |
| `Assets/Data` | Menu items, level numbers and game feel, which can be changed without code. |
| `Assets/Art` | Placeholder shapes |
| `Assets/Audio` | Placeholder sounds |
| `Assets/Scenes` | The level |
| `Assets/Prefabs` | The customer and the floating text |
| `Assets/Editor` | The auto-player used for testing and recording. It is not part of the game |

## How the code fits together

- `GameManager` runs the level: arrivals, money, timer, win and lose.
- `CustomerStateMachine` decides what a customer is doing: arriving, waiting, eating, leaving happy or leaving angry. `ChangeTo` is the only place where the state changes, and it refuses a change that makes no sense, like arriving straight to eating.
- `Customer` shows that state: walking, the order bubble, the patience bar and the face. `Seat` is where they sit.
- `CookingStation` makes one item. `Tray` and `TraySlot` hold finished items.
- `TapInput` turns a mouse click or a touch into one `OnTap` call on whatever was tapped.
- `Hud` shows the numbers and the start and result screens. It draws one annoyed face for each annoyed customer the level allows.
- `Scoring` works out the tip and what a customer pays.
- `MenuItemData`, `CustomerTypeData` and `LevelData` hold the balance numbers. `GameFeelData` holds the numbers shared by every level, like walking speed.
- Each data file lists its own problems, and `GameManager` checks them before the level can start.

## About the recording

The recording was played by the auto-player through the game's own mouse input. The pale dot is its pointer. It loses one round by being too slow, then presses Play again and wins.
