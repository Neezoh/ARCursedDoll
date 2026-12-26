# How to test AR Cursed Doll on a laptop

You don't need a phone. Unity shows a pretend room, and your mouse stands in for the phone.

## What you need

- Unity Hub with Unity 6000.3.31f1 (use this exact version)
- A mouse (holding right click on a touchpad is awkward)
- The latest project from GitHub (the `main` branch)

## Get the project

If you don't have it yet:

```
git clone https://github.com/Neezoh/ARCursedDoll.git
```

If you already have it:

```
git fetch
git switch main
git pull
```

In GitHub Desktop, choose `main` under Current branch, then pull.

In Unity Hub, click Add, then Add project from disk, and pick the `ARCursedDoll` folder. The first time it opens can take several minutes.

## Set up a phone-sized screen

1. Click the Game tab. Make sure it says Game, not Simulator.
2. At the top of that tab, open the screen size list (it usually says Free Aspect).
3. Click the + at the bottom of the list.
4. Set Label to `Phone`, Type to Fixed Resolution, Width to `1080` and Height to `1920`. Click OK.
5. Choose Phone from the list. If the picture is cut off, drag the Scale slider to the left.

Also change one setting, or the pretend room can stop working: open Edit, Preferences, General (on a Mac, Unity, Settings), and set Script Changes While Playing to Recompile After Finished Playing.

## Play the game

1. In the Project window, open `Assets/Scenes/Game.unity`.
2. Press the Play button at the top of Unity.
3. Click Start.
4. Hold the right mouse button and move the mouse to look around. While holding it, use W, A, S and D to walk, and Q and E to go down and up.
5. Look slowly around the floor until a marker appears.
6. Left click the floor to place the doll. Do this before pressing any other button.

### Win

The doll has to be on the floor.

1. Click Place: Chalk. A red circle and star draw themselves.
2. Click Place: Candle three times.
3. Click Place: Match.

The win screen appears a few seconds later.

### Lose

Look away from the doll, wait a few seconds, then look back. It will be closer. Keep doing this until it reaches you. For a quick check of the lose screen, click Test: Doll.

## Other buttons

| Button | What it does |
|---|---|
| Test: Candle, Test: Match, Test: Chalk | Puts that item in the inventory. The candle counts up from 1/3 to 3/3. |
| Inventory | Opens the inventory. Click an item to read the thought about it. |
| Test: Page | Opens a diary page. |
| Reset placement | Removes the doll so you can place it again. |

The Test and Place buttons stand in for items and riddles that aren't in the room yet.

## What to check

- [ ] The main menu shows, with the REC clock running
- [ ] The doll appears on the floor
- [ ] The candle number goes up to 3/3
- [ ] The chalk, candles and matches appear around the doll
- [ ] The win screen shows
- [ ] The lose screen shows
- [ ] Restart takes you back to the main menu, and you can play again

## If something goes wrong

| Problem | What to do |
|---|---|
| Screen is black or blank, for example after Restart | Press Play to stop, then press Play again. |
| Still black | Open Edit, Project Settings, XR Plug-in Management, click the computer tab, and tick XR Simulation. |
| Clicking doesn't place the doll | Look down and around until the marker appears, then click the floor. |
| "Not here" message | The doll is on a table or other raised surface. Click Reset placement and put it on the floor. |
| Anything else | Send the group a screenshot, plus any red text from Window, General, Console. |
