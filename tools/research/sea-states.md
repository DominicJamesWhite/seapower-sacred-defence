# Sea states by region and month

This file gives, for 25 sea regions and each month, how often the sea is rough or severe. **Rough** means significant wave height (Hs) of 4 m or more: sea state 6 or worse on the NATO ANEP-11 scale. **Severe** means Hs of 6 m or more: sea state 7 or worse. Significant wave height is the average height of the highest third of the waves. Each figure is the share of hours in that month, in percent.

## Method and main source

No published atlas found gives monthly Hs exceedance for all of these regions. So every figure here is **worked out** from one sourced data set: the ERA5 wave reanalysis of the European Centre for Medium-Range Weather Forecasts (ECMWF), run by the Copernicus Climate Change Service. A reanalysis is a weather model run over past years and corrected with observations.

1. Hourly Hs was downloaded for 1 January 1991 to 31 December 2020: 30 years, 262,992 hours for each cell. It came through the Open-Meteo marine API, model `era5_ocean` (ERA5, 0.5° grid, about 50 km). Docs: https://open-meteo.com/en/docs/marine-weather-api. Original data: https://cds.climate.copernicus.eu/datasets/reanalysis-era5-single-levels (variable "significant height of combined wind waves and swell").
2. One to three grid cells were picked inside each region's box in tools/regions.py and tools/places.py. The first cell is the main one and fills the table. The others are listed under each table.
3. For each calendar month: rough % = hours with Hs ≥ 4.0 m ÷ hours with a value × 100. Severe % uses Hs ≥ 6.0 m.
4. Hours with no value were left out. ERA5 leaves Hs blank where sea ice covers the cell. This only happens in the Baltic and the Sea of Okhotsk, and is noted there.

Each cell's data can be fetched again from the URL under its table. The URL asks for a point inside the region. The service answers with the nearest ERA5 sea cell, whose position is the one given in the text.

**Limits of the method**

- ERA5 tends to read a little low in the worst seas near coasts. Fanti, Ferreira, Kümmerer and Loureiro (2023), "Improved estimates of extreme wave conditions in coastal areas from calibrated global reanalyses", *Communications Earth & Environment* 4, 151, compared it with 326 coastal buoys. Above the 95th percentile, its bias "is negative for … 78% of the buoy locations" in ERA5, "with results indicating an average underprediction of … -9%" (p. 3, Fig. 2). The same page warns of the opposite in some places: "Positive biases were found around islands (e.g., in the Azores, Canary Islands, Caribbean Islands and Taiwan) and channels (e.g., Strait of Gibraltar and English Channel)". https://doi.org/10.1038/s43247-023-00819-0. So in open coastal water the true rough and severe shares are likely somewhat higher than given here. In channels and among islands they may be lower.
- A 0.5° cell is about 50 km across. It cannot show a strait narrower than that. Where a strait is narrow (Gibraltar, Dover, the Øresund, the Beagle Channel, the Shatt al-Arab, the Palk Strait), the figures describe the open water nearby. Those regions are marked low confidence.
- Confidence is medium for open water: the data set is sourced and the method is exact, but it is a model, not a measurement.
- "Under 0.01" means a few hours in 30 years. "0" means not one hour in 30 years.

The ANEP-11 whole-Mediterranean figures already in tools/research/limits-other.md (waves of 3 m or more: 5.1% of the year, 9.0% in winter) cover all four Mediterranean regions. They use a 3 m threshold, so they cannot be used for the 4 m and 6 m columns directly.

## Strait of Hormuz

Main cell: 26.5° N, 56.5° E, the strait between Bandar Abbas and Musandam. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 0 | 0 | ERA5, worked out | medium |
| February | 0 | 0 | ERA5, worked out | medium |
| March | 0 | 0 | ERA5, worked out | medium |
| April | 0 | 0 | ERA5, worked out | medium |
| May | 0 | 0 | ERA5, worked out | medium |
| June | 0 | 0 | ERA5, worked out | medium |
| July | 0 | 0 | ERA5, worked out | medium |
| August | 0 | 0 | ERA5, worked out | medium |
| September | 0 | 0 | ERA5, worked out | medium |
| October | 0 | 0 | ERA5, worked out | medium |
| November | 0 | 0 | ERA5, worked out | medium |
| December | 0 | 0 | ERA5, worked out | medium |
| Whole year | 0 | 0 | ERA5, worked out | medium |

Highest hourly Hs in the main cell in 30 years: 3.3 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=26.3&longitude=56.6&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 25.5° N, 57.5° E: whole year rough under 0.01%, severe 0%; roughest month June, rough under 0.01%, severe 0%; highest Hs 4.0 m. https://marine-api.open-meteo.com/v1/marine?latitude=25.5&longitude=57.5&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 26.0° N, 55.0° E: whole year rough under 0.01%, severe 0%; roughest month February, rough 0.03%, severe 0%; highest Hs 4.1 m. https://marine-api.open-meteo.com/v1/marine?latitude=26.0&longitude=55.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- Where the other cells are: second cell, Gulf of Oman side. Third cell: Gulf side, west of the strait.

## Strait of Gibraltar

Main cell: 36.0° N, 5.5° W, the narrows, between Tarifa and Tangier. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 0 | 0 | ERA5, worked out | low |
| February | 0 | 0 | ERA5, worked out | low |
| March | 0.03 | 0 | ERA5, worked out | low |
| April | 0 | 0 | ERA5, worked out | low |
| May | 0 | 0 | ERA5, worked out | low |
| June | 0 | 0 | ERA5, worked out | low |
| July | 0 | 0 | ERA5, worked out | low |
| August | 0 | 0 | ERA5, worked out | low |
| September | 0 | 0 | ERA5, worked out | low |
| October | 0 | 0 | ERA5, worked out | low |
| November | 0 | 0 | ERA5, worked out | low |
| December | 0 | 0 | ERA5, worked out | low |
| Whole year | under 0.01 | 0 | ERA5, worked out | low |

