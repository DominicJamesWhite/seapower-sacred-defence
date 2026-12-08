# Prices for Soviet and Chinese aircraft and air defence systems

Six of the 16 items have a usable sourced figure. The other 10 have none. The proposed rows use the format of `tools/costs.csv`. Amounts are in millions, in the currency and year the source gives.

The best source is a set of declassified CIA tables of Soviet arms delivered to North Vietnam. The CIA valued each item at "Soviet foreign trade prices". It defines these as "prices charged for similar equipment sold to less developed countries", which it believed "most closely approximate the true value of this equipment". They are Soviet export list prices in US dollars of the year.

## Proposed rows

```
wp_tu-16,0.8005,SUR,1967,medium,unit cost 800500 roubles in 1967 (ru.wikipedia infobox; no footnote)
wp_tu-16k,0.8005,SUR,1967,medium,as the Tu-16; unit cost 800500 roubles in 1967 (ru.wikipedia infobox; no footnote)
wp_mig-21,0.8,USD,1966,medium,Soviet export price; 26 delivered to North Vietnam in 1966 valued at $20.8m (CIA-RDP70S00385R000100340001-3 table 5)
wp_mig-17,0.13,USD,1966,medium,Soviet export price; 42 MiG-15/17 delivered to North Vietnam in 1966 valued at $5.5m (CIA-RDP70S00385R000100340001-3 table 5)
pla_j-5,0.447,CNY,1958,medium,factory unit cost in 1958 when 429 were built; 1.07m in 1956 and 0.432m in 1959 (Zhongguo Feiji Quanshu via bilibili cv7580307)
pla_q-5,2.6,USD,1985,low,export price quoted to a US civil buyer about 1985; same as the J-7 (Sina Military 31 Oct 2018)
wp_sam_site_sa-2,2.9,USD,1966,medium,"Soviet export price of a firing battalion: $4.4m with spares and first missiles (15 for $66m in 1965), less 50 missiles at $30000 (CIA-RDP70S00385R000100340001-3; CIA-RDP85T00875R001700050054-6)"
```

Not found: wp_tu-142m, wp_il-38, wp_mi-14, wp_ka-29, wp_mig-27, wp_su-15, pla_z-8, wp_sam_site_sa-3, wp_sa-6_launcher, wp_sam_site_sa-5.

## Sources used more than once

- **CIA, "The Vietnam Situation: An Analysis and Estimate" (1967), table 5, "Soviet Military Aid to North Vietnam, 1965–March 1967", page 59.** CIA-RDP70S00385R000100340001-3. https://archive.org/details/cia-readingroom-document-cia-rdp70s00385r000100340001-3
  - Note to the table: "These values are based on Soviet foreign trade prices (prices charged for similar equipment sold to less developed countries), which are believed to most closely approximate the true value of this equipment."
  - Rows, quantity then value in millions of US dollars, for 1965, 1966 and January–March 1967:
    - Firing battalions: 15, 66.0; 10, [illegible, about 44]; 5, 22.0
    - Replacement missiles: 200, 6.0; 1,100, 33.0; 600, 18.0
    - IL-28 light jet bomber: 8, 2.8
    - MIG-21 jet fighter: 11, 8.8; 26, 20.8
    - MIG-15/17 jet fighter: 32, 4.2; 42, 5.5
    - Mi-4 helicopter: 7, 1.4. Mi-6 helicopter: 6, 12.0
- **CIA, "Economic Intelligence Statistical Handbook 1971", table 65, "Soviet Military Aid Delivered to North Vietnam", page 60, and table 66, "Chinese Communist Military Aid Delivered to North Vietnam", page 61.** CIA-RDP85T00875R001500200005-5. https://archive.org/details/cia-readingroom-document-cia-rdp85t00875r001500200005-5 (read from the page images, not the OCR text).
  - Table 65 column heading: "Soviet Foreign Trade Prices (Million US $)".
  - Table 65 footnote b: "Price per firing battalion includes an allowance for replacement parts and initial complement of missiles."
  - Table 65 rows for 1967 and 1968: "Firing battalions" 5, 22 and 10, 44. "Replacement missiles" 4,000, 120 and 1,135, 34. "MIG-21 jet fighters" 20, 16 and 23, 21. For 1969: MIG-21 55, 50.
  - Table 66 row for 1967: "MIG-15/17 jet fighters" 61, 8. These were Chinese-built aircraft, valued at Soviet prices.
