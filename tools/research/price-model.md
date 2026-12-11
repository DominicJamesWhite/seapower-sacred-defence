# Estimating warship prices

The model usually lands within twice the real price. It missed by a median of 47% on 19 ship classes kept back for the test. 18 of the 19 were within 2 times, which was lucky: over 200 other random test sets the typical share is 88%. The typical median miss over those sets is 32%. Treat every figure it gives as an estimate.

`price-pass.csv` gives every unlisted ship, its source price, the model's price and the one used.

Run it with `python tools/price_model.py`. It writes `tools/research/price-estimates.csv`.

## What is predicted

The price of a new ship, in today's US dollars, without missiles and torpedoes. `tools/catalogue.py` adds those separately.

The sources are not fully consistent about this:

- British and Japanese figures are budget costs of the finished ship.
- US landing ships are shipbuilder prices. They leave out equipment the Navy bought itself.
- The Perry, Knox and Los Angeles prices are programme averages. They may include some development.
- The Soviet export list gives the Osa price without missiles. For other ships it does not say.

## Method

The model is a regression on the logarithm of price. It uses:

- displacement
- year of the price
- whether the ship is a submarine, is nuclear, or is a support ship (landing ship, sweeper or supply ship)
- air defence: none, short-range missiles, or missiles reaching 20 km
- builder country: USA, UK, Japan, USSR or China. All others share one level.

Every effect except size and year is pulled towards zero, because the sample is small. A class counts once however many versions it has.

What the fitted model says:

- Doubling the size raises the price by about 70%.
- Each decade adds about 20% on top of inflation.
- Nuclear power adds about 75%.
- A support ship costs about half as much as a warship of its size.
- A Soviet ship costs about a third less.