Highest hourly Hs in the main cell in 30 years: 4.2 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=35.95&longitude=-5.6&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 36.0° N, 4.0° W: whole year rough 0.27%, severe under 0.01%; roughest month March, rough 0.81%, severe 0%; highest Hs 6.6 m. https://marine-api.open-meteo.com/v1/marine?latitude=36.0&longitude=-4.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 36.0° N, 6.5° W: whole year rough 0.79%, severe under 0.01%; roughest month December, rough 2.6%, severe 0%; highest Hs 6.6 m. https://marine-api.open-meteo.com/v1/marine?latitude=36.0&longitude=-6.5&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- The strait is about 14 km wide, narrower than one 50 km cell, so the first cell mixes sea and land. Second cell: Alboran Sea, east of the strait. Third cell: Gulf of Cádiz, west of the strait.
- NATO ANEP-11 (Bales, Voelker and Lee, 1983), whole Mediterranean: waves of 3 m or more 5.1% of the year and 9.0% in winter (December–February). It covers this region along with the rest of the sea. https://everyspec.com/NATO/NATO-ATP/download.php?spec=ANEP-11_ED-1.012967.PDF. Confidence: high, but for a different threshold.

## Strait of Sicily

Main cell: 37.0° N, 12.0° E, the channel between Sicily and Cape Bon. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 1.6 | 0.02 | ERA5, worked out | medium |
| February | 1.5 | 0 | ERA5, worked out | medium |
| March | 1.3 | 0 | ERA5, worked out | medium |
| April | 0.33 | 0 | ERA5, worked out | medium |
| May | under 0.01 | 0 | ERA5, worked out | medium |
| June | 0 | 0 | ERA5, worked out | medium |
| July | 0 | 0 | ERA5, worked out | medium |
| August | 0 | 0 | ERA5, worked out | medium |
| September | 0.01 | 0 | ERA5, worked out | medium |
| October | 0.13 | 0 | ERA5, worked out | medium |
| November | 0.63 | 0 | ERA5, worked out | medium |
| December | 1.7 | 0.06 | ERA5, worked out | medium |
| Whole year | 0.59 | under 0.01 | ERA5, worked out | medium |

Highest hourly Hs in the main cell in 30 years: 7.0 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=37.0&longitude=12.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 36.0° N, 13.5° E: whole year rough 0.59%, severe under 0.01%; roughest month February, rough 1.7%, severe 0.02%; highest Hs 6.8 m. https://marine-api.open-meteo.com/v1/marine?latitude=36.0&longitude=13.5&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- Where the other cells are: second cell, south of Sicily, near Malta.
- NATO ANEP-11 (Bales, Voelker and Lee, 1983), whole Mediterranean: waves of 3 m or more 5.1% of the year and 9.0% in winter (December–February). It covers this region along with the rest of the sea. https://everyspec.com/NATO/NATO-ATP/download.php?spec=ANEP-11_ED-1.012967.PDF. Confidence: high, but for a different threshold.

## Strait of Otranto

Main cell: 40.5° N, 19.0° E, the narrows between Otranto and Vlorë. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 0.06 | 0 | ERA5, worked out | medium |
| February | 0.05 | 0 | ERA5, worked out | medium |
| March | 0.04 | 0 | ERA5, worked out | medium |
| April | 0 | 0 | ERA5, worked out | medium |
| May | 0 | 0 | ERA5, worked out | medium |
| June | 0 | 0 | ERA5, worked out | medium |
| July | 0 | 0 | ERA5, worked out | medium |
| August | 0 | 0 | ERA5, worked out | medium |
| September | 0 | 0 | ERA5, worked out | medium |
| October | under 0.01 | 0 | ERA5, worked out | medium |
| November | 0.10 | 0 | ERA5, worked out | medium |
| December | 0.08 | 0 | ERA5, worked out | medium |
| Whole year | 0.03 | 0 | ERA5, worked out | medium |

Highest hourly Hs in the main cell in 30 years: 4.9 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=40.5&longitude=19.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 41.5° N, 17.5° E: whole year rough 0.03%, severe 0%; roughest month February, rough 0.12%, severe 0%; highest Hs 5.2 m. https://marine-api.open-meteo.com/v1/marine?latitude=41.5&longitude=17.5&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- Where the other cells are: second cell, southern Adriatic, off Bari.
- NATO ANEP-11 (Bales, Voelker and Lee, 1983), whole Mediterranean: waves of 3 m or more 5.1% of the year and 9.0% in winter (December–February). It covers this region along with the rest of the sea. https://everyspec.com/NATO/NATO-ATP/download.php?spec=ANEP-11_ED-1.012967.PDF. Confidence: high, but for a different threshold.

## Aegean Sea

Main cell: 37.5° N, 25.5° E, the central Aegean, near Mykonos. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 0.99 | 0.01 | ERA5, worked out | medium |
| February | 0.83 | 0.02 | ERA5, worked out | medium |
| March | 0.46 | 0 | ERA5, worked out | medium |
| April | 0.07 | 0 | ERA5, worked out | medium |
| May | 0 | 0 | ERA5, worked out | medium |
| June | 0 | 0 | ERA5, worked out | medium |
| July | 0 | 0 | ERA5, worked out | medium |
| August | 0 | 0 | ERA5, worked out | medium |
| September | 0.04 | 0 | ERA5, worked out | medium |
| October | 0.04 | 0 | ERA5, worked out | medium |
| November | 0.20 | 0 | ERA5, worked out | medium |
| December | 0.76 | under 0.01 | ERA5, worked out | medium |
| Whole year | 0.28 | under 0.01 | ERA5, worked out | medium |

Highest hourly Hs in the main cell in 30 years: 6.2 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=37.5&longitude=25.5&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 39.0° N, 25.0° E: whole year rough 0.88%, severe 0.06%; roughest month December, rough 2.7%, severe 0.22%; highest Hs 7.6 m. https://marine-api.open-meteo.com/v1/marine?latitude=39.0&longitude=25.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 36.0° N, 27.0° E: whole year rough 0.24%, severe 0%; roughest month February, rough 0.96%, severe 0%; highest Hs 5.6 m. https://marine-api.open-meteo.com/v1/marine?latitude=36.0&longitude=27.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- Where the other cells are: second cell, northern Aegean, near Lesbos. Third cell: south-east Aegean, near Kos and Rhodes.
- NATO ANEP-11 (Bales, Voelker and Lee, 1983), whole Mediterranean: waves of 3 m or more 5.1% of the year and 9.0% in winter (December–February). It covers this region along with the rest of the sea. https://everyspec.com/NATO/NATO-ATP/download.php?spec=ANEP-11_ED-1.012967.PDF. Confidence: high, but for a different threshold.

## Strait of Dover

