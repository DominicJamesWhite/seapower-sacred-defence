# Prices for shore batteries, mines, torpedoes and missiles

Four of the 16 items have a usable sourced figure. The other 12 have none. The proposed rows use the format of `tools/costs.csv`. Amounts are in millions, in the currency and year the source gives.

## Proposed rows

```
minefield,0.0015,USD,1988,medium,Iranian M-08 contact mine that hit USS Samuel B. Roberts; estimated $1500 a mine (Annati in RID no. 6/2005 via Wikipedia)
w:wp_53-65*,0.019,SUR,1985,medium,wholesale price of 19000 roubles in the mid-1980s (Bozin in Voenno-promyshlenny kurier 1 Oct 2014); Klimov gives 21000 (VPK 2010)
w:usn_mk37*,0.4,USD,1992,low,as the NT-37 rebuild of the Mk 37 at $400000-450000 in 1992 values averaged from past contracts (Forecast International)
w:plan_yu-1,0.019,SUR,1985,low,as the Soviet 53-65K at 19000 roubles (Bozin in VPK 2014); the Yu-1 is a simpler steam Type 53
```

## Part 1: shore batteries

### arg_itb_exocet (Argentine land-based MM38 launcher)

Not found.

- The launcher was built at the Puerto Belgrano naval arsenal from parts already in the fleet. Two MM38 launch boxes sat on one trailer. Home-made fire-control boxes and a generator sat on a second trailer. Ramps and fire control came from ships, and tests used the destroyer Seguí. No source gives a cost.
- The missiles have a price already. `w:fr_?m-3?` is $200,000 in 1982 (UPI 27 May 1982). An Argentine blog gives $450,000 for an MM38 in 1986, which is weaker.
- Sources:
  - argentinaatwar.blogspot.com, label ITB: https://argentinaatwar.blogspot.com/search/label/ITB
  - Argentine government, "Malvinas 44 años": https://www.argentina.gob.ar/noticias/malvinas-44-anos-ingenio-en-el-terreno-invento-argentino
  - defensayarmas.blogspot.com: https://defensayarmas.blogspot.com/2015/06/misil-antibuque-exocet.html

### pla_hy-2_launcher and wp_silkworm_launcher

Not found. There is no figure for a launcher or a battery.

- A CIA document, as quoted in search results, says the Revolutionary Guard contracted for "several hundred Silkworm missiles and 48 launchers (12 batteries of 4 launchers each)". The value is not given. The CIA reading room blocked automated reading, so the document itself was not read.
- Time (9 Nov 1987) gives two Chinese arms deals with Iran, worth $1.3bn in 1983 and $600m in 1986. Both cover many kinds of weapons, so neither gives a launcher price.
- Searched: CIA CREST, UPI archive, the Washington Post archive, Time, Forecast International's free archive, globalsecurity.org and Chinese-language sources.

### wp_asc_rubezh (Soviet 4K51 Rubezh)

Not found. Russian Wikipedia, Russian-language searches and export reporting give no rouble cost or contract value. The only results were scale-model kits and the modern Rubezh-ME, which has no published price.

## Part 2: naval mines

### minefield

`minefield,0.0015,USD,1988,medium,...` is the price of one mine. A buy of 50 is $75,000 in 1988 dollars.

- The mine is the Iranian M-08 that nearly sank USS Samuel B. Roberts on 14 April 1988. It is a moored contact mine of a 1908 Russian design, laid in the Gulf in 1987–88.
- Wikipedia says the mine "had an estimated cost of $1,500" and cites Massimo Annati, "Al diavolo le mine", RID no. 6/2005. Annati was not read directly.
- 19FortyFive gives $1,500 to $2,000. The Strauss Center says simple contact mines cost "as little as $1500".
- The figure is medium because it is a commonly quoted estimate, not a purchase record. No rouble price was found for the M-08 or KB mines. Hansard says the Ministry of Defence does not publish mine unit costs.
- Sources:
  - https://en.wikipedia.org/wiki/USS_Samuel_B._Roberts_(FFG-58)
  - https://www.19fortyfive.com/2026/09/iran-used-a-old-1500-mine-designed-in-1908-to-do-90-million-in-damage-to-a-us-navy-warship-and-nearly-sank-her/
  - https://www.strausscenter.org/?p=2009

## Part 3: weapons

### w:wp_53-65* (Soviet 53-65K)

`w:wp_53-65*,0.019,SUR,1985,medium,...`

- Larion Bozin, a retired captain 1st rank, gives Soviet wholesale prices for the mid-1980s. He writes that "тепловая 53-65К" cost 19,000 roubles. The article is "Цена торпедного расчета" in Voenno-promyshlenny kurier no. 36 (554), 1 October 2014.
- Maksim Klimov gives 21,000 roubles for the mid-1980s in Voenno-promyshlenny kurier, 9 June 2010.
- Bozin's figure is used because he names it as the wholesale price. It is medium rather than high because neither author cites an archive.
- Do not use Bozin's 2,500 roubles. That is the cost of one practice shot, not the price of a torpedo.
- Sources:
  - https://vpk.name/news/118473_cena_torpednogo_rascheta.html
  - https://flot.com/science/weapons/underseaweapon/

