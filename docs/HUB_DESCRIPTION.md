# Texts for the mod page on coigame.com

The Hub takes one original description and lets the author add own translations. English is the original, Russian is added as a translation.

## English

### Short description (max 180 characters)

The contracts profitability bonus now applies evenly to every contract instead of being lost to rounding.

### Description

The "contracts profitability" bonus from office focus and from the difficulty setting now applies evenly to every contract.

**The problem**

Each contract is stored as "give N, get M". The game applies the bonus to M and rounds the result to a whole number. When M is small, the bonus is lost or arrives in big jumps:

- Iron ore for uranium ore is "1 for 1". With the full +30 % office focus the game computes 1.3 and rounds it back to 1. The bonus does nothing.
- Wood for corn is "1 for 3". Nothing changes until the bonus reaches +18 %, then it jumps straight to 4 corn (+33 %).

**What the mod does**

It multiplies both sides of every contract by the same number, so "1 for 1" becomes "1000 for 1000". The exchange rate is the same, but the rounding error is now below 0.05 %. A +30 % bonus gives +30 % on every contract.

Nothing else changes: Unity costs, reputation requirements and ship capacity stay as they are.

**What changes for each contract**

The table shows the bonus you really get from office focus alone, without the difficulty bonus. With the mod every contract gets exactly the stated bonus. Fairness comes first: a few contracts that used to be rounded up now give a little less.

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

The difficulty setting "Contracts profitability" is multiplied with office focus. In vanilla a "1 for 1" contract doubles only when the combined multiplier reaches 1.5, which needs the +20 % or +30 % setting. With the mod the combined multiplier always applies in full.

**Save games and compatibility**

- Can be added to an existing save and removed from it. The mod stores nothing in the save.
- Contracts added by other mods are scaled too.
- A contract that trades a product for itself is left alone. Some mods use such contracts internally.
- No Harmony patches. The mod changes two fields of the contract definitions when the game loads.

## Русский

### Краткое описание (до 180 знаков)

Бонус выгоды с контрактов теперь действует на все контракты одинаково и больше не теряется при округлении.

### Описание

Бонус выгоды с контрактов от фокуса офиса и от настройки сложности теперь действует на все контракты одинаково.

**В чём проблема**

Каждый контракт записан в игре как «отдай N, получи M». Игра применяет бонус к M и округляет результат до целого. Когда M маленькое, бонус пропадает или приходит большими скачками:

- Железная руда на урановую руду — это «1 за 1». При полном фокусе офиса +30 % игра получает 1,3 и округляет обратно до 1. Бонус не даёт ничего.
- Древесина на кукурузу — это «1 за 3». Пока бонус меньше +18 %, не меняется ничего, а затем обмен сразу становится «1 за 4» (+33 %).

**Что делает мод**

Он умножает обе стороны каждого контракта на одно и то же число, так что «1 за 1» превращается в «1000 за 1000». Курс обмена остаётся прежним, а погрешность округления становится меньше 0,05 %. Бонус +30 % даёт +30 % на любом контракте.

Больше ничего не меняется: стоимость в Единстве, требования к репутации и вместимость кораблей остаются прежними.

**Что меняется для каждого контракта**

В таблице показан бонус, который вы реально получаете только от фокуса офиса, без бонуса сложности. С модом каждый контракт получает ровно заявленный бонус. Честность здесь важнее выгоды: несколько контрактов, которым раньше везло с округлением, теперь дают немного меньше.

| Отдаёте → получаете | Без мода при +10 % | Без мода при +20 % | Без мода при +30 % | С модом |
|---|---|---|---|---|
| Железная руда → Медная руда (1 : 1) | 0 % | 0 % | 0 % | Выгоднее на любом уровне |
| Железная руда → Боксит (1 : 1) | 0 % | 0 % | 0 % | Выгоднее на любом уровне |
| Железная руда → Известняк (1 : 1) | 0 % | 0 % | 0 % | Выгоднее на любом уровне |
| Железная руда → Урановая руда (1 : 1) | 0 % | 0 % | 0 % | Выгоднее на любом уровне |
| Медная руда → Железная руда (1 : 1) | 0 % | 0 % | 0 % | Выгоднее на любом уровне |
| Строительный песок → Дёрн (2 : 1) | 0 % | 0 % | 0 % | Выгоднее на любом уровне |
| Древесина → Кукуруза (1 : 3) | 0 % | +33,3 % | +33,3 % | Выгоднее до +16 %, меньше с +18 % (на 3,3 пункта при максимуме) |
| Мясо → Овощи (1 : 4) | 0 % | +25 % | +25 % | Выгоднее до +12 % и с +26 %, меньше от +14 % до +24 % |
| Дизельное топливо → Золото (100 : 8) | +12,5 % | +25 % | +25 % | Выгоднее при +2…+6 %, +14…+18 % и с +26 %, меньше при +8…+12 % и +20…+24 % |
| Бытовая электроника → Куриная тушка (1 : 5) | +20 % | +20 % | +40 % | Выгоднее при +2…+8 % и +22…+28 %, меньше при +10…+18 % и при +30 % (на 10 пунктов) |
| Резина → Древесина (10 : 5) | +20 % | +20 % | +40 % | Как в строке выше |
| Остальные 45 контрактов (за партию получаете 10 и больше) | около +10 % | около +20 % | около +30 % | Почти без изменений: без мода расхождение до 4 пунктов для партии в 10 и меньше 1 пункта для партии от 50 |

Настройка сложности «Доходность контрактов» перемножается с фокусом офиса. Без мода контракт «1 за 1» удваивается, только когда общий множитель достигает 1,5, а для этого нужна настройка +20 % или +30 %. С модом общий множитель всегда действует полностью.

**Сохранения и совместимость**

- Мод можно добавить в существующее сохранение и убрать из него. В сохранение он ничего не записывает.
- Контракты из других модов тоже масштабируются.
- Контракт, где товар меняется сам на себя, не трогается. Некоторые моды используют такие контракты для внутренних нужд.
- Патчей Harmony нет. Мод меняет два поля в определениях контрактов при загрузке игры.