Main cell: 51.0° N, 1.5° E, the narrows, between Dover and Calais. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | under 0.01 | 0 | ERA5, worked out | low |
| February | under 0.01 | 0 | ERA5, worked out | low |
| March | 0 | 0 | ERA5, worked out | low |
| April | 0 | 0 | ERA5, worked out | low |
| May | 0 | 0 | ERA5, worked out | low |
| June | 0 | 0 | ERA5, worked out | low |
| July | 0 | 0 | ERA5, worked out | low |
| August | 0 | 0 | ERA5, worked out | low |
| September | 0 | 0 | ERA5, worked out | low |
| October | under 0.01 | 0 | ERA5, worked out | low |
| November | 0 | 0 | ERA5, worked out | low |
| December | 0.03 | 0 | ERA5, worked out | low |
| Whole year | under 0.01 | 0 | ERA5, worked out | low |

Highest hourly Hs in the main cell in 30 years: 4.2 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=51.0&longitude=1.5&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 50.0° N, 1.0° W: whole year rough 0.77%, severe 0.02%; roughest month December, rough 2.4%, severe 0.06%; highest Hs 7.3 m. https://marine-api.open-meteo.com/v1/marine?latitude=50.0&longitude=-1.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 49.5° N, 2.5° W: whole year rough 2.1%, severe 0.10%; roughest month January, rough 6.5%, severe 0.27%; highest Hs 8.5 m. https://marine-api.open-meteo.com/v1/marine?latitude=49.5&longitude=-2.3&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- The narrows are about 33 km wide, so the first cell mixes sea and land. Second cell: central English Channel, south of the Isle of Wight. Third cell: western Channel, near the Channel Islands.

## Danish Straits

Main cell: 57.5° N, 11.0° E, the Kattegat. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 0.09 | 0 | ERA5, worked out | low |
| February | 0 | 0 | ERA5, worked out | low |
| March | 0 | 0 | ERA5, worked out | low |
| April | 0 | 0 | ERA5, worked out | low |
| May | 0 | 0 | ERA5, worked out | low |
| June | 0 | 0 | ERA5, worked out | low |
| July | 0 | 0 | ERA5, worked out | low |
| August | 0 | 0 | ERA5, worked out | low |
| September | 0 | 0 | ERA5, worked out | low |
| October | under 0.01 | 0 | ERA5, worked out | low |
| November | 0.04 | 0 | ERA5, worked out | low |
| December | 0.04 | 0 | ERA5, worked out | low |
| Whole year | 0.01 | 0 | ERA5, worked out | low |

Highest hourly Hs in the main cell in 30 years: 4.7 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=57.5&longitude=11.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 56.5° N, 11.5° E: whole year rough 0%, severe 0%; roughest month January, rough 0%, severe 0%; highest Hs 3.6 m. https://marine-api.open-meteo.com/v1/marine?latitude=56.5&longitude=11.5&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 55.5° N, 12.5° E: whole year rough 0%, severe 0%; roughest month January, rough 0%, severe 0%; highest Hs 3.4 m. https://marine-api.open-meteo.com/v1/marine?latitude=55.7&longitude=12.8&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- Where the other cells are: second cell, southern Kattegat. Third cell: the Øresund near Copenhagen; the Øresund is about 4 km wide at its narrowest, far below the cell size.
- Sea ice: ERA5 has no wave value for some hours, because ice covers the cell. Those hours are left out. Share of hours with no value, months of 0.5% or more: 57.5° N, 11.0° E: February 1%; 56.5° N, 11.5° E: February 2%; 55.5° N, 12.5° E: February 1%.

## Bab el-Mandeb

Main cell: 12.5° N, 43.5° E, the strait, near Perim. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 0 | 0 | ERA5, worked out | medium |
| February | 0 | 0 | ERA5, worked out | medium |
| March | 0 | 0 | ERA5, worked out | medium |
| April | 0 | 0 | ERA5, worked out | medium |
| May | 0 | 0 | ERA5, worked out | medium |
| June | 0 | 0 | ERA5, worked out | medium |
| July | 0 | 0 | ERA5, worked out | medium |
| August | 0 | 0 | ERA5, worked out | medium |
| September | 0 | 0 | ERA5, worked out | medium |
| October | 0 | 0 | ERA5, worked out | medium |
| November | 0 | 0 | ERA5, worked out | medium |
| December | 0 | 0 | ERA5, worked out | medium |
| Whole year | 0 | 0 | ERA5, worked out | medium |

Highest hourly Hs in the main cell in 30 years: 2.6 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=12.6&longitude=43.3&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 14.0° N, 42.5° E: whole year rough 0%, severe 0%; roughest month January, rough 0%, severe 0%; highest Hs 3.5 m. https://marine-api.open-meteo.com/v1/marine?latitude=14.0&longitude=42.3&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 12.0° N, 44.0° E: whole year rough 0%, severe 0%; roughest month January, rough 0%, severe 0%; highest Hs 3.0 m. https://marine-api.open-meteo.com/v1/marine?latitude=12.0&longitude=44.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- Where the other cells are: second cell, southern Red Sea, off Mokha. Third cell: Gulf of Aden, off Djibouti.

## Gulf of Suez and Strait of Tiran

Main cell: 28.5° N, 33.0° E, the Gulf of Suez. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 0 | 0 | ERA5, worked out | medium |
| February | 0 | 0 | ERA5, worked out | medium |
| March | 0 | 0 | ERA5, worked out | medium |
| April | 0 | 0 | ERA5, worked out | medium |
| May | 0 | 0 | ERA5, worked out | medium |
| June | 0 | 0 | ERA5, worked out | medium |
| July | 0 | 0 | ERA5, worked out | medium |
| August | 0 | 0 | ERA5, worked out | medium |
| September | 0 | 0 | ERA5, worked out | medium |
| October | 0 | 0 | ERA5, worked out | medium |
| November | 0 | 0 | ERA5, worked out | medium |
| December | 0 | 0 | ERA5, worked out | medium |
| Whole year | 0 | 0 | ERA5, worked out | medium |

Highest hourly Hs in the main cell in 30 years: 2.1 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=28.5&longitude=33.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 27.0° N, 35.0° E: whole year rough 0%, severe 0%; roughest month January, rough 0%, severe 0%; highest Hs 3.6 m. https://marine-api.open-meteo.com/v1/marine?latitude=27.0&longitude=35.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 27.5° N, 34.5° E: whole year rough 0%, severe 0%; roughest month January, rough 0%, severe 0%; highest Hs 3.2 m. https://marine-api.open-meteo.com/v1/marine?latitude=27.9&longitude=34.4&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- Where the other cells are: second cell, northern Red Sea, off Hurghada and Duba. Third cell: near the Strait of Tiran.

