# Unity Slot Game

## Overview
A 3-reel, single-payline slot machine. Match all three symbols to win.

## Run the WebGL build
From the repository root:

    python -m http.server 8000 --directory Build/WebGL

Then open http://localhost:8000

## Payouts (x bet)
| Symbol | Weight | 3 in a line |
|---|---|---|
| Cherry | 3 | 3 |
| Bell | 4 | 2 |
| Seven | 2 | 10 |
| BAR (Wild) | 1 | 25 |

Theoretical return to player is about 92%, with a line win on about 21% of spins.

## Bonus features
- BAR is Wild and substitutes for any other symbol.
- 2 or more Cherries on the payline award 1 free spin at the same bet.
- Animated lever.

## Approach
- The outcome is picked by weighted RNG before the reels move; animation only displays it.
- Rules (Paytable), randomness (SymbolPicker), animation (Reel), display (SlotUI) and
  game flow (SlotMachine) are separate classes.
- Symbols are ScriptableObjects, so balancing needs no code changes.
