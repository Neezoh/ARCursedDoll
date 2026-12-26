# AR Cursed Doll

An Android AR horror puzzle game made in Unity. The player records paranormal activity for a living. While filming in an abandoned house, they find an old doll that moves closer whenever they look away. They have to collect three ritual items and place them around the doll to break the curse before it reaches them.

The whole game looks like the player's own recording, with a REC light, a running clock and tape static. It only looks that way. Nothing is saved to the phone.

## What's new (27 December)

- `Assets/Scenes/Game.unity` joins the menus, floor scan and doll into one game.
- A new doll model, sized like a real doll. How it sits, crawls and falls is a trial.
- The main menu, lose screen and win screen now look like a tape recording.
- The items are a candle (found three times), a match and red chalk.
- The ritual draws itself around the doll.
- You can test on a laptop with a mouse: see [TESTING.md](TESTING.md). This needed a few lines in `ARFloorPlacement` so a left click counts as a tap, only inside Unity.

If you are building the riddles, add items with the exact names `Candle`, `Match` and `Chalk`, and give `Candle` three times.

Known problem: the screen can go blank after Restart inside Unity. Press Play to stop, then Play again.

## Gameplay

1. Scan the floor. The player points the phone camera at the floor so the app can place the doll and the room.
2. Find the diary pages. Pages hidden around the room explain where the curse came from and how to break it.
3. Watch the doll. Each time the player looks away, the doll gets closer.
4. Solve riddles. They give the ritual items, which go into the inventory: a candle, a match and red chalk. The player has to find three candles, and the slot counts them from 1/3 to 3/3.
5. Perform the ritual. The doll has to be on the floor. The player places the items around it before it reaches them, and the ritual draws itself as they do: a red chalk star inside a circle, one candle in front, one on the left and one on the right, and a dropped matchbox with its matches spilled outside the ring. The candles light once the match is down. Placing the first item holds the doll still.

Searching for pages and items means turning away from the doll, which lets it move closer.

## The doll

- It is sitting down when it is placed.
- It does not come closer while the player is watching it, though it may sway and twitch.
- When the player looks away, it moves closer. It crawls for the first two moves, then walks.
- If it goes past the edge of a table, it falls to the floor and lies there staring.

The sitting, crawling and falling behaviour is a trial version that the team has not agreed on yet.

## Endings

- Win: all three ritual items are placed around the doll and the curse breaks.
- Lose: the doll reaches the player first, which triggers a jump scare.

## Progress (27 December 2026)

| Feature | What it does | Status |
|---|---|---|
| Floor scan | Places the doll on a detected surface | Built |
| Doll movement | The doll gets closer when the player is not looking | Built |
| Inventory | Stores the ritual items the player has collected | Built, with a candle, a match and red chalk |
| Diary reader | Shows the text of a page | Built, but the pages are not written |
| Win and lose screens | Show the ending and let the player restart | Built |
| Recording look | Tape overlay on the menu and end screens | Built, but the diary and inventory keep the paper style |
| Riddles | The player solves them to collect the ritual items | Not built yet |
| Creepy sounds | Audio that builds fear while the player searches | Not built yet |
| Jump scare | Plays when the doll reaches the player | Not built yet |

## Menus and screens (Task C)

This part covers the menus, inventory, diary reader, win and lose screens, and the check that all three items are placed. Scripts are in `Assets/Scripts/UI`, the prefab is in `Assets/Prefabs/UI` and the test scene is `UITest`.

- [x] Test scene with a Canvas set to Scale With Screen Size (1080 x 1920)
- [x] Button that opens and closes the inventory panel
- [x] Inventory with three slots for the ritual items
- [x] Main menu with start and quit buttons
- [x] Diary reader
- [x] Win screen and lose screen, each with a restart button
- [x] Check that all three items are placed, then show the win screen

| Script | What it does |
|---|---|
| `InventoryToggle` | Opens and closes the inventory panel |
| `Inventory` | Remembers the collected items, fills the slots and shows the player's thought about an item |
| `MainMenu` | Handles the Start and Quit buttons |
| `DiaryReader` | Shows and closes a diary page |
| `EndScreens` | Shows the win or lose screen and restarts the game |
| `RitualCheck` | Counts the placed items and reports when all three are down |
| `RitualCircle` | Draws the chalk, candles and matches around the doll |
| `DollTwitch` | Twitches the doll's head on the main menu |
| `VcrOverlay` | Runs the clock, REC light and static |

### What the menus need from other parts

| Event | From | What the menus do |
|---|---|---|
| Ritual item collected | Diary and riddles | Fill an inventory slot |
| Diary page found | Diary and riddles | Show it in the diary reader |
| Ritual item placed | AR placement | Count it towards the win check |
| Doll reaches the player | Doll movement | Show the lose screen after the jump scare |

The `Test:` and `Place:` buttons stand in for these until the other parts are ready.

## Trying it on a laptop

Follow [TESTING.md](TESTING.md). It covers setup, a phone-sized screen, how to play and what to check.

For testing on a phone, see [TASK_B_AR_SETUP.md](TASK_B_AR_SETUP.md). The Android build profile needs `Game` added to its scene list.

## Working rules

- Work in `UITest` or a prefab, not the main scene.
- Run your part before pushing it.
- Make sure you can explain what each script does.