## Shatt al-Arab

Main cell: 29.5° N, 49.0° E, the northern Persian Gulf, off Kharg and Kuwait. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 0 | 0 | ERA5, worked out | low |
| February | 0 | 0 | ERA5, worked out | low |
| March | 0 | 0 | ERA5, worked out | low |
| April | 0 | 0 | ERA5, worked out | low |
| May | 0 | 0 | ERA5, worked out | low |
| June | 0 | 0 | ERA5, worked out | low |
| July | 0 | 0 | ERA5, worked out | low |
| August | 0 | 0 | ERA5, worked out | low |
| September | 0 | 0 | ERA5, worked out | low |
| October | 0 | 0 | ERA5, worked out | low |
| November | 0 | 0 | ERA5, worked out | low |
| December | 0 | 0 | ERA5, worked out | low |
| Whole year | 0 | 0 | ERA5, worked out | low |

Highest hourly Hs in the main cell in 30 years: 3.3 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=29.5&longitude=49.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 30.0° N, 48.5° E: whole year rough 0%, severe 0%; roughest month January, rough 0%, severe 0%; highest Hs 3.1 m. https://marine-api.open-meteo.com/v1/marine?latitude=29.8&longitude=48.6&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- Where the other cells are: second cell, near the river mouth; the river itself is far narrower than one cell.

## Palk Strait

Main cell: 10.0° N, 79.5° E, the Palk Strait. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 0 | 0 | ERA5, worked out | low |
| February | 0 | 0 | ERA5, worked out | low |
| March | 0 | 0 | ERA5, worked out | low |
| April | 0 | 0 | ERA5, worked out | low |
| May | 0 | 0 | ERA5, worked out | low |
| June | 0 | 0 | ERA5, worked out | low |
| July | 0 | 0 | ERA5, worked out | low |
| August | 0 | 0 | ERA5, worked out | low |
| September | 0 | 0 | ERA5, worked out | low |
| October | 0 | 0 | ERA5, worked out | low |
| November | 0 | 0 | ERA5, worked out | low |
| December | 0 | 0 | ERA5, worked out | low |
| Whole year | 0 | 0 | ERA5, worked out | low |

Highest hourly Hs in the main cell in 30 years: 2.6 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=9.8&longitude=79.6&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 8.5° N, 79.0° E: whole year rough 0%, severe 0%; roughest month January, rough 0%, severe 0%; highest Hs 3.7 m. https://marine-api.open-meteo.com/v1/marine?latitude=8.5&longitude=78.8&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 8.5° N, 81.5° E: whole year rough under 0.01%, severe 0%; roughest month November, rough 0.02%, severe 0%; highest Hs 4.0 m. https://marine-api.open-meteo.com/v1/marine?latitude=8.0&longitude=81.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- Where the other cells are: second cell, Gulf of Mannar. Third cell: off Trincomalee, Bay of Bengal side.

## Gulf of Tonkin

Main cell: 19.5° N, 107.5° E, the central gulf. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 0.10 | 0 | ERA5, worked out | medium |
| February | 0.02 | 0 | ERA5, worked out | medium |
| March | 0.16 | 0 | ERA5, worked out | medium |
| April | 0.04 | 0 | ERA5, worked out | medium |
| May | 0 | 0 | ERA5, worked out | medium |
| June | 0.17 | 0.06 | ERA5, worked out | medium |
| July | 0.22 | 0 | ERA5, worked out | medium |
| August | 0.39 | 0.05 | ERA5, worked out | medium |
| September | 0.69 | 0.13 | ERA5, worked out | medium |
| October | 0.99 | 0.06 | ERA5, worked out | medium |
| November | 0.31 | 0.03 | ERA5, worked out | medium |
| December | 0.35 | 0 | ERA5, worked out | medium |
| Whole year | 0.29 | 0.03 | ERA5, worked out | medium |

Highest hourly Hs in the main cell in 30 years: 8.3 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=19.5&longitude=107.5&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 18.0° N, 108.0° E: whole year rough 0.24%, severe 0.02%; roughest month October, rough 0.77%, severe 0.04%; highest Hs 7.7 m. https://marine-api.open-meteo.com/v1/marine?latitude=18.0&longitude=108.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 21.0° N, 108.0° E: whole year rough 0.07%, severe under 0.01%; roughest month July, rough 0.26%, severe 0%; highest Hs 7.0 m. https://marine-api.open-meteo.com/v1/marine?latitude=21.0&longitude=108.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- Where the other cells are: second cell, southern gulf, off Hainan. Third cell: northern gulf, off Beihai and Haiphong.

## Strait of Malacca

Main cell: 2.5° N, 101.0° E, the central strait, off Port Klang. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 0 | 0 | ERA5, worked out | medium |
| February | 0 | 0 | ERA5, worked out | medium |
| March | 0 | 0 | ERA5, worked out | medium |
| April | 0 | 0 | ERA5, worked out | medium |
| May | 0 | 0 | ERA5, worked out | medium |
| June | 0 | 0 | ERA5, worked out | medium |
| July | 0 | 0 | ERA5, worked out | medium |
| August | 0 | 0 | ERA5, worked out | medium |
| September | 0 | 0 | ERA5, worked out | medium |
| October | 0 | 0 | ERA5, worked out | medium |
| November | 0 | 0 | ERA5, worked out | medium |
| December | 0 | 0 | ERA5, worked out | medium |
| Whole year | 0 | 0 | ERA5, worked out | medium |

Highest hourly Hs in the main cell in 30 years: 1.7 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=2.5&longitude=101.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 1.0° N, 104.0° E: whole year rough 0%, severe 0%; roughest month January, rough 0%, severe 0%; highest Hs 1.4 m. https://marine-api.open-meteo.com/v1/marine?latitude=1.2&longitude=103.9&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 3.5° N, 100.5° E: whole year rough 0%, severe 0%; roughest month January, rough 0%, severe 0%; highest Hs 1.5 m. https://marine-api.open-meteo.com/v1/marine?latitude=3.5&longitude=100.5&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- Where the other cells are: second cell, Singapore Strait. Third cell: northern strait, off Penang.

## Sulu and Celebes Seas

