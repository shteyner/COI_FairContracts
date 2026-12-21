# Fair Contracts

A mod for Captain of Industry. The "contracts profitability" bonus now applies evenly to every contract.

## The problem

Each contract is stored as "give N, get M". The game applies the bonus to M and rounds the result to a whole number. When M is small, the bonus is lost or arrives in big jumps:

- Iron ore for uranium ore is "1 for 1". With the full +30 % office focus the game computes 1.3 and rounds it back to 1. The bonus does nothing.
- Wood for corn is "1 for 3". Nothing changes until the bonus reaches +18 %, then it jumps straight to 4 corn (+33 %).

## What the mod does

It multiplies both sides of every contract by the same number, so "1 for 1" becomes "1000 for 1000". The exchange rate is the same, but the rounding error is now below 0.05 %. A +30 % bonus gives +30 % on every contract.

The mod changes nothing else: prices in Unity, reputation requirements and ship capacity stay as they are.

## What changes for each contract

The table shows the bonus you really get from the office focus, without the difficulty bonus. With the mod every contract gets exactly the stated bonus.

| You give → you get | Vanilla at +10 % | Vanilla at +20 % | Vanilla at +30 % | With the mod |
|---|---|---|---|---|
| Iron ore → Copper ore (1 : 1) | 0 % | 0 % | 0 % | Better at every level |
| Iron ore → Bauxite (1 : 1) | 0 % | 0 % | 0 % | Better at every level |
| Iron ore → Limestone (1 : 1) | 0 % | 0 % | 0 % | Better at every level |
| Iron ore → Uranium ore (1 : 1) | 0 % | 0 % | 0 % | Better at every level |
| Copper ore → Iron ore (1 : 1) | 0 % | 0 % | 0 % | Better at every level |
| Manufactured sand → Dirt (2 : 1) | 0 % | 0 % | 0 % | Better at every level |
| Wood → Corn (1 : 3) | 0 % | +33.3 % | +33.3 % | Better up to +16 %, lower from +18 % (by 3.3 points at the maximum) |
| Meat → Vegetables (1 : 4) | 0 % | +25 % | +25 % | Better up to +12 % and from +26 %, lower from +14 % to +24 % |
| Diesel → Gold (100 : 8) | +12.5 % | +25 % | +25 % | Better at +2 % to +6 %, +14 % to +18 % and from +26 %, lower at +8 % to +12 % and +20 % to +24 % |
| Consumer electronics → Chicken carcass (1 : 5) | +20 % | +20 % | +40 % | Better at +2 % to +8 % and +22 % to +28 %, lower at +10 % to +18 % and at +30 % (by 10 points) |
| Rubber → Wood (10 : 5) | +20 % | +20 % | +40 % | Same as the row above |
| The other 45 contracts (you get 10 or more per batch) | about +10 % | about +20 % | about +30 % | Almost the same: vanilla is off by up to 4 points for a batch of 10 and by less than 1 point for a batch of 50 or more |

The difficulty setting "Contracts profitability" is multiplied with the office focus. In vanilla a "1 for 1" contract doubles only when the combined multiplier reaches 1.5, which needs the +20 % or +30 % setting. With the mod the combined multiplier always applies in full.

## Compatibility

- Can be added to an existing save and removed from it. The mod stores nothing in the save.
- Contracts added by other mods are scaled too.
- A contract that trades a product for itself is left alone. Some mods use such contracts internally.
- The mod uses no Harmony patches. It changes two fields of the contract definitions when the game loads.

## Build

```
powershell -File tools/build.ps1          # build only
powershell -File tools/build.ps1 -Deploy  # build and copy to %APPDATA%\Captain of Industry\Mods
```

Needs the game and Visual Studio Build Tools.

## For developers

[AGENT.md](AGENT.md) explains how the mod works, why it is built this way, what must not be broken, and how to check and release it.

## License

MIT, see [LICENSE](LICENSE). The license covers only the author's own work. Captain of Industry, its code and assets belong to MaFi Games and are used under the [Modding Policy](https://coigame.com/modding-policy).

The thumbnail was generated with fal.ai, see [art/README.md](art/README.md).