- **CIA, "Communist Military Aid Deliveries to North Vietnam in 1972" (intelligence memorandum, 1973).** CIA-RDP85T00875R001700050054-6. https://archive.org/details/cia-readingroom-document-cia-rdp85t00875r001700050054-6
  - Table 4 note 1: "Where possible, values are based on comparable US weapons and, alternatively, on Soviet foreign trade prices in 1970 US $."
  - Table 4 note 4: "Equipment includes an estimated 50 missiles per battalion — 20 missiles on site, plus 30 held in strategic reserve."
  - Table 4, 1972: "Equipment for SA-2 firing battalions" 10, $59m. "Replacement missiles" 1,800, $104m.
  - Text: "During 1972, North Vietnam received 17 MIG-19s from China and 30 MIG-21J Fishbeds from the USSR, valued at $15 million and $45 million, respectively."

## Aircraft

### 1. wp_tu-16 and wp_tu-16k (Tu-16 Badger)

Row: `wp_tu-16,0.8005,SUR,1967,medium,...` and the same figure for `wp_tu-16k`.

- Russian Wikipedia, Ту-16, infobox field "Стоимость единицы": "800 500 рублей (на 1967 год)". https://ru.wikipedia.org/wiki/Ту-16
- The field has no footnote, and no other page found repeats the figure. Treat it with the same caution as the MiG-25 and Tu-22M2 rows, which also come from Russian Wikipedia.
- The figure is in new roubles, as 1967 is after the 1961 reform. Production ended in 1963, so 1967 may be a book value or a price list, not a purchase price. The page does not say.
- No separate price was found for the missile-carrying Tu-16K. The airframe is the same. A K conversion added a missile guidance radar and pylons, so a Tu-16K probably cost somewhat more. No figure exists to show how much.
- Searched also: CIA reading room full text (Badger appears only in nuclear weapons cost tables), English Wikipedia, and Indonesian and Egyptian export reporting.

### 2. wp_tu-142m (Tu-142M Bear-F)

Not found.

- Russian Wikipedia has no cost field. A Russian source gives 3.2 billion roubles in 1990 prices for 100 Be-12, 250 Il-38 and 160 Tu-142 together. That total mixes three types and cannot be split.
- India bought eight Tu-142ME in 1987–88. No contract value was found. Reports of "$2.1 billion for eight aircraft" refer to the later P-8I.
- Searched: ru.wikipedia, Russian-language press, Indian press, CIA reading room full text.

### 3. wp_il-38 (Il-38 May)

Not found.

- Russian and English Wikipedia have no price. India's 1975 contract for its first Il-38s has no published value.
- The only rouble figures are for 2012–2016 Il-38N upgrades and are not purchase prices.
- Searched: ru.wikipedia, Russian press, Indian press, CIA reading room full text.

### 4. wp_mi-14 (Mi-14 Haze)

Not found.

- English Wikipedia gives only "Conversion price about USD1M" for a Polish Mi-14PŻh rescue conversion (Mladenov, Air International, April 2001, p. 246). That is a conversion, not a new helicopter.
- For comparison only: the 1967 CIA table values a Mi-4 at $0.2m and a Mi-6 at $2.0m. These are not used.

### 5. wp_ka-29 (Ka-29 Helix-B)

Not found. No price appears in Russian or English Wikipedia, the Russian press or the CIA reading room.

### 6. wp_mig-21 (MiG-21)

Row: `wp_mig-21,0.8,USD,1966,medium,...`

