# Working on Fair Contracts

This file is for whoever continues the mod, a person or an AI agent. It explains why the mod is built the way it is, what must not be broken, and how to build, check and release it.

The player-facing description is in [README.md](README.md). The texts published on the mod page are in [docs/HUB_DESCRIPTION.md](docs/HUB_DESCRIPTION.md).

## The problem the mod solves

The game has a "contracts profitability" bonus. It comes from two places:

- office focus `ContractsProfitInc`: +2 % per step, 15 steps at most;
- the difficulty setting "Contracts profitability": 0, 10, 20 or 30 %.

Both change one global property, `ContractsProfitMultiplier`. The two sources are multiplied, not added:

```
M = (100 % + difficulty setting) × (100 % + 2 % × focus steps)
```

Every contract is stored as two whole numbers: how much you pay (`QuantityToPayWith`) and how much you get (`QuantityToBuy`). The game applies the bonus like this:

```
toBuy = round(QuantityToBuy × M)            // rounds half up
bought = min(floor(cargo × toBuy / QuantityToPayWith), free import capacity)
paid   = floor(bought × QuantityToPayWith / toBuy)
```

The rounding in the first line is the problem. With `QuantityToBuy = 1` (iron ore for uranium ore) the result stays 1 until M reaches 1.5. With `QuantityToBuy = 3` (wood for corn) it jumps from 3 to 4 at M = 1.167. Contracts with large numbers follow the bonus almost exactly, so the same bonus is worth very different amounts on different contracts.

## How the mod solves it

When the game loads, the mod multiplies both numbers of each contract by the same factor, so that `QuantityToBuy` becomes at least 1000. "1 for 1" becomes "1000 for 1000". The exchange rate is unchanged, and the rounding error of the bonus drops below 0.05 %.

All of it is in [FairContractsMod.cs](FairContractsMod.cs), in `RegisterDependencies`.

## Why it is done this way

**Scaling the data instead of patching the formula.** The formula is used in four methods of `ContractsManager`. Replacing them with Harmony would need four patches that break whenever the game changes those methods. Scaling needs no Harmony at all and touches two fields.

**`RegisterDependencies`, not `RegisterPrototypes`.** The game calls `RegisterPrototypes` for every mod first, and `RegisterDependencies` after that. At that point contracts added by other mods already exist, so they are scaled too. It is also before any game object reads the contracts.

**Reflection.** `QuantityToBuy` is `private readonly`, `QuantityToPayWith` is `public readonly`. Neither can be set from normal code. If the fields are renamed or change type, the mod logs a warning and leaves all contracts alone. It must never throw at this stage: an exception here stops the game from loading.

**Target of 1000.** The game computes in 32-bit integers, and the largest product is `cargo × toBuy`. With `toBuy` around 1700 (1000 × the largest multiplier 1.69) an overflow would need more than a million units of cargo in one trip. A larger target gives no visible gain. `MAX_SCALED_QUANTITY` caps the scaled numbers in case another mod adds a contract with huge quantities.

**Contracts with `QuantityToBuy` of 1000 or more are skipped.** They already follow the bonus closely, and leaving them alone keeps the numbers small.

**Contracts that trade a product for itself are skipped.** They are not real trades. The Landfill Ship mod uses one ("mixed material for mixed material") to make a ship carry cargo. If it were scaled, the profit bonus would start multiplying that cargo.

**Fairness over profit.** Some contracts were lucky with the rounding: wood for corn gives +33 % at a +18 % bonus. With the mod they give exactly the stated bonus, which is less. This is intended. Do not add exceptions that keep the lucky cases.

## What must not be broken

- **Saves.** The mod stores nothing in the save and can be removed at any time. Keep it that way: no new prototypes, no saved state.
- **Exchange rates.** Both sides of a contract are always multiplied by the same factor.
- **Scaling twice.** `s_scaled` remembers the prototypes already scaled. Without it, a contract capped below the target would be scaled again if the same prototype objects were seen twice.
- **Game code.** The repository must not contain game files or decompiled game code. The Modding Policy allows only short excerpts that are necessary. See [LICENSE](LICENSE).

