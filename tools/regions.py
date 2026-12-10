"""The regions a campaign can be fought in, besides those written out in places.py.

Each region is a real stretch of sea between two facing coasts, side a and side b. In the campaign each coast is a
fictional nation; "real" names the real country, for reference only.

Sources:
- Airfield positions: the OurAirports database, https://ourairports.com/airports/<ICAO>/, unless another source is named.
- Port and island positions: the coordinates on each place's Wikipedia article, linked beside it.
- Lanes and dividing lines are drawn by hand from the coastline and the strait's centre on its Wikipedia article. They
  only need to tell one coast from the other and pass through the main channel. They are not chart-accurate.

A port marked "town" uses the town's coordinates, because the port has no article of its own.
"""

REGIONS = [
    {
        "name": "Strait of Gibraltar",
        "kind": "chokepoint",
        "box": (35.0, -6.8, 37.0, -3.5),
        "divide": [(36.0, -6.8), (35.97, -6.0), (35.96, -5.6), (35.99, -5.35), (36.05, -5.0), (36.0, -4.4), (35.95, -3.5)],
        "a": {"real": "Spain",
              # https://en.wikipedia.org/wiki/Naval_Station_Rota, /Port_of_Algeciras, /Port_of_M%C3%A1laga
              "ports": {"Rota": (36.6208, -6.3316), "Algeciras": (36.136, -5.435), "Málaga": (36.7167, -4.4167)},
              "airfields": {"Rota": (36.6452, -6.3495), "Málaga": (36.6782, -4.5002)}},  # LERT, LEMG
        "b": {"real": "Morocco",
              # https://en.wikipedia.org/wiki/Tangier (town)
              "ports": {"Tangier": (35.7767, -5.8039)},
              "airfields": {"Tangier": (35.7317, -5.9215)}},  # GMTT
        # Through the strait's centre, 35.95 N 5.5 W: https://en.wikipedia.org/wiki/Strait_of_Gibraltar
        "lanes": [[(35.85, -6.8), (35.93, -6.0), (35.95, -5.75), (35.95, -5.5), (36.0, -5.3), (36.05, -5.0), (36.1, -4.5), (36.1, -4.0), (36.05, -3.5)]],
        # https://en.wikipedia.org/wiki/Perejil_Island, /Ceuta
        "disputed": {"Perejil Island": (35.9139, -5.4189), "Ceuta": (35.8883, -5.3156)},
    },
    {
        "name": "Strait of Sicily",
        "kind": "chokepoint",
        "box": (35.0, 9.4, 38.6, 15.6),
        "divide": [(38.6, 10.9), (37.5, 11.6), (36.9, 12.0), (36.3, 12.3), (35.0, 12.4)],
        "a": {"real": "Italy",
              # https://en.wikipedia.org/wiki/Port_of_Augusta, /Port_of_Trapani, /Port_of_Palermo
              "ports": {"Augusta": (37.1822, 15.1975), "Trapani": (38.0142, 12.5073), "Palermo": (38.1306, 13.3647)},
              "airfields": {"Sigonella": (37.4017, 14.9224), "Trapani-Birgi": (37.9114, 12.488)}},  # LICZ, LICT
        "b": {"real": "Tunisia",
              # https://en.wikipedia.org/wiki/Bizerte (town, on the harbour channel), /La_Goulette
              "ports": {"Bizerte": (37.2778, 9.8639), "La Goulette": (36.8181, 10.305)},
              "airfields": {"Bizerte Sidi Ahmed": (37.2424, 9.787), "Tunis-Carthage": (36.851, 10.2272)}},  # DTTB, DTTA
        # Through the strait's centre, 37.2 N 11.2 E: https://en.wikipedia.org/wiki/Strait_of_Sicily
        "lanes": [[(37.6, 9.4), (37.45, 10.5), (37.2, 11.2), (36.95, 11.9), (36.6, 12.8), (36.35, 13.6), (36.25, 14.5), (36.1, 15.6)]],
        # https://en.wikipedia.org/wiki/Pantelleria, /Lampedusa
        "disputed": {"Pantelleria": (36.7875, 11.9925), "Lampedusa": (35.515, 12.58)},
    },
    {
        "name": "Strait of Otranto",
        "kind": "chokepoint",
        "box": (39.6, 16.6, 42.0, 20.4),
        "divide": [(42.0, 17.75), (41.4, 18.15), (40.8, 18.6), (40.3, 18.95), (39.6, 19.1)],
        "a": {"real": "Italy",
              # https://it.wikipedia.org/wiki/Arsenale_militare_marittimo_di_Taranto, https://en.wikipedia.org/wiki/Port_of_Brindisi, /Port_of_Bari
              "ports": {"Taranto": (40.4751, 17.2471), "Brindisi": (40.65, 17.96), "Bari": (41.13, 16.85)},
              "airfields": {"Brindisi": (40.6576, 17.947), "Gioia del Colle": (40.7678, 16.9333)}},  # LIBR, LIBV
        "b": {"real": "Albania",
              # https://en.wikipedia.org/wiki/Pasha_Liman_Base, /Port_of_Vlor%C3%AB, /Port_of_Durr%C3%ABs
              "ports": {"Pasha Liman": (40.3239, 19.4192), "Vlorë": (40.4503, 19.4833), "Durrës": (41.3097, 19.4572)},
              "airfields": {"Kuçovë": (40.7719, 19.9019), "Tirana Rinas": (41.4147, 19.7206)}},  # LAKV, LATI
        # Through the strait's centre, 40.22 N 18.93 E: https://en.wikipedia.org/wiki/Strait_of_Otranto
        "lanes": [[(39.6, 18.9), (40.0, 18.9), (40.22, 18.93), (40.7, 18.55), (41.1, 18.1), (41.5, 17.7), (42.0, 17.4)]],
        # https://en.wikipedia.org/wiki/Sazan
        "disputed": {"Sazan Island": (40.4936, 19.2806)},
    },
    {
        "name": "Aegean Sea",
        "kind": "archipelago",
        "box": (35.1, 22.9, 40.4, 29.9),
        # Along the narrow sea between the eastern islands and the far coast, through Imia and Kastellorizo.
        "divide": [(40.4, 25.7), (40.0, 25.65), (39.75, 25.95), (39.4, 26.62), (38.85, 26.55), (38.35, 26.22),
                   (37.95, 26.65), (37.72, 27.03), (37.3, 27.12), (37.05, 27.15), (36.92, 27.4), (36.62, 27.75),
                   (36.55, 28.25), (36.35, 28.85), (36.15, 29.55), (36.1, 29.9)],
        "a": {"real": "Greece",
              # https://en.wikipedia.org/wiki/Salamis_Naval_Base ("Area-1"), /Port_of_Piraeus, /Crete_Naval_Base
              "ports": {"Salamis": (37.9736, 23.5333), "Piraeus": (37.9419, 23.6361), "Souda Bay": (35.4963, 24.1476)},
              "airfields": {"Elefsis": (38.0638, 23.556), "Souda": (35.5312, 24.1507)}},  # LGEL, LGSA
        "b": {"real": "Turkey",
              # https://en.wikipedia.org/wiki/Port_of_%C4%B0zmir, /Aksaz_Naval_Base (opening date not checked)
              "ports": {"İzmir": (38.4422, 27.1525), "Aksaz": (36.8345, 28.39)},
              "airfields": {"Çiğli": (38.513, 27.0101), "Dalaman": (36.7131, 28.7925)}},  # LTBL, LTBS
        "lanes": [[(40.0, 26.1), (39.6, 25.9), (39.0, 25.6), (38.5, 25.3), (37.9, 25.0), (37.3, 24.6), (36.6, 24.2), (35.9, 23.3)],
                  [(37.93, 23.6), (37.7, 24.2), (37.9, 25.0), (38.3, 26.0), (38.45, 26.8)]],
        # https://en.wikipedia.org/wiki/Imia, /Kastellorizo
        "disputed": {"Imia": (37.0508, 27.1511), "Kastellorizo": (36.145, 29.585)},
    },
    {
        "name": "Strait of Dover",
        "kind": "trade",
        "box": (48.6, -2.5, 51.6, 2.6),
        "divide": [(50.05, -2.5), (50.1, -1.5), (50.25, -0.5), (50.5, 0.5), (50.8, 1.2), (51.0, 1.45), (51.3, 1.85), (51.6, 2.15)],
        "a": {"real": "United Kingdom",
              # https://en.wikipedia.org/wiki/HMNB_Portsmouth, /Port_of_Dover
              "ports": {"Portsmouth": (50.8042, -1.1025), "Dover": (51.1192, 1.3294)},
              # https://en.wikipedia.org/wiki/RAF_Manston; EGHF, RNAS Lee-on-Solent in the 1980s
              "airfields": {"Manston": (51.348, 1.35), "Lee-on-Solent": (50.8142, -1.2033)}},
        "b": {"real": "France",
              # https://en.wikipedia.org/wiki/Cherbourg_Naval_Base, /Port_of_Boulogne-sur-Mer, /Port_of_Calais
              "ports": {"Cherbourg": (49.6525, -1.6342), "Boulogne": (50.7283, 1.5944), "Calais": (50.9681, 1.8564)},
              "airfields": {"Cherbourg-Maupertus": (49.6501, -1.4703), "Le Touquet": (50.5183, 1.6217)}},  # LFRC, LFAT
        # One lane each way, as the Dover traffic separation scheme runs, through the strait's centre, 51.0 N 1.5 E:
        # https://en.wikipedia.org/wiki/Strait_of_Dover
        "lanes": [[(51.6, 2.0), (51.3, 1.7), (51.02, 1.42), (50.75, 0.95), (50.45, 0.1), (50.2, -0.9), (50.05, -2.5)],
                  [(49.85, -2.5), (50.0, -1.0), (50.25, 0.2), (50.6, 1.1), (50.95, 1.55), (51.2, 1.9), (51.6, 2.3)]],
        # The subject of the 1953 ICJ case between the UK and France: https://en.wikipedia.org/wiki/Minquiers
        "disputed": {"Minquiers": (48.9706, -2.0619)},
    },
    {
        "name": "Danish Straits",
        "kind": "chokepoint",
        "box": (55.0, 9.5, 58.0, 13.4),
        "divide": [(55.0, 12.95), (55.4, 12.88), (55.65, 12.87), (55.9, 12.6), (56.05, 12.64), (56.3, 12.25),
                   (56.7, 12.0), (57.2, 11.6), (57.7, 11.2), (58.0, 11.1)],
        "a": {"real": "Denmark",
              # https://da.wikipedia.org/wiki/Marinestation_K%C3%B8benhavn, /Fl%C3%A5destation_Frederikshavn, /Fl%C3%A5destation_Kors%C3%B8r
              "ports": {"Copenhagen": (55.68, 12.6035), "Frederikshavn": (57.4318, 10.5344), "Korsør": (55.3306, 11.1339)},
              "airfields": {"Kastrup": (55.6179, 12.656), "Aalborg": (57.0948, 9.8499)}},  # EKCH, EKYT
        "b": {"real": "Sweden",
              # https://en.wikipedia.org/wiki/Port_of_Gothenburg, /Port_of_Helsingborg, /Malm%C3%B6 (town)
              "ports": {"Gothenburg": (57.7, 11.93), "Helsingborg": (56.0381, 12.694), "Malmö": (55.6048, 13.0051)},
              "airfields": {"Ängelholm": (56.2961, 12.8471), "Landvetter": (57.6628, 12.2798)}},  # ESTA, ESGG
        # The Kattegat and Great Belt route past 55.33 N 11.0 E (https://en.wikipedia.org/wiki/Great_Belt), and the Øresund.
        "lanes": [[(58.0, 10.6), (57.6, 10.95), (57.1, 11.35), (56.6, 11.3), (56.1, 11.1), (55.75, 10.95), (55.33, 11.0), (55.0, 10.95)],
                  [(56.3, 12.4), (56.04, 12.64), (55.85, 12.72), (55.65, 12.85), (55.35, 12.85), (55.0, 12.9)]],
        # Held by Denmark to belong to Zealand in 1658; Sweden's hold confirmed in 1660: https://en.wikipedia.org/wiki/Ven_(Sweden)
        "disputed": {"Ven": (55.9058, 12.695)},
    },
    {
        "name": "Bab el-Mandeb",
        "kind": "chokepoint",
        "box": (11.2, 40.9, 15.3, 44.3),
        # Close to the 1999 Eritrea–Yemen award line, then mid-channel between Perim (12.66 N 43.42 E,
        # https://en.wikipedia.org/wiki/Perim) and the Djibouti shore.
        "divide": [(15.3, 41.9), (14.6, 42.25), (14.1, 42.55), (13.6, 42.85), (13.2, 43.15),
                   (12.75, 43.35), (12.58, 43.37), (12.2, 43.6), (12.0, 44.3)],
        "a": {"real": "Yemen",
              # https://en.wikipedia.org/wiki/Hodeidah (town), /Mokha (town)
              "ports": {"Hodeidah": (14.8022, 42.9511), "Mokha": (13.3203, 43.25)},
              "airfields": {"Hodeidah": (14.752, 42.976)}},  # OYHD
        "b": {"real": "Eritrea and Djibouti",
              # https://en.wikipedia.org/wiki/Assab (town), /Port_of_Djibouti
              "ports": {"Assab": (13.0167, 42.7333), "Djibouti": (11.6053, 43.1392)},
              "airfields": {"Assab": (13.0718, 42.645), "Djibouti-Ambouli": (11.5473, 43.1595)}},  # HHSB, HDAM
        # Down the Red Sea's centre and through the strait, 12.583 N 43.333 E: https://en.wikipedia.org/wiki/Bab-el-Mandeb
        "lanes": [[(15.3, 41.75), (14.7, 42.05), (14.2, 42.35), (13.75, 42.55), (13.3, 42.9),
                   (12.85, 43.2), (12.6, 43.32), (12.4, 43.5), (12.15, 43.75), (12.0, 44.2)]],
        # https://en.wikipedia.org/wiki/Zuqar_Island; Greater Hanish from https://www.wikidata.org/wiki/Q9001966
        "disputed": {"Zuqar": (14.024, 42.765), "Greater Hanish": (13.71, 42.73)},
    },
    {
        "name": "Gulf of Suez and Strait of Tiran",
        "kind": "trade",
        "box": (25.8, 32.2, 30.3, 37.0),
        # Mid-channel in the Gulf of Aqaba, then the Red Sea's median.
        "divide": [(30.3, 35.0), (29.4, 34.9), (29.0, 34.76), (28.5, 34.67), (28.0, 34.68),
                   (27.5, 34.75), (27.0, 34.95), (26.5, 35.2), (25.8, 35.55)],
        "a": {"real": "Egypt",
              # https://en.wikipedia.org/wiki/Suez_Port, /Hurghada (town), /Sharm_El_Sheikh (town)
              "ports": {"Suez": (29.95, 32.55), "Hurghada": (27.2578, 33.8117), "Sharm El Sheikh": (27.915, 34.3275)},
              "airfields": {"Hurghada": (27.1768, 33.7967), "Sharm El Sheikh": (27.9773, 34.3947)}},  # HEGN, HESH
        "b": {"real": "Saudi Arabia",
              # https://en.wikipedia.org/wiki/Duba,_Saudi_Arabia, /Al-Wajh, /Haql (towns)
              "ports": {"Duba": (27.3493, 35.6962), "Al Wajh": (26.2833, 36.4167), "Haql": (29.2833, 34.9333)},
              "airfields": {"Tabuk": (28.3711, 36.6249)}},  # OETB, King Faisal Air Base
        # Out of the Gulf of Suez through the Strait of Gubal, and through the Straits of Tiran,
        # 28.0039 N 34.4653 E: https://en.wikipedia.org/wiki/Straits_of_Tiran
        "lanes": [[(29.93, 32.56), (29.6, 32.55), (29.0, 32.85), (28.5, 33.15), (28.0, 33.55),
                   (27.65, 33.95), (27.3, 34.2), (26.8, 34.5), (26.2, 34.9)],
                  [(29.45, 34.95), (29.0, 34.76), (28.5, 34.66), (28.2, 34.52), (28.0, 34.465),
                   (27.85, 34.4), (27.55, 34.33), (27.3, 34.2)]],
        # https://en.wikipedia.org/wiki/Tiran_Island, /Sanafir_Island
        "disputed": {"Tiran": (27.9567, 34.5619), "Sanafir": (27.93, 34.71)},
    },
    {
        "name": "Shatt al-Arab",
        "kind": "flashpoint",
        "box": (28.6, 47.4, 31.0, 50.6),
        # The Iran–Iraq border to the Shatt (30.407 N 48.152 E, https://en.wikipedia.org/wiki/Shatt_al-Arab), down it to
        # Al-Faw (29.976 N 48.472 E, https://en.wikipedia.org/wiki/Al-Faw), then the Gulf's median.
        "divide": [(31.0, 47.68), (30.6, 47.95), (30.4, 48.12), (30.3, 48.33), (30.05, 48.45),
                   (29.9, 48.6), (29.6, 48.9), (29.2, 49.3), (28.6, 49.8)],
        "a": {"real": "Iran",
              # https://en.wikipedia.org/wiki/Khorramshahr (town), /Bandar-e_Emam_Khomeini, /Kharg_Island
              "ports": {"Khorramshahr": (30.4394, 48.1817), "Bandar-e Emam Khomeini": (30.5058, 49.0742), "Kharg Island": (29.245, 50.31)},
              "airfields": {"Abadan": (30.3679, 48.2301), "Omidiyeh": (30.8352, 49.5349)}},  # OIAA, OIAJ
        "b": {"real": "Iraq and Kuwait",
              # https://en.wikipedia.org/wiki/Umm_Qasr_Port, /Port_of_Basra, /Shuwaikh_Port
              "ports": {"Umm Qasr": (30.0534, 47.9376), "Basra": (30.3667, 47.80), "Shuwaikh": (29.3525, 47.9253)},
              "airfields": {"Basra": (30.5491, 47.6621), "Ali Al Salem": (29.3469, 47.5201)}},  # ORMM, OKAS
        # The Shatt al-Arab, Khor Abdullah from Umm Qasr and Khor Musa from Bandar-e Emam Khomeini, each mid-channel.
        "lanes": [[(30.50, 47.84), (30.43, 48.17), (30.33, 48.30), (30.10, 48.42), (29.95, 48.55),
                   (29.75, 48.75), (29.50, 49.00), (29.20, 49.30)],
                  [(30.03, 47.95), (29.95, 48.15), (29.85, 48.35), (29.72, 48.55), (29.55, 48.75), (29.35, 49.00)],
                  [(30.45, 49.07), (30.20, 49.10), (30.00, 49.15), (29.80, 49.20), (29.50, 49.30)]],
        # Claimed by Iraq from Kuwait: https://en.wikipedia.org/wiki/Bubiyan_Island, /Warbah_Island
        "disputed": {"Bubiyan": (29.7833, 48.1833), "Warbah": (30.0, 48.0667)},
    },
    {
        "name": "Palk Strait",
        "kind": "flashpoint",
        "box": (6.7, 77.9, 10.7, 81.4),
        # Through Palk Bay west of Katchatheevu, across Adam's Bridge between Rameswaram and Talaimannar
        # (9.1 N 79.7167 E, https://en.wikipedia.org/wiki/Talaimannar), then the Gulf of Mannar's median.
        "divide": [(10.7, 80.35), (10.3, 80.1), (10.05, 79.9), (9.7, 79.6), (9.4, 79.5),
                   (9.1, 79.52), (8.8, 79.2), (8.2, 78.9), (7.6, 78.6), (6.7, 78.15)],
        "a": {"real": "India",
              # https://en.wikipedia.org/wiki/Thoothukudi (town; the port article's point is 30 km off), /Rameswaram (town)
              "ports": {"Thoothukudi": (8.8056, 78.145), "Rameswaram": (9.288, 79.313)},
              "airfields": {"Ramnad": (9.3251, 78.9715), "Madurai": (9.8345, 78.0934)}},  # VORM (INS Parundu), VOMD
        "b": {"real": "Sri Lanka",
              # https://en.wikipedia.org/wiki/Port_of_Colombo, /Trincomalee (town), /Kankesanthurai (town)
              "ports": {"Colombo": (6.9528, 79.8447), "Trincomalee": (8.5667, 81.2333), "Kankesanthurai": (9.8153, 80.0444)},
              "airfields": {"Jaffna": (9.7923, 80.0701), "China Bay": (8.5392, 81.1813)}},  # VCCJ, VCCT
        # The strait is too shallow for large ships; the main route is Thoothukudi to Colombo.
        "lanes": [[(8.75, 78.22), (8.4, 78.6), (8.0, 79.0), (7.6, 79.35), (7.3, 79.6), (7.0, 79.78), (6.95, 79.84)]],
        # https://en.wikipedia.org/wiki/Katchatheevu
        "disputed": {"Katchatheevu": (9.3833, 79.5167)},
    },
    {
        "name": "Gulf of Tonkin",
        "kind": "flashpoint",
        "box": (17.0, 105.5, 22.0, 110.7),
        # Broadly the 2000 China–Vietnam boundary, not built from its turning points.
        "divide": [(22.0, 107.6), (21.55, 108.05), (21.2, 108.1), (20.7, 108.15), (20.2, 108.0),
                   (19.6, 107.7), (19.0, 107.6), (18.4, 107.75), (17.8, 107.95), (17.0, 108.2)],
        "a": {"real": "Vietnam",
              # https://en.wikipedia.org/wiki/Haiphong, /Vinh (town)
              "ports": {"Haiphong": (20.8651, 106.6838), "Vinh": (18.6667, 105.6667)},
              "airfields": {"Cat Bi": (20.8174, 106.7243), "Vinh": (18.7376, 105.671)}},  # VVCI, VVVH
        "b": {"real": "China",
              # https://en.wikipedia.org/wiki/Zhanjiang, /Beihai, /Haikou (towns)
              "ports": {"Zhanjiang": (21.2701, 110.3575), "Beihai": (21.481, 109.12), "Haikou": (20.0186, 110.3488)},
              # https://ourairports.com/airports/CN-0064/ (closed in 1999), /CN-0080/
              "airfields": {"Haikou Dayingshan": (20.0189, 110.347), "Suixi": (21.3958, 110.2)}},
        # Haiphong through the Qiongzhou Strait (20.15 N 110.27 E, https://en.wikipedia.org/wiki/Qiongzhou_Strait),
        # and Haiphong south to the open sea.
        "lanes": [[(20.8, 106.8), (20.6, 107.1), (20.4, 107.6), (20.3, 108.3), (20.25, 109.0),
                   (20.2, 109.6), (20.15, 110.0), (20.15, 110.27), (20.2, 110.6)],
                  [(20.7, 106.9), (20.2, 107.0), (19.5, 107.2), (18.8, 107.4), (18.0, 107.6), (17.0, 107.9)]],
        # https://en.wikipedia.org/wiki/B%E1%BA%A1ch_Long_V%C4%A9, point from https://www.wikidata.org/wiki/Q1136869
        "disputed": {"Bach Long Vi": (20.1333, 107.7292)},
    },
    {
        "name": "Strait of Malacca",
        "kind": "trade",
        "box": (0.3, 100.0, 3.6, 104.7),
        # The strait's median, then between Singapore's southern islands and Batam and Bintan.
        "divide": [(3.6, 100.25), (3.0, 100.6), (2.5, 101.1), (2.1, 101.8), (1.75, 102.4), (1.4, 103.1),
                   (1.16, 103.6), (1.15, 103.8), (1.18, 104.0), (1.22, 104.2), (1.27, 104.45), (1.35, 104.7)],
        "a": {"real": "Malaysia and Singapore",
              # https://en.wikipedia.org/wiki/Port_Klang, /Port_of_Singapore, /Sembawang
              "ports": {"Port Klang": (3.0, 101.4), "Singapore": (1.264, 103.84), "Sembawang": (1.4491, 103.8185)},
              "airfields": {"Tengah": (1.3876, 103.7083), "Subang": (3.1306, 101.549)}},  # WSAT, WMSA
        "b": {"real": "Indonesia",
              # https://en.wikipedia.org/wiki/Dumai, /Batam, /Tanjungpinang (towns)
              "ports": {"Dumai": (1.6667, 101.45), "Batam": (1.13, 104.0531), "Tanjungpinang": (0.9188, 104.4554)},
              "airfields": {"Tanjungpinang": (0.924, 104.5334), "Pekanbaru": (0.4586, 101.4443)}},  # WIDN, WIBB
        # Past One Fathom Bank, between Tanjung Piai and Karimun, through the Phillip Channel and south of Pedra Branca.
        # Not read from the IMO traffic scheme's coordinates.
        "lanes": [[(3.1, 100.55), (2.85, 100.95), (2.45, 101.35), (2.0, 102.0), (1.75, 102.55), (1.45, 103.0),
                   (1.18, 103.45), (1.15, 103.65), (1.19, 103.85), (1.23, 104.1), (1.28, 104.35), (1.4, 104.65)]],
        # Awarded to Singapore by the International Court of Justice in 2008: https://en.wikipedia.org/wiki/Pedra_Branca,_Singapore
        "disputed": {"Pedra Branca": (1.3303, 104.4058)},
    },
    {
        "name": "Sulu and Celebes Seas",
        "kind": "archipelago",
        "box": (3.6, 117.5, 7.6, 122.6),
        # Turning points of the 1930 US–UK boundary convention, Article I:
        # https://history.state.gov/historicaldocuments/frus1930v03/d104; the last point runs it to the box's edge by hand.
        "divide": [(7.6667, 117.0), (7.4125, 117.425), (6.8667, 117.9667), (6.2833, 117.9667),
                   (6.0, 118.3333), (6.0, 118.8333), (5.2667, 119.5833), (4.7, 119.0),
                   (4.3833, 119.0), (4.3833, 120.0), (3.5, 120.8)],
        "a": {"real": "Philippines",
              # https://ports.marinelink.com/ports/port/zamboanga, /jolo (the Wikipedia article's point is wrong)
              "ports": {"Zamboanga": (6.9097, 122.0639), "Jolo": (6.0602, 121.0015)},
              # https://en.wikipedia.org/wiki/Zamboanga_International_Airport (Edwin Andrews Air Base), /Jolo_Airport
              "airfields": {"Zamboanga": (6.9222, 122.0597), "Jolo": (6.0536, 121.0111)}},
        "b": {"real": "Malaysia",
              # https://ports.marinelink.com/ports/port/sandakan, /tawau
              "ports": {"Sandakan": (5.8464, 118.1175), "Tawau": (4.2497, 117.9051)},
              # https://en.wikipedia.org/wiki/Sandakan_Airport, /Tawau_Airport (opened 2001; the older strip was about 4 km away)
              "airfields": {"Sandakan": (5.9017, 118.0486), "Tawau": (4.3133, 118.1219)}},
        # Through the Sibutu Passage, and Zamboanga to Sandakan north of Jolo, both by hand from a general map.
        "lanes": [[(3.6, 119.9), (4.3, 119.75), (4.9, 119.62), (5.4, 119.6), (6.0, 119.8), (6.8, 120.0), (7.6, 120.2)],
                  [(6.9097, 122.0639), (6.85, 121.8), (6.55, 121.3), (6.45, 120.4), (6.0, 119.9), (5.9, 119.0), (5.9, 118.4), (5.8464, 118.1175)]],
        # https://en.wikipedia.org/wiki/Sipadan, /Ligitan (given to Malaysia over Indonesia in 2002), and /Lahad_Datu (town),
        # where gunmen from Sulu landed in 2013
        "disputed": {"Sipadan": (4.1147, 118.6288), "Ligitan": (4.15, 118.8833), "Lahad Datu": (5.03, 118.34)},
    },
    {
        "name": "Florida Straits",
        "kind": "chokepoint",
        "box": (22.6, -83.4, 26.3, -79.5),
        # Points 5 to 1 of the 1977 US–Cuba boundary agreement: https://www.marineregions.org/documents/USA-CUB1977MB.PDF;
        # north of Cay Sal Bank by hand.
        "divide": [(23.8803, -83.5192), (23.8531, -83.3369), (23.8333, -83.2028), (23.8333, -81.8333),
                   (23.94, -81.2242), (23.95, -80.4), (24.1, -79.4)],
        "a": {"real": "United States",
              # https://en.wikipedia.org/wiki/Truman_Annex (the old naval station), /PortMiami, /Port_Everglades
              "ports": {"Key West": (24.556, -81.807), "Miami": (25.7742, -80.1711), "Port Everglades": (26.0861, -80.1153)},
              # https://en.wikipedia.org/wiki/Naval_Air_Station_Key_West, /Homestead_Air_Reserve_Base
              "airfields": {"Key West": (24.5758, -81.6889), "Homestead": (25.4883, -80.3836)}},
        "b": {"real": "Cuba",
              # https://en.wikipedia.org/wiki/Havana_Harbor, https://ports.marinelink.com/ports/port/mariel
              "ports": {"Havana": (23.133, -82.3418), "Mariel": (23.0008, -82.7625)},
              # https://en.wikipedia.org/wiki/Jos%C3%A9_Mart%C3%AD_International_Airport, /San_Antonio_de_los_Ba%C3%B1os_Airfield
              "airfields": {"Havana": (22.9892, -82.4092), "San Antonio de los Baños": (22.8717, -82.5094)}},
        # South of the Keys, then north with the Florida Current, by hand from a general chart.
        "lanes": [[(24.4, -83.4), (24.3, -82.5), (24.3, -81.5), (24.4, -80.7), (24.9, -80.2), (25.4, -79.9), (25.8, -79.85), (26.3, -79.85)]],
        "disputed": {},
    },
    {
        "name": "Panama Canal",
        "kind": "trade",
        "box": (7.8, -80.3, 11.3, -75.2),
        # Points A to E of the 1976 Panama–Colombia treaty, Article 1A:
        # https://marineregions.org/documents/PAN-COL1976DM.PDF; the land border to the box's edge by hand.
        "divide": [(7.8, -77.7), (8.6854, -77.3641), (9.15, -77.2167), (9.45, -77.05),
                   (10.4667, -77.25), (11.45, -77.5667)],
        "a": {"real": "Panama",
              # https://en.wikipedia.org/wiki/Crist%C3%B3bal,_Col%C3%B3n, /Coco_Solo
              "ports": {"Cristóbal": (9.35, -79.9), "Coco Solo": (9.3726, -79.8812)},
              # https://en.wikipedia.org/wiki/Enrique_Adolfo_Jim%C3%A9nez_Airport (the old France Field), /Howard_Air_Force_Base
              "airfields": {"France Field": (9.3567, -79.8675), "Howard": (8.915, -79.5994)}},
        "b": {"real": "Colombia",
              # https://ports.marinelink.com/ports/port/cartagena-coctg, https://en.wikipedia.org/wiki/Turbo,_Colombia (town)
              "ports": {"Cartagena": (10.4012, -75.5286), "Turbo": (8.1, -76.7333)},
              "airfields": {"Cartagena": (10.4425, -75.5131)}},  # https://en.wikipedia.org/wiki/Rafael_N%C3%BA%C3%B1ez_International_Airport
        # From the Windward Passage to the Cristóbal breakwater, and Cartagena to Colón outside the San Blas islands,
        # both by hand from a general chart.
        "lanes": [[(11.3, -78.8), (10.8, -79.1), (10.3, -79.4), (9.9, -79.65), (9.6, -79.85), (9.40, -79.92), (9.35, -79.9)],
                  [(10.4012, -75.5286), (10.33, -75.6), (10.25, -75.8), (10.0, -76.6), (9.9, -77.6), (9.85, -78.6), (9.65, -79.4), (9.40, -79.92)]],
        "disputed": {},
    },
    {
        "name": "San Andrés",
        "kind": "flashpoint",
        "box": (11.4, -84.1, 14.8, -79.9),
        # A rough median between Nicaragua and the San Andrés group, by hand; not the 2012 court line.
        "divide": [(11.4, -82.5), (12.5, -82.4), (13.4, -82.15), (14.8, -82.0)],
        "a": {"real": "Nicaragua",
              # https://ports.marinelink.com/ports/port/el-bluff, /puerto-cabezas
              "ports": {"Bluefields": (11.995, -83.6908), "Puerto Cabezas": (14.0226, -83.3819)},
              # https://en.wikipedia.org/wiki/Bluefields_Airport, /Puerto_Cabezas_Airport
              "airfields": {"Bluefields": (11.9908, -83.7742), "Puerto Cabezas": (14.0375, -83.3867)}},
        "b": {"real": "Colombia",
              "ports": {"San Andrés": (12.5833, -81.70)},  # https://ports.marinelink.com/ports/port/san-andres-coadz
              # https://en.wikipedia.org/wiki/Gustavo_Rojas_Pinilla_International_Airport, /El_Embrujo_Airport
              "airfields": {"San Andrés": (12.5833, -81.7111), "Providencia": (13.3569, -81.3583)}},
        # Colón to the Yucatán Channel, east of Providencia and between Quitasueño and Serrana, by hand from a general map.
        "lanes": [[(11.4, -80.85), (12.0, -81.15), (12.6, -81.2), (13.3, -81.05), (13.8, -80.95), (14.3, -80.8), (14.8, -81.0)]],
        # https://en.wikipedia.org/wiki/San_Andr%C3%A9s_(island), /Providencia_Island, /Quita_Sue%C3%B1o_Bank, /Serrana_Bank
        "disputed": {"San Andrés": (12.5478, -81.7189), "Providencia": (13.3489, -81.3747),
                     "Quitasueño Bank": (14.317, -81.167), "Serrana Bank": (14.333, -80.333)},
    },
    {
        "name": "Beagle Channel",
        "kind": "flashpoint",
        "box": (-55.5, -68.9, -54.5, -66.2),
        "cell_km": 8,  # the channel is about 5 km wide
        # The channel's midline by hand, then points A and B of the 1984 Treaty of Peace and Friendship:
        # https://en.wikipedia.org/wiki/Treaty_of_Peace_and_Friendship_of_1984_between_Chile_and_Argentina
        "divide": [(-54.87, -68.9), (-54.87, -68.3), (-54.895, -67.6), (-54.92, -67.2), (-54.98, -66.95),
                   (-55.1217, -66.4167), (-55.1833, -66.0783)],
        "a": {"real": "Argentina",
              "ports": {"Ushuaia": (-54.8095, -68.2835)},  # https://ports.marinelink.com/ports/port/ushuaia
              "airfields": {"Ushuaia": (-54.8228, -68.3042)}},  # https://en.wikipedia.org/wiki/Ushuaia_Aeroclub, the airport until 1995
        "b": {"real": "Chile",
              "ports": {"Puerto Williams": (-54.933, -67.617)},  # https://en.wikipedia.org/wiki/Puerto_Williams
              "airfields": {"Puerto Williams": (-54.9311, -67.6264)}},  # https://en.wikipedia.org/wiki/Guardiamarina_Za%C3%B1artu_Airport
        # Along the channel through Ushuaia to the eastern entrance, by hand from a map.
        "lanes": [[(-54.87, -68.9), (-54.86, -68.5), (-54.8095, -68.2835), (-54.86, -68.0), (-54.89, -67.6),
                   (-54.91, -67.2), (-55.0, -66.6), (-55.1, -66.3)]],
        # https://es.wikipedia.org/wiki/Isla_Picton, /Isla_Lennox, /Isla_Nueva
        "disputed": {"Picton": (-55.0753, -66.8879), "Lennox": (-55.2358, -66.95), "Nueva": (-55.2325, -66.5786)},
    },
    {
        "name": "Falkland Islands",
        "kind": "flashpoint",
        "box": (-55.1, -69.7, -50.7, -57.3),
        # A rough median between Patagonia and West Falkland, by hand; Isla de los Estados is on side a.
        "divide": [(-50.7, -65.0), (-52.0, -64.8), (-53.5, -64.0), (-54.3, -62.5), (-55.1, -61.3)],
        "a": {"real": "Argentina",
              # https://ports.marinelink.com/ports/port/rio-gallegos, /ushuaia
              "ports": {"Río Gallegos": (-51.6141, -69.222), "Ushuaia": (-54.8095, -68.2835)},
              # https://en.wikipedia.org/wiki/Piloto_Civil_Norberto_Fern%C3%A1ndez_International_Airport, /Hermes_Quijada_International_Airport
              "airfields": {"Río Gallegos": (-51.6089, -69.3125), "Río Grande": (-53.7778, -67.7542)}},
        "b": {"real": "United Kingdom",
              "ports": {"Stanley": (-51.6875, -57.8375)},  # https://en.wikipedia.org/wiki/Stanley_Harbour
              # https://en.wikipedia.org/wiki/Port_Stanley_Airport (opened 1979). Mount Pleasant opened in 1985 and is left out.
              "airfields": {"Stanley": (-51.6856, -57.7775)}},
        # North along Patagonia from the Strait of Magellan, and Stanley round East Falkland and west to the strait,
        # both by hand from a general chart.
        "lanes": [[(-52.5, -69.2), (-52.5, -68.3), (-52.3, -67.8), (-51.8, -67.6), (-51.2, -67.6), (-50.7, -67.7)],
                  [(-51.6875, -57.8375), (-51.68, -57.70), (-52.0, -57.9), (-52.6, -59.2), (-52.55, -60.5),
                   (-52.5, -63.0), (-52.45, -66.0), (-52.45, -68.0), (-52.5, -68.6)]],
        "disputed": {"Falkland Islands": (-51.73, -59.22)},  # https://en.wikipedia.org/wiki/Falkland_Islands
    },
    {
        "name": "Gulf of Finland",
        "kind": "flashpoint",
        "box": (58.9, 22.3, 60.95, 30.4),
        # To 26.5 E, the GOFREP central reporting line through the traffic schemes' separation zones:
        # https://mastersguide.fintraffic.fi/sv/node/102. Then the Finland–Russia border in OpenStreetMap.
        "divide": [(59.3636, 22.3), (59.4085, 22.4133), (59.4668, 22.5633), (59.5002, 22.7467), (59.7308, 24.2995),
                   (59.7535, 24.4802), (59.8328, 25.1145), (59.8807, 25.665), (59.9047, 25.8577), (59.9858, 26.5),
                   (60.0833, 26.5), (60.1483, 26.8167), (60.1717, 27.1817), (60.2, 27.2933), (60.255, 27.505),
                   (60.325, 27.618), (60.392, 27.726), (60.442, 27.713), (60.506, 27.773), (60.545, 27.796),
                   (60.61, 27.883), (60.669, 27.991), (60.944, 28.506), (60.95, 28.52)],
        "a": {"real": "Finland",
              # https://en.wikipedia.org/wiki/Port_of_Helsinki, /Kotka (town), /Upinniemi
              "ports": {"Helsinki": (60.1647, 24.9583), "Kotka": (60.4639, 26.9428), "Upinniemi": (60.0292, 24.3583)},
              # https://en.wikipedia.org/wiki/Helsinki_Airport, /Utti_Air_Base
              "airfields": {"Helsinki-Vantaa": (60.3172, 24.9633), "Utti": (60.8964, 26.9381)}},
        "b": {"real": "Soviet Union",
              # https://en.wikipedia.org/wiki/Old_City_Harbour, /Paldiski (town), /Kronstadt
              "ports": {"Tallinn": (59.4444, 24.7667), "Paldiski": (59.35, 24.05), "Kronstadt": (59.9908, 29.7747)},
              # https://en.wikipedia.org/wiki/Tallinn_Airport, /%C3%84mari_Air_Base
              "airfields": {"Tallinn": (59.4133, 24.8325), "Ämari": (59.2622, 24.2186)}},
        # The reporting line to 26.5 E, then by hand between Gogland and Bolshoy Tyuters to Kronstadt.
        "lanes": [[(59.4085, 22.4133), (59.5002, 22.7467), (59.7308, 24.2995), (59.8807, 25.665), (59.9858, 26.5),
                   (59.93, 27.2), (59.94, 27.9), (59.96, 28.7), (60.04, 29.1), (60.0, 29.65)]],
        "disputed": {"Gogland": (60.05, 26.9833)},  # https://en.wikipedia.org/wiki/Gogland
    },
    {
        "name": "Korea Strait",
        "kind": "chokepoint",
        "box": (32.9, 127.85, 35.75, 131.2),
        # Points 4 to 34 of the 1974 Japan–South Korea continental shelf agreement, Article 1:
        # https://faolex.fao.org/docs/pdf/bi-31942.pdf
        "divide": [(33.213, 127.85), (33.2283, 127.86), (33.27, 127.8717), (33.7517, 128.3617), (33.79, 128.425),
                   (33.84, 128.435), (34.1367, 128.6883), (34.2167, 128.7933), (34.3, 128.88), (34.4083, 128.955),
                   (34.4867, 129.0033), (34.5433, 129.0133), (34.6717, 129.0517), (34.8283, 129.2017), (34.8733, 129.2633),
                   (34.95, 129.3617), (34.9767, 129.4217), (35.02, 129.5483), (35.0683, 129.6783), (35.1133, 130.125),
                   (35.1167, 130.2733), (35.3033, 130.3883), (35.5617, 130.5683), (35.705, 130.7117), (35.75, 130.766)],
        "a": {"real": "South Korea",
              # https://en.wikipedia.org/wiki/Port_of_Busan, https://www.wikidata.org/wiki/Q21288596
              "ports": {"Busan": (35.1039, 129.0789), "Jinhae": (35.1481, 128.6338)},
              "airfields": {"Gimhae": (35.1806, 128.9381)}},  # https://www.wikidata.org/wiki/Q483223
        "b": {"real": "Japan",
              # https://en.wikipedia.org/wiki/United_States_Fleet_Activities_Sasebo, /Tsushima,_Nagasaki (town)
              "ports": {"Sasebo": (33.1628, 129.7114), "Izuhara": (34.2, 129.2833)},
              # https://en.wikipedia.org/wiki/Fukuoka_Airport, /Tsuiki_Air_Field
              "airfields": {"Fukuoka": (33.5844, 130.4517), "Tsuiki": (33.685, 131.0403)}},
        # Through the Western Channel between Busan and Tsushima, by hand.
        "lanes": [[(33.3, 127.95), (33.6, 128.3), (33.95, 128.6), (34.3, 128.85), (34.6, 128.95), (34.85, 129.25),
                   (35.1, 129.7), (35.4, 130.2), (35.65, 130.6)]],
        "disputed": {},
    },
    {
        "name": "Northern Limit Line",
        "kind": "flashpoint",
        "box": (36.9, 124.3, 38.9, 127.2),
        # The line as mapped in OpenStreetMap, ways tagged "Northern Limit Line" from
        # https://www.openstreetmap.org/way/367998876; along 38.05 N to the west, to Panmunjom to the east.
        "divide": [(38.0528, 124.3), (38.0528, 124.6314), (38.0028, 124.8481), (37.9329, 124.853), (37.8769, 124.857),
                   (37.7694, 124.8647), (37.6901, 124.9756), (37.6403, 125.0453), (37.5861, 125.2397), (37.652, 125.4234),
                   (37.6847, 125.5147), (37.6931, 125.6647), (37.7175, 125.7481), (37.6611, 126.0147), (37.7153, 126.1092),
                   (37.8432, 126.6895), (37.96, 126.665), (38.1, 127.2)],
        "a": {"real": "North Korea",
              # https://en.wikipedia.org/wiki/Nampo, /Haeju (towns)
              "ports": {"Nampo": (38.7356, 125.4089), "Haeju": (38.0333, 125.7167)},
              # https://www.wikidata.org/wiki/Q4169982, /Q7093842
              "airfields": {"Taetan": (38.1301, 125.243), "Ongjin": (37.931, 125.4151)}},
        "b": {"real": "South Korea",
              "ports": {"Incheon": (37.4601, 126.6249)},  # https://www.wikidata.org/wiki/Q16099490
              # https://en.wikipedia.org/wiki/Gimpo_International_Airport, /Osan_Air_Base
              "airfields": {"Gimpo": (37.5581, 126.7906), "Osan": (37.0906, 127.0297)}},
        # The Incheon approach, and the Nampo approach to the Taedong's mouth, both by hand.
        "lanes": [[(36.95, 125.3), (37.1, 125.7), (37.25, 126.05), (37.35, 126.3), (37.3, 126.4), (37.38, 126.5), (37.45, 126.58)],
                  [(37.3, 124.35), (37.7, 124.5), (38.2, 124.5), (38.5, 124.6), (38.65, 124.95)]],
        # https://en.wikipedia.org/wiki/Yeonpyeongdo, /Baengnyeongdo
        "disputed": {"Yeonpyeong": (37.6667, 125.6964), "Baengnyeong": (37.9667, 124.65)},
    },
    {
        "name": "Taiwan Strait",
        "kind": "flashpoint",
        "box": (22.3, 117.6, 26.4, 122.0),
        # The median line from 27 N 122 E to 23 N 118 E: https://en.wikipedia.org/wiki/Taiwan_Strait
        "divide": [(22.6, 117.6), (23.0, 118.0), (26.4, 121.4)],
        "a": {"real": "China",
              # https://www.wikidata.org/wiki/Q3398592, /Q1374870 (the district)
              "ports": {"Xiamen": (24.5023, 118.0845), "Mawei": (25.9923, 119.4507)},
              # https://www.wikidata.org/wiki/Q17040174 (Fuzhou's airport until 1997),
              # https://en.wikipedia.org/wiki/Xiamen_Gaoqi_International_Airport (opened 1983)
              "airfields": {"Fuzhou Yixu": (26.0044, 119.3125), "Xiamen": (24.5442, 118.1278)}},
        "b": {"real": "Taiwan",
              # https://en.wikipedia.org/wiki/Port_of_Kaohsiung, https://www.wikidata.org/wiki/Q15929181, /Q699334
              "ports": {"Kaohsiung": (22.6133, 120.2792), "Zuoying": (22.6978, 120.2681), "Keelung": (25.131, 121.743)},
              # https://www.wikidata.org/wiki/Q2963771, https://en.wikipedia.org/wiki/Tainan_Airport
              "airfields": {"Ching Chuan Kang": (24.26, 120.62), "Tainan": (22.9503, 120.2056)}},
        # Through the strait's middle, west of Penghu, by hand.
        "lanes": [[(26.3, 121.2), (25.6, 120.5), (25.0, 120.0), (24.4, 119.6), (23.8, 119.2), (23.2, 118.9), (22.5, 118.6)]],
        # https://en.wikipedia.org/wiki/Kinmen, /Penghu
        "disputed": {"Kinmen": (24.44, 118.33), "Penghu": (23.5675, 119.5775)},
    },
    {
        "name": "La Pérouse Strait",
        "kind": "chokepoint",
        "box": (42.6, 140.8, 47.4, 148.3),
        # West of 144.4 E, equally far from both coasts by Natural Earth 1:10m outlines; through the Nemuro and Goyomai
        # straits, the de facto line in OpenStreetMap.
        "divide": [(46.213, 140.8), (46.047, 141.1), (45.833, 141.4), (45.761, 141.7), (45.713, 142.0), (45.661, 142.3),
                   (45.649, 142.6), (45.604, 142.9), (45.429, 143.2), (45.299, 143.5), (45.223, 143.8), (45.187, 144.1),
                   (45.196, 144.4), (44.335, 145.634), (44.11, 145.504), (43.853, 145.25), (43.708, 145.292),
                   (43.508, 145.531), (43.545, 145.692), (43.43, 145.815), (43.36, 145.858), (43.279, 145.898),
                   (43.153, 145.916), (42.6, 146.1)],
        "a": {"real": "Japan",
              # https://en.wikipedia.org/wiki/Wakkanai, /Otaru (towns)
              "ports": {"Wakkanai": (45.4156, 141.6731), "Otaru": (43.1833, 141.0)},
              # https://www.wikidata.org/wiki/Q1368344, /Q3275012
              "airfields": {"Wakkanai": (45.4044, 141.8022), "Chitose": (42.7944, 141.6664)}},
        "b": {"real": "Soviet Union",
              # https://en.wikipedia.org/wiki/Korsakov_(town), /Kholmsk (towns)
              "ports": {"Korsakov": (46.6333, 142.7667), "Kholmsk": (47.05, 142.05)},
              # https://en.wikipedia.org/wiki/Yuzhno-Sakhalinsk_Airport, https://www.wikidata.org/wiki/Q3813687
              "airfields": {"Yuzhno-Sakhalinsk": (46.8869, 142.7219), "Burevestnik": (44.92, 147.6217)}},
        # From the Sea of Japan through the strait, 45.72 N 142.03 E (https://en.wikipedia.org/wiki/La_P%C3%A9rouse_Strait),
        # towards the Kuril passes, by hand.
        "lanes": [[(45.95, 140.85), (45.8, 141.5), (45.72, 142.03), (45.6, 142.6), (45.4, 143.3), (45.2, 144.2),
                   (45.2, 145.3), (45.3, 146.5), (45.5, 148.2)]],
        # https://en.wikipedia.org/wiki/Kunashir, /Iturup, https://www.wikidata.org/wiki/Q1043128, /Q1050542
        "disputed": {"Kunashir": (44.1167, 145.85), "Iturup": (45.0333, 147.6167), "Shikotan": (43.8, 146.75),
                     "Habomai Islands": (43.4833, 146.0167)},
    },
    {
        "name": "Spratly Islands",
        "kind": "archipelago",
        "box": (8.3, 108.7, 12.5, 119.0),
        # Equally far from mainland Vietnam and Palawan by Natural Earth 1:10m outlines, leaving out the Spratlys.
        "divide": [(8.3, 112.652), (8.9, 112.841), (9.5, 113.03), (10.1, 113.22), (10.7, 113.473), (11.3, 113.729),
                   (11.9, 114.035), (12.5, 114.309)],
        "a": {"real": "Vietnam",
              "ports": {"Cam Ranh": (11.8889, 109.175)},  # https://en.wikipedia.org/wiki/Cam_Ranh_Bay (the bay)
              # https://en.wikipedia.org/wiki/Cam_Ranh_International_Airport, /Phan_Rang_Air_Base
              "airfields": {"Cam Ranh": (11.9981, 109.2194), "Phan Rang": (11.6336, 108.9519)}},
        "b": {"real": "Philippines",
              "ports": {"Puerto Princesa": (9.74, 118.744)},  # https://en.wikipedia.org/wiki/Puerto_Princesa (town)
              "airfields": {"Puerto Princesa": (9.7422, 118.759)}},  # https://www.wikidata.org/wiki/Q17512364
        # West of the Spratlys off the Vietnamese shelf, and the Palawan Passage, both by hand.
        "lanes": [[(8.3, 109.6), (9.0, 109.8), (9.8, 110.1), (10.6, 110.3), (11.5, 110.4), (12.5, 110.6)],
                  [(8.3, 116.3), (8.9, 116.8), (9.5, 117.3), (10.0, 117.8), (10.6, 118.2), (11.2, 118.7), (11.8, 119.0)]],
        # https://www.wikidata.org/wiki/Q3273381, https://en.wikipedia.org/wiki/Taiping_Island,
        # https://www.wikidata.org/wiki/Q2232625, https://en.wikipedia.org/wiki/Southwest_Cay, https://www.wikidata.org/wiki/Q1005341
        "disputed": {"Spratly Island": (8.6447, 111.92), "Itu Aba": (10.3769, 114.3658), "Thitu": (11.0522, 114.2833),
                     "Southwest Cay": (11.4294, 114.3314), "Namyit": (10.1817, 114.36)},
    },
]
