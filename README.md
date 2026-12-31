# Chai Dhaba Rush

A small time-management game made in Unity. Customers sit down at a roadside dhaba, each one asks for an item, and you make it and serve it before their patience runs out. The art is plain shapes for now.

[Watch the recording](Docs/gameplay.mp4) . [One-page design](Docs/DESIGN.md) . [Playtests](Docs/PLAYTESTS.md) . [Designer numbers](Docs/DESIGNER_NUMBERS.md)

![A round in progress](Docs/screenshot.png)

## How to play

There are ten levels and one extra. Each one gives you a money target and a time limit, and you lose if too many customers leave annoyed. Use the arrows on the start screen to pick any level.

1. See what a customer wants.
2. Tap that station to make it.
3. Tap the station again when it is ready, to put it on your tray. The tray holds two items.
4. Tap the customer to serve.

| Customer | What is different |
| --- | --- |
| Regular | Orders one item and waits a normal time |
| Office worker | Orders one item, is impatient, and tips up to three times as much |
| Truck driver | Orders two items, waits longer, and pays when both are served |

Serve quickly for a bigger tip. Tap an item on the tray to bin it. From level 3 the last part of each level is a rush, when customers come faster and wait less. Mouse and touch both work.

## The ten levels

| Level | Customers | Patience | Target score | Annoyed limit | Regulars / office workers / truck drivers in 10 | Length | Rush |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 11 | 22 s | Rs 200 | 5 | 10 / 0 / 0 | 60 s | none |
| 2 | 15 | 21 s | Rs 340 | 5 | 10 / 0 / 0 | 75 s | none |
| 3 | 20 | 20 s | Rs 480 | 4 | 10 / 0 / 0 | 90 s | last 30 s |
| 4 | 21 | 19 s | Rs 560 | 4 | 8 / 2 / 0 | 90 s | last 30 s |
| 5 | 22 | 18 s | Rs 620 | 4 | 8 / 0 / 2 | 90 s | last 30 s |
| 6 | 23 | 18 s | Rs 700 | 3 | 7 / 1 / 2 | 90 s | last 35 s |
| 7 | 27 | 17 s | Rs 820 | 3 | 6 / 2 / 2 | 100 s | last 35 s |
| 8 | 29 | 17 s | Rs 950 | 3 | 5 / 2 / 3 | 100 s | last 40 s |
| 9 | 33 | 16 s | Rs 1100 | 3 | 4 / 3 / 3 | 110 s | last 45 s |
| 10 | 37 | 16 s | Rs 1250 | 3 | 4 / 3 / 3 | 120 s | last 45 s |

Level 11 is an extra, a truck stop where every customer orders two items. It was added with data files only, without changing a script:

| Level | Customers | Patience | Target score | Annoyed limit | Regulars / office workers / truck drivers in 10 | Length | Rush |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 11 | 21 | 14 s | Rs 1050 | 3 | 0 / 0 / 10 | 100 s | last 40 s |

"Customers" is the most that can come. Fewer arrive when the tables are full. Patience is for a regular before the rush. The target score is the money to earn.

The levels get harder in a planned way. Levels 1 to 5 each teach one new thing: the basics, the paratha, the rush, office workers, then truck drivers. Levels 6 to 10 mix everything, with more customers and less patience each time. [The planning sheet](Docs/difficulty-curve.xlsx) has the reason for each step and the test results.

## How to run it

1. Open the folder in Unity 6000.4.1f1.
2. Open `Assets/Scenes/Dhaba.unity`.
3. Press Play.
4. Tap the arrows beside Start to choose a level.

## Change the game without code

The numbers that decide how the game plays are in data files (ScriptableObjects) in `Assets/Data`. Click one in Unity, change it in the Inspector and press Play.

| Data file | What you can change |
| --- | --- |
| `Chai`, `Samosa`, `Paratha` | Name, picture, colour, cook time and price |
| `Customers/Regular`, `OfficeWorker`, `TruckDriver` | Patience, order size, tip, eating time and shirt colour |
| `Levels/Level1` to `Level11` | Length, money target, menu, which customers come and how often, customer patience, time between customers, the rush, the biggest tip, and how many annoyed customers lose the level |
| `LevelList` | Which levels are in the game, and their order |
| `GameFeel` | Things shared by the whole game, such as walking speed, how long customers react, and how long messages stay |

[Every number and its current value](Docs/DESIGNER_NUMBERS.md)

To add a level:

1. In `Assets/Data/Levels`, copy a level with Ctrl+D and change its numbers.
2. Open `Assets/Data/LevelList` and add the new file to the Levels list.
3. Choose File > Save Project.

The scripts hold no stand-in values for these. If a number the game cannot run without is empty, the level does not start, and the Console names the file and the number, for example `Level1: Money Target must be above 0.`

## Run the tests

1. In Unity, choose Window > General > Test Runner.
2. Open the EditMode tab and press Run All.

| Tests | What they check |
| --- | --- |
| `ScoringTests` | The tip shrinks with patience, each customer type multiplies it, and the pay adds up |
| `PatienceTests` | Patience runs down only while waiting, and running out makes the customer leave angry |
| `LevelLoadingTests` | All the levels load and are complete, and a missing number is reported by name |

No test knows a level's own numbers, so you can rebalance a level without breaking one.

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
| `Assets/Tests` | The edit mode tests. They are not part of the game either |

## How the code fits together

- `GameManager` goes from level to level and runs each one: arrivals, money, timer, win and lose.
- `CustomerStateMachine` decides what a customer is doing: arriving, waiting, eating, leaving happy or leaving angry. `ChangeTo` is the only place where the state changes, and it refuses a change that makes no sense, like arriving straight to eating.
- `Customer` shows that state: walking, the order bubble, the patience bar and the face. `Seat` is where they sit.
- `CookingStation` makes one item. `Tray` and `TraySlot` hold finished items.
- `TapInput` turns a mouse click or a touch into one `OnTap` call on whatever was tapped.
- `Hud` shows the numbers and the start and result screens. It draws one annoyed face for each annoyed customer the level allows.
- `Scoring` works out the tip and what a customer pays.
- `MenuItemData`, `CustomerTypeData` and `LevelData` hold the balance numbers. `LevelListData` holds the order of the levels. `GameFeelData` holds the numbers shared by every level, like walking speed.
- Each data file lists its own problems, and `GameManager` checks them before the level can start.

## About the recording

The recording is from before the ten levels were added. It was played by the auto-player through the game's own mouse input. The pale dot is its pointer. It loses one round by being too slow, then presses Play again and wins.