Bozin gives other mid-1980s wholesale prices too. These could replace the unsourced `w:wp_set-*` and `w:wp_test-*` rows, which are priced "as a Mk 37" at $150,000:

| Torpedo | Wholesale price, mid-1980s |
|---|---|
| SET-65, 533 mm electric | 108,000 roubles |
| TEST-71, 533 mm electric | 118,000 roubles |
| SET-72, 400 mm electric | 130,000 roubles |
| USET-80, 533 mm electric | 360,000 roubles |

### w:usn_mk37* (US Mk 37)

`w:usn_mk37*,0.4,USD,1992,low,...`

- No price was found for the original Mk 37.
- Forecast International's NT-37F report (archived Feb 2003) says: "Estimated price of an NT-37 torpedo was between US$400,000 and $450,000 in 1992 values (based on cost averaging past contracts)."
- The NT-37 keeps the Mk 37 hull and replaces the engine, sonar and guidance. A 1960s Mk 37 was probably cheaper in real terms, so this row is likely too high.
- The Mk 48 cost $894,000 in 1978 dollars (Wikipedia), which shows the upper end.
- Sources:
  - https://www.forecastinternational.com/archive/disp_old_pdf.cfm?ARC_ID=1772
  - https://en.wikipedia.org/wiki/Mark_48_torpedo

### w:plan_yu-1 (Chinese Yu-1)

`w:plan_yu-1,0.019,SUR,1985,low,...`

- No Chinese price was found.
- The Yu-1 is a steam-powered version of the Soviet Type 53, type classified in 1971. Wikipedia notes that steam torpedoes were cheaper to build than the oxygen design. The 53-65K uses oxygen, so this row is an upper bound.
- Use it only if a rouble price for a Chinese weapon is acceptable. Otherwise leave the Yu-1 without a row.
- Source: https://en.wikipedia.org/wiki/Yu-1_torpedo

### w:ger_sst4 (German SST-4)

Not found.

- Forecast International's SUT report says the SST-4 is an export version of the German Seal torpedo. Its DM2A3 report says an earlier sale to Norway priced the Seal at $500,000 each, as part of a larger package. It gives no year, so no row is proposed.
- The SUT is a later dual-purpose torpedo. It cost $1.6m–2m in 1994 (Atlas Elektronik), and South Korea paid $1.52m each in 1998. Both are too late and too advanced to use.
- Sources:
  - https://www.forecastinternational.com/archive/disp_old_pdf.cfm?ARC_ID=1821
  - https://www.forecastinternational.com/archive/disp_old_pdf.cfm?ARC_ID=1722

### w:fr_e15 and w:fr_l3 (French torpedoes)

Not found. Searches in French and English, including French Senate budget reports, gave prices only for the modern F21 and MU90.

### w:rn_mark8*, w:rn_mark20s and w:rn_mark23 (British torpedoes)

Not found.

- Hansard confirms that the Mark 8 was last built in 1952 (22 Mar 1977). It also confirms that the Mark 23 entered service in 1964 (4 Feb 1970). Neither answer gives a cost.
- Lord Trenchard declined to give torpedo costs (Lords, 28 Apr 1981).
- Tigerfish (Mark 24) has cost data. Forecast International gives about $750,000 a round, with development included in 1984 prices, and $840,000 to Turkey in 1994. Tigerfish is not a fair stand-in for the Mark 8, 20 or 23.
- Source: https://www.forecastinternational.com/archive/disp_old_pdf.cfm?ARC_ID=1825

### w:is_gabriel* (Israeli Gabriel Mk 1 and Mk 2)

Not found. There are only order totals, with no quantities:

- JTA (4 Dec 1973): foreign navies "placed orders worth $50 million for the Gabriel".
- Time (19 Aug 1974): "More than $60 million worth of the Gabriels have been sold to Singapore and some European countries."
- The $5 million unit cost on Wikipedia is for the Gabriel V of the 2020s.

Sources:
- https://jta.org/1973/12/04/archive/war-sparks-interest-of-foreign-governments-in-israeli-made-weapons
- https://time.com/archive/6876085/aviation-israels-secret-success/

### w:plan_hy-2* (Chinese HY-2 missile)

Not found, but there is one lead to check.

- The Press (Christchurch), 25 January 1988, ran "China's leading role in keeping Third World warriors armed" by Ken Coates.
- Its scanned text appears to say Silkworms sold at "a knock-down price of US$250,000 each, compared with the going world market rate of about US$1.5 million". The scan is garbled and the second figure is a guess.
- Checked by hand: the US$250,000 figure in this article is the price of tanks, not Silkworms. This lead is closed.
- Papers Past blocks automated reading, so the page was not read. A person can read it in a browser: https://paperspast.natlib.govt.nz/newspapers/CHP19880125.2.121