- The CIA's 1967 table values 11 MiG-21s at $8.8m in 1965 and 26 at $20.8m in 1966. That is $0.80m each in both years.
- The 1971 handbook gives 20 for $16m in 1967 ($0.80m), 23 for $21m in 1968 ($0.91m) and 55 for $50m in 1969 ($0.91m). Its totals are rounded to the nearest million.
- The figure is a Soviet export list price for a new fighter. Spares, training and missiles are not included. Missiles were valued separately in other rows of the same table.
- Other figures:
  - Russian Wikipedia, МиГ-21: "500 000 руб. (в ценах 1971 года)". The field is marked "[источник не указан]" (no source given). The existing MiG-23MS row already refers to this figure. https://ru.wikipedia.org/wiki/МиГ-21
  - The CIA's 1972 memo values 30 MiG-21J at $45m ($1.5m each) in 1970 dollars. That memo prices some items by comparable US weapons, so it is not used.

### 7. wp_mig-17 (MiG-17)

Row: `wp_mig-17,0.13,USD,1966,medium,...`

- The CIA's 1967 table values Soviet MiG-15/17 deliveries at $4.2m for 32 in 1965 and $5.5m for 42 in 1966. That is $0.13m each in both years.
- Limits:
  - The row lumps the MiG-15 and MiG-17 together. Most aircraft delivered then were MiG-17s.
  - Some may have been second-hand. The table does not say.
- No rouble price for the MiG-17 was found. The MiG-15 cost 492,000 old roubles in 1951 at factory no. 1 (Kommersant, 28 Apr 2015, via bmpd.livejournal.com/1281981.html). That is a different type, so it is not used.

### 8. wp_mig-27 (MiG-27)

Not found.

- English Wikipedia gives only Sri Lanka's 2000 purchases of rebuilt Ukrainian MiG-27s at $1.6–1.75m each. These are second-hand prices from 2000, outside the period.
- India's licence production at HAL from 1986 has no published unit cost. The only Comptroller and Auditor General (CAG) figure found is for the 2000s upgrade.

### 9. wp_su-15 (Su-15)

Not found. The Su-15 was never exported. No rouble price appears in Russian Wikipedia, the Russian press or the CIA reading room.

### 10. pla_j-5 (Chinese MiG-17)

Row: `pla_j-5,0.447,CNY,1958,medium,...`

- bilibili article "中国空军那些鲜为人知的战斗机——中国东风系列战斗机", by 浩瀚星之海, 12 Sep 2020. https://www.bilibili.com/read/cv7580307/
  - "歼-5自1956年9月投入小批生产当年生产17架，单机成本107万元人民币。1957年，随着产量的增加，成本逐渐降低，平均单机成本降为68万元。1958年生产429架，单机成本降至44.70万元。1959年生产177架，单机成本43.2373万元"
  - In English: 17 built in 1956 at 1.07 million yuan each; 0.68 million average in 1957; 429 built in 1958 at 0.447 million; 177 built in 1959 at 0.432373 million.
  - The article's first reference is 《中国飞机全书》 (Wei Gang, Chen Yingming and Zhang Wei). The same figures appear in other Chinese articles.
- The figure is the Shenyang factory's production cost per aircraft, not a sale price. The 1958 figure is used because it is the full-rate year.
- Alternative: the CIA's 1971 handbook values 61 Chinese MiG-15/17s given to North Vietnam in 1967 at $8m, or $0.13m each, at Soviet prices.

### 11. pla_q-5 (Q-5, base type)

Row: `pla_q-5,2.6,USD,1985,low,...`

- Sina Military, "中国战机曾经外销美国 歼-7和强-5报价达270万美元", by 刘剑锋谈兵, 31 Oct 2018. https://mil.sina.cn/sd/2018-10-31/detail-ihnfikvc6881594.d.html
  - J-7: "运到美国东海岸的报价足足是260万美元" (the price quoted delivered to the US East Coast was a full $2.6m).
  - Q-5: "强-5强击机报价相对就要实在的多，虽然也是260万美元" (the Q-5 quote was more reasonable, although it was also $2.6m).
  - The buyer was a US company selling ex-military aircraft, around 1985. The article cites no source.