## Build

```
powershell -File tools/build.ps1          # build into dist/FairContracts
powershell -File tools/build.ps1 -Deploy  # also copy to %APPDATA%\Captain of Industry\Mods
```

Needs the game and Visual Studio Build Tools (the script uses the Roslyn compiler that comes with MSBuild). The game folder is the `-GameRoot` parameter, by default the Steam folder.

## Check in the game

1. Enable the mod and load a save that has an office with the contracts profitability focus.
2. Open the contract "iron ore for uranium ore". The estimate per ship trip must grow by the bonus percentage. Without the mod it does not change until the multiplier reaches 1.5.
3. Find the line `FairContracts: scaled N contracts, left M unchanged` in the game log. In game version 0.8.8d the log says `scaled 55 contracts, left 1 unchanged`: the game has 56 contracts and one of them already gives 1500. Each contract another mod adds changes these numbers.
4. Disable the mod and load the same save: the contracts are back to the vanilla behaviour.

## After a game update

1. Build. Compile errors show changes in the public API.
2. Start the game and look for `FairContracts:` lines in the log. The warning "contract fields were not found" means the fields were renamed: find the new names in `Mafi.Core.World.Contracts.ContractProto`.
3. Check that the formula is still the same: `ContractsManager.GetToBuy`, `ContractProto.GetQuantityToBuy`, `Percent.Apply`.
4. Rebuild the table, see below. New or changed contracts change it.
5. Update `min_game_version` in `manifest.json` if needed. The owner maintains the version number.

## The table of contracts

The table in the README and on the mod page is computed, not written by hand.

```
dotnet build tools/dump -c Release --source https://api.nuget.org/v3/index.json
dotnet tools/dump/bin/Release/net8.0/dump.dll "<game>/Captain of Industry_Data/Managed/Mafi.Base.dll" work/base.cs
python tools/contracts_table.py work/base.cs work/rows.json
```

`tools/dump` decompiles a whole game library into one file so it can be searched. The result is game code: it goes to `work/`, which git ignores, and must never be committed. `tools/contracts_table.py` finds every contract in it and prints, for each one, the bonus the game really gives at +10 %, +20 % and +30 % of office focus.

Product names in the table come from the game's `Translations/en.json` and `ru.json`, keys `Product_<Id>__name`.

The dump tool needs .NET 8. If the system `dotnet` is older, use another installation and set `DOTNET_ROOT` to it.

## Release

1. The owner sets the version in `manifest.json`.
2. Build, then pack the folder `dist/FairContracts` into `FairContracts_<version>.zip`. The archive must contain the folder `FairContracts` with `FairContracts.dll`, `manifest.json` and `thumbnail.png`.
3. On coigame.com open the mod page, "New version", upload the archive.
4. Update the description on the page if [docs/HUB_DESCRIPTION.md](docs/HUB_DESCRIPTION.md) changed. English is the original text, Russian is added as a translation in the language selector.
5. Add the new version to [CHANGELOG.md](CHANGELOG.md) and to the Changelog section of the mod settings on the page. The changelog is kept in English only. The site needs the version heading in the form `v1.2.3` on its own line.

Commits, pushes, archives and publishing on the site are done only with the owner's permission.

## Open items

- The manifest says `min_game_version` 0.8.8, and the mod was run on 0.8.8d. On the mod page the owner marked it as working on 0.8.8 to 0.8.9.
- The mod page is a draft until the owner publishes it.
- The archive of 0.1.0 uploaded to the site was built before the thumbnail was added. The thumbnail on the page was uploaded separately.
- The thumbnail is generated art. The source and the prompt are in [art/](art/README.md).