These fit published work. RAND found that US ship prices rose 3% to 6% a year faster than inflation, partly because ships became heavier and more complex ([RAND, 2006](https://www.rand.org/pubs/research_briefs/RB9182/index1.html)). The 2% here is lower because the model counts size and missiles separately.

## How it was tested

1. 79 classes with a real price were collected. They are in `data/price-model-training.csv`.
2. 19 were drawn at random and set aside before any fitting. They are in `data/price-model-holdout.txt`.
3. The other 60 were used to choose the model. Each class was left out in turn and guessed from the rest.
4. The rule was to take the lowest error, or a simpler model within 3% of it.
5. The 19 were scored once, and nothing was changed to improve the score. A stricter test for marking estimates as extrapolating was added later. It changes no estimate.
6. The final estimates use all 79 classes.

Speed, weapon cost, crew, carrier and a separate Soviet trend were tried. None beat the chosen model. Weapon cost came close, but most Soviet weapon prices are guesses.

Holdout classes: Adams, Austin, Broadsword, Don, Foxtrot, Hatsuyuki, Hermes, Kara, Kitty Hawk, Oscar, P-4, Petya, Sacramento, Sverdlov, Trafalgar, Tribal, Uzushio, Valiant and Churchill, Yamagumo.

## Results on the holdout

| Method | Median miss | Within 1.5 times | Within 2 times |
|---|---|---|---|
| Model | 47% | 58% | 95% |
| Median price per tonne by kind | 56% | 47% | 74% |
| Tonnage alone | 70% | 42% | 58% |

A miss of 47% means the estimate is 1.47 times too high or too low.

| Model, by group | Classes | Median miss | Within 1.5 times | Within 2 times |
|---|---|---|---|---|
| Western | 12 | 47% | 58% | 100% |
| Soviet | 7 | 29% | 57% | 86% |
| Ships | 14 | 49% | 50% | 93% |
| Submarines | 5 | 29% | 80% | 100% |

No Chinese class was in the holdout.

The 80% ranges held the price for 71% of classes. They are a little too narrow: a factor of 2 either way is a fairer range than the 1.75 in the file.

In cross-validation the model missed by a median of 29% on Western classes and 24% on Soviet and Chinese ones. One model serves both, with the lower Soviet level. Export list prices and Soviet home prices showed no clear difference.

Worst holdout misses (estimate divided by price):

- Sverdlov, 0.49: a 1952 cruiser built around guns and armour, which the model cannot see.
- Sacramento 1.94 and Austin 1.93: large hulls with little equipment. Austin's price also leaves out Navy-bought equipment.
- Don, 0.53: a submarine tender, better equipped than a landing ship.
- Hatsuyuki 0.56 and Broadsword 0.59: expensive electronics for their size.

## Where not to trust it

48 of the 57 estimates are marked as extrapolating. This means fewer than four priced classes of the same kind are within three times the ship's size, or the year or country is poorly covered.

| Ships | Problem | Use instead |
|---|---|---|
| Soviet nuclear submarines | Only three real prices. The model puts the November 2.5 times too high | The estimate for the Victor II and Charlie II. For the 1960s Echo II, Victor I and Charlie I, a figure between it and the guess |
| Alfa | The model does not know about titanium or its reactor | The research guess |
| Chinese boats, submarines and landing ships | The only Chinese prices are two frigate and destroyer classes | The research guess |
| Western boats under 200 t | Real prices near this size differ by 4 times a tonne | The research guess, with a wide range |
| Kilauea, Delvar and large landing ships | The model overprices most support ships | The research guess |
| Orel | No Soviet carrier has a real price | The research guess |
| Nine second-hand or converted ships | The model prices new ships | The research guess |

Other rules used in `price-pass.csv`:

- Sister ships, and copies such as the Type 010, take one price.
- The November and Han take a figure halfway between their weak source and the model.
- The Agosta, Tango and Aliya keep the research guess, as the model puts them out of line with close relatives.
- Shoulder-fired missiles do not count as air defence.
- British nuclear submarines are priced from the middle of their building.

## Prices left out of training

- **Mistaken figures, now replaced:** Belknap ($41.5m), Leahy ($41.6m) and Adams ($26.3m, from the source note). They equal the yearly running costs in 1998 dollars in `more-ships-usa.md`.
- **Derived from other ships:** Garcia, Brooke, Coontz, Mahan, Gearing, Minegumo, Drummond, Chengdu, Jiangdong, Type 021, Type 037, Petya II, Krivak II, Osa II, Tarantul, Nanuchka, Grisha III, Kynda, Kresta II, Kanin, Udaloy, Kirov, Kiev, Combattante II, and the Foxtrot and Romeo rows based on other submarines.
- **Estimates of part of a ship or of one never built:** Moskva (a CIA model without weapons) and the Alaska strike cruiser.
- **Second-hand sales:** Brooklyn, Sumner, Argentine Gearing, 25 de Mayo, Algol.
- **Refits and conversions:** Iowa, Leander Ikara and Exocet, Takatsuki 1984, Tachikaze 1984, modified Kashin. Hermes uses its original build cost only.
- **Unarmed or shipbuilder-only boats:** Sa'ar 1 to 3, Pegasus.
- **Unclear contents:** Agosta and Galerna, Lütjens, Adelaide, Beir Grassa, Tarantul export, Han, Kondor II.
- **Merchant tankers:** T2, Leaf, Boris Chilikin, Kazbek.
- **Duplicates:** Bunker Hill (a plan figure), Hércules, Sauda, Australian and Canadian Oberons, Albacora, Hangor, County and Bristol variants.

## Weaknesses

- Displacement comes from the game. It is usually full load, or submerged for submarines, but not always.
- The year is the year of the price, not always the year of the order.
- The small Soviet boats rest on one export price list.
- The holdout is small. A few different classes would move the results.

## Aircraft

No aircraft model was made. Only seven research guesses needed one. Most are versions of an aircraft that already has a price. The game files give no weight, which is the main driver of aircraft cost.
