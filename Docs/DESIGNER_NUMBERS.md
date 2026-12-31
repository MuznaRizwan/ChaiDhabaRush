# Numbers a designer would want to change

Every number that changes how the game plays or feels, and where to change it. Click the asset in `Assets/Data` and edit it in the Inspector. No script needs to be opened.

"Moved" means the number was written inside a script before Task 2.

## Each menu item: `Chai`, `Samosa`, `Paratha`

| Number | Chai | Samosa | Paratha | Moved |
| --- | --- | --- | --- | --- |
| Cook time | 1.5 s | 2.5 s | 4 s | |
| Price | Rs 20 | Rs 30 | Rs 45 | |

## Each customer type: `Customers/Regular`, `OfficeWorker`, `TruckDriver`

| Number | Regular | Office worker | Truck driver |
| --- | --- | --- | --- |
| Patience, compared with the level's patience | x 1 | x 0.7 | x 1.5 |
| Items ordered at once | 1 | 1 | 2 |
| Tip, compared with the level's biggest tip | x 1 | x 3 | x 1.5 |
| Time spent eating, with the seat still taken | 1 s | 0.6 s | 1.8 s |
| Shirt colour | teal | blue | pink |

To make a new type, right-click in `Assets/Data/Customers` and choose Create > Chai Dhaba Rush > Customer Type. Then add it to a level's Customers list.

## Each level: `Levels/Level1` to `Level11`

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
| 11 (extra) | 21 | 14 s | Rs 1050 | 3 | 0 / 0 / 10 | 100 s | last 40 s |

| Level | Time between customers | Time between customers in the rush | Patience in the rush | Menu |
| --- | --- | --- | --- | --- |
| 1 | 5 s | - | - | chai, samosa |
| 2 | 4.8 s | - | - | chai, samosa, paratha |
| 3 | 4.6 s | 3.6 s | 16 s | chai, samosa, paratha |
| 4 | 4.4 s | 3.2 s | 15 s | chai, samosa, paratha |
| 5 | 4.4 s | 3 s | 14.5 s | chai, samosa, paratha |
| 6 | 4.2 s | 3 s | 14 s | chai, samosa, paratha |
| 7 | 4 s | 2.7 s | 13.5 s | chai, samosa, paratha |
| 8 | 3.8 s | 2.6 s | 13 s | chai, samosa, paratha |
| 9 | 3.7 s | 2.5 s | 13 s | chai, samosa, paratha |
| 10 | 3.6 s | 2.5 s | 13 s | chai, samosa, paratha |
| 11 (extra) | 5 s | 4 s | 11 s | chai, samosa, paratha |

These are also in each level file, but have the same value in all of them for now:

| Number | Now | Moved |
| --- | --- | --- |
| First customer walks in after | 0.3 s | yes |
| No new customers in the last | 6 s | |
| Biggest tip | Rs 10 | |

The game draws one annoyed face at the top for each annoyed customer a level allows. A rush of 0 seconds means the level has no rush.

## The order of the levels: `LevelList`

The game plays the levels in this order. To add one, copy a level file, change its numbers, and add it to this list.

## The whole game: `GameFeel`

These are the same in every level.

| Number | Now | Moved |
| --- | --- | --- |
| Customer walking speed | 10 units per second | yes |
| Time an angry customer reacts before getting up | 0.6 s | yes |
| Height of the hop while eating or angry | 0.2 | yes |
| Mouth turns annoyed below this much patience | 35% | yes |
| Customer trembles below this much patience | 25% | yes |
| Size of the tremble | 0.04 | yes |
| Length of the "not my order" shake | 0.35 s | yes |
| Size of the "not my order" shake | 0.12 | yes |
| Pulse of a finished item | 10% | yes |
| Time a pop-up message stays | 1.1 s | yes |
| Speed a pop-up message rises | 0.9 units per second | yes |
| Time the rush banner stays | 2 s | yes |
| Timer turns red when this much time is left | 10 s | yes |

## Set in the scene, not in a data file

| Number | Now | Why it is there |
| --- | --- | --- |
| Tables | 4 | Each table is an object in the scene |
| Tray places | 2 | Each place is an object in the scene |
| Stations | 3 | Each station is an object in the scene. It only shows in levels that sell its item |

## Left in the scripts on purpose

These make the drawing and the input work. Changing them would not change the balance.

- Camera size and screen shape (`FitCamera`)
- Half a second of ignoring the mouse after a touch, so one tap is not counted twice (`TapInput`)
- How fast the shake, hop and pulse move, and how the patience bar blends its colours (`Customer`, `CookingStation`)
- The width of the row of annoyed faces. More than 3 faces shrink to fit it (`Hud`)
- Size of the label behind a pop-up message, and where messages appear (`FloatingText`, `GameManager`, `CookingStation`, `TraySlot`)

## If a number is missing

New data files start empty. If something the game cannot run without is left empty, the level does not start, and the Console names the file and the number, for example `Level2: Money Target must be above 0.` There are no hidden stand-in values in the scripts.