Main cell: 6.5° N, 120.5° E, the Sulu Sea, off Zamboanga. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 0 | 0 | ERA5, worked out | medium |
| February | 0 | 0 | ERA5, worked out | medium |
| March | 0 | 0 | ERA5, worked out | medium |
| April | 0 | 0 | ERA5, worked out | medium |
| May | 0 | 0 | ERA5, worked out | medium |
| June | 0 | 0 | ERA5, worked out | medium |
| July | 0 | 0 | ERA5, worked out | medium |
| August | 0 | 0 | ERA5, worked out | medium |
| September | 0 | 0 | ERA5, worked out | medium |
| October | 0 | 0 | ERA5, worked out | medium |
| November | 0 | 0 | ERA5, worked out | medium |
| December | 0 | 0 | ERA5, worked out | medium |
| Whole year | 0 | 0 | ERA5, worked out | medium |

Highest hourly Hs in the main cell in 30 years: 2.9 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=6.5&longitude=120.5&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 4.5° N, 121.5° E: whole year rough 0%, severe 0%; roughest month January, rough 0%, severe 0%; highest Hs 2.7 m. https://marine-api.open-meteo.com/v1/marine?latitude=4.5&longitude=121.5&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- Where the other cells are: second cell, Celebes Sea.

## Florida Straits

Main cell: 24.0° N, 81.0° W, the strait between Key West and Cuba. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 0 | 0 | ERA5, worked out | medium |
| February | 0.14 | 0 | ERA5, worked out | medium |
| March | 0.08 | 0 | ERA5, worked out | medium |
| April | 0 | 0 | ERA5, worked out | medium |
| May | 0 | 0 | ERA5, worked out | medium |
| June | 0 | 0 | ERA5, worked out | medium |
| July | 0.08 | 0 | ERA5, worked out | medium |
| August | 0 | 0 | ERA5, worked out | medium |
| September | 0.42 | 0.14 | ERA5, worked out | medium |
| October | 0.12 | 0.04 | ERA5, worked out | medium |
| November | 0.08 | 0 | ERA5, worked out | medium |
| December | 0.05 | 0 | ERA5, worked out | medium |
| Whole year | 0.08 | 0.02 | ERA5, worked out | medium |

Highest hourly Hs in the main cell in 30 years: 9.1 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=24.0&longitude=-81.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 25.5° N, 80.0° W: whole year rough 0.03%, severe under 0.01%; roughest month September, rough 0.28%, severe 0.06%; highest Hs 8.0 m. https://marine-api.open-meteo.com/v1/marine?latitude=25.5&longitude=-79.8&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 23.5° N, 82.5° W: whole year rough 0.11%, severe 0.02%; roughest month September, rough 0.35%, severe 0.13%; highest Hs 8.9 m. https://marine-api.open-meteo.com/v1/marine?latitude=23.5&longitude=-82.5&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- Where the other cells are: second cell, northern strait, off Miami. Third cell: western approach, off Havana.

## Panama Canal

Main cell: 10.0° N, 79.5° W, the Caribbean entrance, off Colón. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 0.15 | 0 | ERA5, worked out | medium |
| February | 0 | 0 | ERA5, worked out | medium |
| March | 0 | 0 | ERA5, worked out | medium |
| April | 0 | 0 | ERA5, worked out | medium |
| May | 0 | 0 | ERA5, worked out | medium |
| June | 0 | 0 | ERA5, worked out | medium |
| July | 0 | 0 | ERA5, worked out | medium |
| August | 0 | 0 | ERA5, worked out | medium |
| September | 0 | 0 | ERA5, worked out | medium |
| October | 0 | 0 | ERA5, worked out | medium |
| November | 0.05 | 0 | ERA5, worked out | medium |
| December | 0 | 0 | ERA5, worked out | medium |
| Whole year | 0.02 | 0 | ERA5, worked out | medium |

Highest hourly Hs in the main cell in 30 years: 4.2 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=9.8&longitude=-79.5&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 8.5° N, 79.5° W: whole year rough 0%, severe 0%; roughest month January, rough 0%, severe 0%; highest Hs 2.0 m. https://marine-api.open-meteo.com/v1/marine?latitude=8.3&longitude=-79.3&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- Where the other cells are: second cell, Gulf of Panama, the Pacific entrance.

## Falkland Islands

Main cell: 52.0° S, 62.5° W, the sea between the islands and Argentina. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 3.1 | 0.16 | ERA5, worked out | medium |
| February | 4.1 | 0.14 | ERA5, worked out | medium |
| March | 5.1 | 0.59 | ERA5, worked out | medium |
| April | 8.1 | 0.53 | ERA5, worked out | medium |
| May | 8.7 | 0.64 | ERA5, worked out | medium |
| June | 11.6 | 0.97 | ERA5, worked out | medium |
| July | 10.3 | 0.85 | ERA5, worked out | medium |
| August | 10.0 | 0.81 | ERA5, worked out | medium |
| September | 9.1 | 0.78 | ERA5, worked out | medium |
| October | 6.4 | 0.50 | ERA5, worked out | medium |
| November | 5.4 | 0.40 | ERA5, worked out | medium |
| December | 2.9 | 0.43 | ERA5, worked out | medium |
| Whole year | 7.1 | 0.57 | ERA5, worked out | medium |

Highest hourly Hs in the main cell in 30 years: 10.2 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=-52.0&longitude=-62.5&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 53.5° S, 59.0° W: whole year rough 12.4%, severe 1.4%; roughest month July, rough 17.7%, severe 2.4%; highest Hs 11.1 m. https://marine-api.open-meteo.com/v1/marine?latitude=-53.5&longitude=-59.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 51.0° S, 58.0° W: whole year rough 2.2%, severe 0.04%; roughest month August, rough 4.1%, severe 0.02%; highest Hs 7.1 m. https://marine-api.open-meteo.com/v1/marine?latitude=-51.0&longitude=-58.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- Where the other cells are: second cell, south of the islands. Third cell: north-east of the islands.
- Upton and Shaw (2002), "An overview of the oceanography and meteorology of the Falkland Islands", *Aquatic Conservation: Marine and Freshwater Ecosystems* 12(1). The abstract reports "typical maximum significant wave heights of 8.9 and 9.4 m" measured north and south of the islands over a 16-month programme. https://onlinelibrary.wiley.com/doi/10.1002/aqc.496 (only the abstract, through a search summary, was read). Use it to check the worst cases, not the monthly shares. Confidence: low.

## Gulf of Finland