- The existing `pla_j-7c` row (2.6, USD, 1985, low) appears to come from this same article. The Q-5 row is marked low for the same reason.
- Other figures, not used:
  - Baidu Baike says the improved export model cost "低于500万美元" (under $5m) ex-works.
  - Reports say Pakistan paid about $1m per A-5C for about 90 aircraft from 1983 to 1994. None of these cite a contract.

### 12. pla_z-8 (Z-8)

Not found. The only prices are for the modern Z-8G and Z-8L, at about 130 million yuan and about $20m. Those are 2010s helicopters, not the 1980s Z-8.

## Air defence

### 13. wp_sam_site_sa-2 (S-75 site)

Row: `wp_sam_site_sa-2,2.9,USD,1966,medium,...`

- The CIA's 1967 table values 15 SA-2 firing battalions at $66m in 1965, or $4.4m each. The 1971 handbook gives 5 for $22m in 1967 and 10 for $44m in 1968, also $4.4m each. A firing battalion is one site with six launchers.
- The $4.4m "includes an allowance for replacement parts and initial complement of missiles" (1971 handbook, table 65, note b).
- The same tables value replacement missiles at $30,000 each (200 for $6.0m, 1,100 for $33.0m, 4,000 for $120m).
- Neither table says how many missiles were in the initial complement. The CIA's 1972 memo counts 50 missiles per battalion. Taking 50 missiles off at $30,000 each gives $4.4m − $1.5m = $2.9m.
- The 1972 memo gives a check in 1970 dollars:
  - 10 battalions for $59m, or $5.9m each, with 50 missiles.
  - Replacement missiles at 1,800 for $104m, or $58,000 each.
  - $5.9m − 50 × $0.058m = $3.0m.
- If the game should price a site with its first load of missiles, use 4.4 instead of 2.9.
- Other figures, not used: an unsourced enthusiast paper (hpasp, "History of the S-75 family", on archive.org) gives "planned cost was about 11 million Rubles/site" and "a single Dvina battery cost was 9.5 million Rubles". The year and the kind of rouble are not stated. https://archive.org/details/history-of-the-electro-optical-guided-missiles

### 14. wp_sam_site_sa-3 (S-125 site)

Not found.

- The CIA's South Asian Military Handbook says India signed a contract for the SA-3 in August 1973 but gives no value (CIA-RDP85T00875R001100030001-2).
- Russian Wikipedia's export prices for the S-125 are for 2000s upgrades and second-hand sales.
- The CIA's 1972 memo notes SA-3 equipment arriving in North Vietnam in early 1973, but gives no value.

### 15. wp_sa-6_launcher (2K12 Kub battery)

Not found. No CIA, Russian or export source gives a battery price. The only figure is a 2010 Czech upgrade programme of about 1 billion koruna ($46m), which is not a purchase price.

### 16. wp_sam_site_sa-5 (S-200 site)

Not found.

- The hpasp paper on the S-200 family says "Hungary paid 500 million Rubles for it". It gives no source, no year, no kind of rouble and no scope, so it is not used.
- Syria's and Libya's 1983 purchases have no published value.

## Searched with no result

- Russian Wikipedia for every Soviet type, plus Russian-language web searches for "стоимость" with each type name.
- Full text of the CIA reading room collection on archive.org, for each type with "rubles", "foreign trade prices", "valued at" and "unit price".
- JPRS translations of Aviatsiya i Kosmonavtika and Krasnaya Zvezda, using the same terms.
- Indian, Finnish and Hungarian purchase records for the MiG-21, Il-38, Tu-142, SA-3 and S-200.
- Chinese-language searches for the Q-5, J-5 and Z-8.
- The CIA reading room site itself and secretprojects.co.uk blocked automated reading.
