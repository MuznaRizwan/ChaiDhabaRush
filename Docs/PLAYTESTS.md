# Playtests

`Assets/Editor/AutoPlay.cs` sends simulated mouse and touch events to the game, so the same input code runs as in a real game. It plays at different speeds, from quick (0.5 seconds per tap) to slow (1.8 seconds per tap).

The metrics of hard and easy are characterised as follows, also the game is fun to play.

## Before the last change

Customers waited 13 seconds and arrived every 3 seconds. In the rush they waited 11 seconds and arrived every 2 seconds.

| Round | Input | Seconds per tap | Result | Money | Served | Annoyed | Ended at |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | mouse | 0.5 | Won | Rs 1110 | 31 | 0 | 90 s |
| 2 | touch | 0.5 | Won | Rs 1192 | 30 | 1 | 90 s |
| 3 | mouse | 0.7 | Won | Rs 1066 | 29 | 1 | 90 s |
| 4 | touch | 0.7 | Won | Rs 1085 | 29 | 1 | 90 s |
| 5 | mouse | 0.9 | Won | Rs 966 | 27 | 2 | 90 s |
| 6 | touch | 0.9 | Won | Rs 899 | 27 | 2 | 90 s |
| 7 | mouse | 1.2 | Lost | Rs 369 | 9 | 3 | 44 s |
| 8 | touch | 1.2 | Lost | Rs 362 | 10 | 3 | 47 s |
| 9 | mouse | 1.8 | Lost | Rs 157 | 6 | 3 | 41 s |
| 10 | touch | 1.8 | Lost | Rs 191 | 5 | 3 | 32 s |

Problem: a player at 1.2 seconds per tap lost about halfway through, before the rush had even started.

## After the change

The calm part is gentler: customers wait 16 seconds and arrive every 3.8 seconds. In the rush they wait 12 seconds and arrive every 2.2 seconds.

| Round | Input | Seconds per tap | Result | Money | Served | Annoyed | Ended at |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | mouse | 0.5 | Won | Rs 1019 | 26 | 0 | 90 s |
| 2 | touch | 0.5 | Won | Rs 1053 | 27 | 0 | 90 s |
| 3 | mouse | 0.7 | Won | Rs 915 | 24 | 1 | 90 s |
| 4 | touch | 0.7 | Won | Rs 942 | 25 | 1 | 90 s |
| 5 | mouse | 0.9 | Won | Rs 823 | 23 | 1 | 90 s |
| 6 | touch | 0.9 | Won | Rs 921 | 23 | 2 | 90 s |
| 7 | mouse | 1.2 | Lost | Rs 724 | 20 | 3 | 89 s |
| 8 | touch | 1.2 | Lost | Rs 710 | 20 | 3 | 90 s |
| 9 | mouse | 1.8 | Lost | Rs 352 | 10 | 3 | 59 s |
| 10 | touch | 1.8 | Lost | Rs 228 | 8 | 3 | 51 s |

Quick and average players win. A player at 1.2 seconds per tap now has enough money but loses their third customer in the last few seconds, so winning is within reach. A slow player loses.

The pop-up messages ("+Rs 30", "Too slow!") were also hard to read on the pale wall, so they now sit on a dark label.

## How did the game feel
At first i kept clicking on the tray which kept binning it only to realize a little later that the press on customers allow selling the items to them
There is no boring waiting - you can really feel the rush
The rush was exciting
When i lost or won I clearly knew why
I wanted to play it again