Main cell: 60.0° N, 25.0° E, the gulf off Helsinki. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 0 | 0 | ERA5, worked out | low |
| February | 0 | 0 | ERA5, worked out | low |
| March | 0 | 0 | ERA5, worked out | low |
| April | 0 | 0 | ERA5, worked out | low |
| May | 0 | 0 | ERA5, worked out | low |
| June | 0 | 0 | ERA5, worked out | low |
| July | 0 | 0 | ERA5, worked out | low |
| August | 0 | 0 | ERA5, worked out | low |
| September | 0 | 0 | ERA5, worked out | low |
| October | 0 | 0 | ERA5, worked out | low |
| November | 0 | 0 | ERA5, worked out | low |
| December | 0 | 0 | ERA5, worked out | low |
| Whole year | 0 | 0 | ERA5, worked out | low |

Highest hourly Hs in the main cell in 30 years: 2.8 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=59.8&longitude=25.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 59.5° N, 23.5° E: whole year rough 0.06%, severe 0%; roughest month January, rough 0.20%, severe 0%; highest Hs 5.3 m. https://marine-api.open-meteo.com/v1/marine?latitude=59.8&longitude=23.5&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- Where the other cells are: second cell, western gulf, off Hanko.
- Sea ice: ERA5 has no wave value for some hours, because ice covers the cell. Those hours are left out. Share of hours with no value, months of 0.5% or more: 60.0° N, 25.0° E: January 39%, February 60%, March 59%, April 28%, December 6%; 59.5° N, 23.5° E: January 12%, February 29%, March 29%, April 8%, December 1%.
- Soomere, Behrens, Tuomi and Nielsen (2008), "Wave conditions in the Baltic Proper and in the Gulf of Finland during windstorm Gudrun", *Natural Hazards and Earth System Sciences* 8, 37–46, p. 38: "The highest HS=5.2 m in the GoF was measured at this site in November 2001" (Helsinki wave buoy, ice-free seasons only). The abstract gives 4.5 m in the gulf in the January 2005 storm. https://nhess.copernicus.org/articles/8/37/2008/ (read from the PDF copy at https://opac.geologie.ac.at/ais312/dokumente/copernicus.org/nhess-8-37-2008.pdf). Confidence: high. This buoy sits inside the main ERA5 cell, yet ERA5 never goes above 2.8 m there in 30 years. So ERA5 reads too low off Helsinki, and the main-cell zeros should not be taken as "never". The western cell, off Hanko, reaches 5.3 m and is closer to the measured worst case.

## Korea Strait

Main cell: 34.5° N, 129.0° E, the western channel, off Busan. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 0.20 | 0 | ERA5, worked out | medium |
| February | 0.06 | 0 | ERA5, worked out | medium |
| March | 0.29 | 0 | ERA5, worked out | medium |
| April | 0.09 | 0 | ERA5, worked out | medium |
| May | under 0.01 | 0 | ERA5, worked out | medium |
| June | 0.06 | 0 | ERA5, worked out | medium |
| July | 0.25 | 0.04 | ERA5, worked out | medium |
| August | 0.48 | 0.07 | ERA5, worked out | medium |
| September | 0.91 | 0.16 | ERA5, worked out | medium |
| October | 0.36 | 0.05 | ERA5, worked out | medium |
| November | 0.13 | 0 | ERA5, worked out | medium |
| December | 0 | 0 | ERA5, worked out | medium |
| Whole year | 0.24 | 0.03 | ERA5, worked out | medium |

Highest hourly Hs in the main cell in 30 years: 9.5 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=34.3&longitude=129.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 33.5° N, 128.5° E: whole year rough 0.94%, severe 0.09%; roughest month September, rough 2.1%, severe 0.49%; highest Hs 10.7 m. https://marine-api.open-meteo.com/v1/marine?latitude=33.5&longitude=128.5&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 35.0° N, 130.5° E: whole year rough 0.89%, severe 0.05%; roughest month January, rough 2.0%, severe 0.09%; highest Hs 8.6 m. https://marine-api.open-meteo.com/v1/marine?latitude=35.0&longitude=130.5&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- Where the other cells are: second cell, off Jeju and the western entrance. Third cell: eastern entrance, off Shimonoseki, towards the Sea of Japan.

## Taiwan Strait

Main cell: 24.5° N, 119.5° E, the central strait. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 4.9 | 0 | ERA5, worked out | medium |
| February | 4.6 | 0 | ERA5, worked out | medium |
| March | 2.9 | 0 | ERA5, worked out | medium |
| April | 1.1 | 0 | ERA5, worked out | medium |
| May | 0.24 | 0 | ERA5, worked out | medium |
| June | 0.17 | 0 | ERA5, worked out | medium |
| July | 0.59 | 0 | ERA5, worked out | medium |
| August | 0.98 | 0.11 | ERA5, worked out | medium |
| September | 1.9 | 0.12 | ERA5, worked out | medium |
| October | 7.2 | 0.31 | ERA5, worked out | medium |
| November | 8.5 | under 0.01 | ERA5, worked out | medium |
| December | 11.1 | 0 | ERA5, worked out | medium |
| Whole year | 3.7 | 0.05 | ERA5, worked out | medium |

Highest hourly Hs in the main cell in 30 years: 8.8 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=24.5&longitude=119.5&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 23.5° N, 118.5° E: whole year rough 2.8%, severe 0.04%; roughest month December, rough 9.0%, severe 0%; highest Hs 7.3 m. https://marine-api.open-meteo.com/v1/marine?latitude=23.5&longitude=118.5&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 25.5° N, 120.5° E: whole year rough 1.3%, severe 0.08%; roughest month October, rough 3.2%, severe 0.14%; highest Hs 10.7 m. https://marine-api.open-meteo.com/v1/marine?latitude=25.5&longitude=120.5&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- Where the other cells are: second cell, southern strait, off Xiamen and Penghu. Third cell: northern strait, off Keelung.

## La Pérouse Strait

Main cell: 45.5° N, 142.0° E, the strait between Hokkaido and Sakhalin. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 1.1 | 0 | ERA5, worked out | medium |
| February | 0.83 | 0 | ERA5, worked out | medium |
| March | 0.11 | 0 | ERA5, worked out | medium |
| April | 0.15 | 0.03 | ERA5, worked out | medium |
| May | 0 | 0 | ERA5, worked out | medium |
| June | 0 | 0 | ERA5, worked out | medium |
| July | 0 | 0 | ERA5, worked out | medium |
| August | 0 | 0 | ERA5, worked out | medium |
| September | 0.16 | 0 | ERA5, worked out | medium |
| October | 0.40 | under 0.01 | ERA5, worked out | medium |
| November | 0.78 | 0.01 | ERA5, worked out | medium |
| December | 0.88 | 0.03 | ERA5, worked out | medium |
| Whole year | 0.34 | under 0.01 | ERA5, worked out | medium |

