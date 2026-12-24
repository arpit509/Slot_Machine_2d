# Slot Machine 2D

## Game Overview
A 3-reel, single-payline slot machine built in Unity with C#.
Match all three symbols on the middle line to win.

## Screenshots

### Gameplay
![Gameplay](Screenshots/Gameplay.png)

### Paytable
![Paytable](Screenshots/Paytable.png)

## How to Play
1. Choose a bet (10, 20, 50 or 100) with BET UP and BET DOWN.
2. Press SPIN.
3. Wins are added to your balance. You start with 1000.
4. Open PAYTABLE to see payouts and rules.

## Run the WebGL Build
You need Python installed. Clone or download the repository, then run this from its root:

    python -m http.server 8000 --directory Build/WebGL

Open http://localhost:8000 in your browser.

## Payouts
| Symbol | Weight | 3 in a line (x bet) |
|---|---|---|
| Cherry | 3 | 3 |
| Bell | 4 | 2 |
| Seven | 2 | 10 |
| BAR (Wild) | 1 | 25 |

Theoretical return to player is about 92%, with a line win on about 21% of spins.

## Bonus Features
- BAR is Wild and substitutes for any other symbol.
- 2 or more Cherries on the payline award 1 free spin at the same bet.
- Animated lever and staggered reel stops.
- Paytable popup and "Play again?" popup.
- Background music, spin, win and button click sounds.

## Approach
- A weighted random generator picks the outcome before the reels move.
  The animation only displays it.
- Each class has one job: Paytable (win rules), SymbolPicker (randomness),
  Reel (animation), SlotUI (display) and SlotMachine (game flow).
- Symbols are ScriptableObjects, so odds and payouts can be changed without editing code.

## Project Structure
- Assets/Scripts: game code, split into Core, Reels and UI
- Assets/Prefabs: reusable objects
- Assets/UI: art
- Assets/Sounds: audio
- Build/WebGL: playable build

## Credits
- Art: provided with the assignment.
- Audio: ElevenLabs.