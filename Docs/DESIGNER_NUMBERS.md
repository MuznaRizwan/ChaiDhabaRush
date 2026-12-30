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

## Each level: `Level1`

| Number | Level 1 | Moved |
| --- | --- | --- |
| Length of the level | 90 s | |
| Money target | Rs 600 | |
| Annoyed customers before you lose. The game draws one face at the top for each | 3 | |
| Which items are on the menu | all three | |
| Which customer types come, and how often | 8 regulars to 1 office worker and 1 truck driver | |
| Customer patience | 16 s | |
| First customer walks in after | 0.3 s | yes |
| Time between customers | 3.8 s | |
| No new customers in the last | 6 s | |
| Rush starts when this much time is left | 35 s | |
| Patience in the rush | 12 s | |
| Time between customers in the rush | 2.2 s | |
| Biggest tip | Rs 10 | |

## The whole game: `GameFeel`

These are the same in every level.

| Number | Now | Moved |
| --- | --- | --- |
| Customer walking speed | 11 units per second | yes |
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
| Stations | 3 | Each station is an object in the scene |

## Left in the scripts on purpose

These make the drawing and the input work. Changing them would not change the balance.

- Camera size and screen shape (`FitCamera`)
- Half a second of ignoring the mouse after a touch, so one tap is not counted twice (`TapInput`)
- How fast the shake, hop and pulse move, and how the patience bar blends its colours (`Customer`, `CookingStation`)
- The width of the row of annoyed faces. More than 3 faces shrink to fit it (`Hud`)
- Size of the label behind a pop-up message, and where messages appear (`FloatingText`, `GameManager`, `CookingStation`, `TraySlot`)

## Still to come in Task 2

- A list of levels, so the game knows which one comes next

## If a number is missing

New data files start empty. If something the game cannot run without is left empty, the level does not start, and the Console names the file and the number, for example `Level2: Money Target must be above 0.` There are no hidden stand-in values in the scripts.