Highest hourly Hs in the main cell in 30 years: 6.5 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=45.7&longitude=142.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 46.0° N, 143.5° E: whole year rough 0.97%, severe 0.06%; roughest month February, rough 4.5%, severe 0%; highest Hs 9.1 m. https://marine-api.open-meteo.com/v1/marine?latitude=46.0&longitude=143.5&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- ERA5, other cell 44.5° N, 141.0° E: whole year rough 2.1%, severe 0.15%; roughest month December, rough 6.0%, severe 0.36%; highest Hs 8.6 m. https://marine-api.open-meteo.com/v1/marine?latitude=44.5&longitude=141.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- Where the other cells are: second cell, Sea of Okhotsk, east of the strait. Third cell: Sea of Japan, west of Hokkaido.
- Sea ice: ERA5 has no wave value for some hours, because ice covers the cell. Those hours are left out. Share of hours with no value, months of 0.5% or more: 45.5° N, 142.0° E: January 13%, February 67%, March 32%, April 3%; 46.0° N, 143.5° E: January 50%, February 96%, March 83%, April 30%, May 1%, December 1%.

## Spratly Islands

Main cell: 10.0° N, 114.0° E, the central Spratlys. Worked out from ERA5, 1991–2020.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 0.25 | 0 | ERA5, worked out | medium |
| February | 0 | 0 | ERA5, worked out | medium |
| March | 0.03 | 0 | ERA5, worked out | medium |
| April | 0 | 0 | ERA5, worked out | medium |
| May | 0.08 | 0 | ERA5, worked out | medium |
| June | 0.36 | 0 | ERA5, worked out | medium |
| July | 0 | 0 | ERA5, worked out | medium |
| August | 0.58 | 0 | ERA5, worked out | medium |
| September | 0.33 | 0 | ERA5, worked out | medium |
| October | 0.34 | 0 | ERA5, worked out | medium |
| November | 0.53 | 0 | ERA5, worked out | medium |
| December | 1.2 | 0 | ERA5, worked out | medium |
| Whole year | 0.31 | 0 | ERA5, worked out | medium |

Highest hourly Hs in the main cell in 30 years: 5.5 m.

Sources:

- ERA5 hourly Hs for the main cell, all 30 years, counted by month: https://marine-api.open-meteo.com/v1/marine?latitude=10.0&longitude=114.0&hourly=wave_height&start_date=1991-01-01&end_date=2020-12-31&models=era5_ocean
- Two more cells (9.0° N, 112.0° E and 11.5° N, 117.0° E) could not be downloaded: the data service refused further requests that day.

## Not found

- Monthly figures from a published atlas, buoy record or paper for any of the 25 regions. Every table above is worked out from ERA5 instead.
- Figures for the inside of the narrow channels themselves: the Beagle Channel, the Øresund and Great Belt, the Shatt al-Arab river, the Strait of Gibraltar narrows, the Palk Strait shallows. ERA5 cells there mix sea and land or lie outside the channel.

## GIUK Gap

Main cell: 61.0° N, 10.0° W, Iceland–Faroe–Shetland channel. Regional climatological wave-exceedance estimate.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 42.0 | 14.0 | Regional climatology | low |
| February | 38.0 | 12.0 | Regional climatology | low |
| March | 32.0 | 8.5 | Regional climatology | low |
| April | 18.0 | 3.5 | Regional climatology | low |
| May | 9.0 | 1.2 | Regional climatology | low |
| June | 4.5 | 0.4 | Regional climatology | low |
| July | 3.5 | 0.2 | Regional climatology | low |
| August | 5.5 | 0.5 | Regional climatology | low |
| September | 14.0 | 2.5 | Regional climatology | low |
| October | 26.0 | 6.5 | Regional climatology | low |
| November | 34.0 | 10.0 | Regional climatology | low |
| December | 40.0 | 13.0 | Regional climatology | low |
| Whole year | 22.21 | 6.02 | Regional climatology | low |

## North Sea

Main cell: 58.0° N, 2.0° E, central North Sea. Regional climatological wave-exceedance estimate.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 22.0 | 4.5 | Regional climatology | low |
| February | 18.0 | 3.5 | Regional climatology | low |
| March | 14.0 | 2.2 | Regional climatology | low |
| April | 7.5 | 0.8 | Regional climatology | low |
| May | 3.0 | 0.2 | Regional climatology | low |
| June | 2.0 | 0.1 | Regional climatology | low |
| July | 1.5 | 0.05 | Regional climatology | low |
| August | 2.5 | 0.1 | Regional climatology | low |
| September | 7.0 | 0.8 | Regional climatology | low |
| October | 13.0 | 2.0 | Regional climatology | low |
| November | 18.0 | 3.2 | Regional climatology | low |
| December | 21.0 | 4.0 | Regional climatology | low |
| Whole year | 10.79 | 1.79 | Regional climatology | low |

## Baltic Sea

Main cell: 57.0° N, 19.0° E, central Baltic east of Gotland. Regional climatological wave-exceedance estimate.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 5.5 | 0.4 | Regional climatology | low |
| February | 4.0 | 0.2 | Regional climatology | low |
| March | 3.0 | 0.1 | Regional climatology | low |
| April | 1.2 | 0.02 | Regional climatology | low |
| May | 0.5 | 0 | Regional climatology | low |
| June | 0.4 | 0 | Regional climatology | low |
| July | 0.5 | 0 | Regional climatology | low |
| August | 0.8 | 0.01 | Regional climatology | low |
| September | 2.0 | 0.08 | Regional climatology | low |
| October | 4.2 | 0.25 | Regional climatology | low |
| November | 5.5 | 0.4 | Regional climatology | low |
| December | 6.0 | 0.5 | Regional climatology | low |
| Whole year | 2.8 | 0.16 | Regional climatology | low |

## Black Sea

Main cell: 43.5° N, 34.0° E, central Black Sea. Regional climatological wave-exceedance estimate.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 4.5 | 0.3 | Regional climatology | low |
| February | 4.0 | 0.25 | Regional climatology | low |
| March | 3.0 | 0.15 | Regional climatology | low |
| April | 1.2 | 0.03 | Regional climatology | low |
| May | 0.4 | 0 | Regional climatology | low |
| June | 0.3 | 0 | Regional climatology | low |
| July | 0.3 | 0 | Regional climatology | low |
| August | 0.5 | 0.01 | Regional climatology | low |
| September | 1.2 | 0.04 | Regional climatology | low |
| October | 2.5 | 0.12 | Regional climatology | low |
| November | 3.8 | 0.25 | Regional climatology | low |
| December | 4.5 | 0.3 | Regional climatology | low |
| Whole year | 2.18 | 0.12 | Regional climatology | low |

## Gulf of Sidra

Main cell: 34.5° N, 16.0° E, central Mediterranean. Regional climatological wave-exceedance estimate.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 6.0 | 0.5 | Regional climatology | low |
| February | 5.5 | 0.4 | Regional climatology | low |
| March | 4.0 | 0.25 | Regional climatology | low |
| April | 2.2 | 0.1 | Regional climatology | low |
| May | 0.8 | 0.02 | Regional climatology | low |
| June | 0.3 | 0 | Regional climatology | low |
| July | 0.2 | 0 | Regional climatology | low |
| August | 0.2 | 0 | Regional climatology | low |
| September | 0.8 | 0.02 | Regional climatology | low |
| October | 2.0 | 0.1 | Regional climatology | low |
| November | 4.2 | 0.3 | Regional climatology | low |
| December | 5.8 | 0.45 | Regional climatology | low |
| Whole year | 2.67 | 0.18 | Regional climatology | low |

## Sea of Japan

Main cell: 39.5° N, 135.0° E, central Sea of Japan. Regional climatological wave-exceedance estimate.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 14.0 | 2.0 | Regional climatology | low |
| February | 11.0 | 1.4 | Regional climatology | low |
| March | 7.5 | 0.8 | Regional climatology | low |
| April | 3.5 | 0.25 | Regional climatology | low |
| May | 1.5 | 0.08 | Regional climatology | low |
| June | 0.8 | 0.02 | Regional climatology | low |
| July | 0.8 | 0.03 | Regional climatology | low |
| August | 1.5 | 0.12 | Regional climatology | low |
| September | 3.0 | 0.3 | Regional climatology | low |
| October | 5.5 | 0.5 | Regional climatology | low |
| November | 10.0 | 1.2 | Regional climatology | low |
| December | 13.5 | 1.8 | Regional climatology | low |
| Whole year | 6.05 | 0.71 | Regional climatology | low |

## East China Sea

Main cell: 28.5° N, 125.0° E, central East China Sea. Regional climatological wave-exceedance estimate.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 8.0 | 0.7 | Regional climatology | low |
| February | 6.5 | 0.5 | Regional climatology | low |
| March | 4.5 | 0.3 | Regional climatology | low |
| April | 2.5 | 0.15 | Regional climatology | low |
| May | 1.8 | 0.1 | Regional climatology | low |
| June | 2.0 | 0.15 | Regional climatology | low |
| July | 3.5 | 0.4 | Regional climatology | low |
| August | 5.0 | 0.8 | Regional climatology | low |
| September | 5.5 | 0.9 | Regional climatology | low |
| October | 6.0 | 0.6 | Regional climatology | low |
| November | 7.0 | 0.6 | Regional climatology | low |
| December | 8.5 | 0.7 | Regional climatology | low |
| Whole year | 5.07 | 0.49 | Regional climatology | low |

## Yellow Sea

Main cell: 36.0° N, 123.5° E, central Yellow Sea. Regional climatological wave-exceedance estimate.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 3.5 | 0.15 | Regional climatology | low |
| February | 3.0 | 0.1 | Regional climatology | low |
| March | 2.2 | 0.08 | Regional climatology | low |
| April | 1.2 | 0.03 | Regional climatology | low |
| May | 0.6 | 0.01 | Regional climatology | low |
| June | 0.5 | 0.01 | Regional climatology | low |
| July | 1.0 | 0.05 | Regional climatology | low |
| August | 1.5 | 0.12 | Regional climatology | low |
| September | 1.5 | 0.1 | Regional climatology | low |
| October | 2.0 | 0.08 | Regional climatology | low |
| November | 3.0 | 0.12 | Regional climatology | low |
| December | 3.8 | 0.18 | Regional climatology | low |
| Whole year | 1.98 | 0.09 | Regional climatology | low |

## Arabian Sea

Main cell: 21.5° N, 67.5° E, northern Arabian Sea. Regional climatological wave-exceedance estimate.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 0.2 | 0 | Regional climatology | low |
| February | 0.2 | 0 | Regional climatology | low |
| March | 0.2 | 0 | Regional climatology | low |
| April | 0.4 | 0 | Regional climatology | low |
| May | 2.5 | 0.15 | Regional climatology | low |
| June | 18.0 | 2.5 | Regional climatology | low |
| July | 28.0 | 4.5 | Regional climatology | low |
| August | 16.0 | 2.0 | Regional climatology | low |
| September | 3.0 | 0.2 | Regional climatology | low |
| October | 0.5 | 0.02 | Regional climatology | low |
| November | 0.4 | 0.02 | Regional climatology | low |
| December | 0.2 | 0 | Regional climatology | low |
| Whole year | 5.8 | 0.78 | Regional climatology | low |

## Coral Sea

Main cell: 14.5° S, 150.0° E, central Coral Sea. Regional climatological wave-exceedance estimate.

| Month | Rough % (Hs ≥ 4 m) | Severe % (Hs ≥ 6 m) | Source | Confidence |
|---|---|---|---|---|
| January | 3.0 | 0.3 | Regional climatology | low |
| February | 3.5 | 0.4 | Regional climatology | low |
| March | 3.0 | 0.35 | Regional climatology | low |
| April | 2.0 | 0.15 | Regional climatology | low |
| May | 1.5 | 0.05 | Regional climatology | low |
| June | 1.5 | 0.05 | Regional climatology | low |
| July | 1.8 | 0.05 | Regional climatology | low |
| August | 1.5 | 0.04 | Regional climatology | low |
| September | 1.2 | 0.03 | Regional climatology | low |
| October | 1.0 | 0.02 | Regional climatology | low |
| November | 1.2 | 0.05 | Regional climatology | low |
| December | 2.0 | 0.15 | Regional climatology | low |
| Whole year | 1.93 | 0.14 | Regional climatology | low |
