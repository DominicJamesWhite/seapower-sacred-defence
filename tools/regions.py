"""The regions a campaign can be fought in, besides those written out in places.py.

Each region is a real stretch of sea between two facing coasts, side a and side b. In the campaign each coast is a
fictional nation; "real" names the real country, for reference only.

Sources:
- Military air bases and naval bases: tools/bases.py.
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
              "ports": {"Rota": (36.6208, -6.3316), "Algeciras": (36.136, -5.435), "Málaga": (36.7167, -4.4167)}},
        "b": {"real": "Morocco",
              # https://en.wikipedia.org/wiki/Tangier (town)
              "ports": {"Tangier": (35.7767, -5.8039)}},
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
              "ports": {"Augusta": (37.1822, 15.1975), "Trapani": (38.0142, 12.5073), "Palermo": (38.1306, 13.3647)}},
        "b": {"real": "Tunisia",
              # https://en.wikipedia.org/wiki/Bizerte (town, on the harbour channel), /La_Goulette
              "ports": {"Bizerte": (37.2778, 9.8639), "La Goulette": (36.8181, 10.305)}},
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
              "ports": {"Taranto": (40.4751, 17.2471), "Brindisi": (40.65, 17.96), "Bari": (41.13, 16.85)}},
        "b": {"real": "Albania",
              # https://en.wikipedia.org/wiki/Pasha_Liman_Base, /Port_of_Vlor%C3%AB, /Port_of_Durr%C3%ABs
              "ports": {"Pasha Liman": (40.3239, 19.4192), "Vlorë": (40.4503, 19.4833), "Durrës": (41.3097, 19.4572)}},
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
              "ports": {"Salamis": (37.9736, 23.5333), "Piraeus": (37.9419, 23.6361), "Souda Bay": (35.4963, 24.1476)}},
        "b": {"real": "Turkey",
              # https://en.wikipedia.org/wiki/Port_of_%C4%B0zmir, /Aksaz_Naval_Base (opening date not checked)
              "ports": {"İzmir": (38.4422, 27.1525), "Aksaz": (36.8345, 28.39)}},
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
              "ports": {"Portsmouth": (50.8042, -1.1025), "Dover": (51.1192, 1.3294)}},
        "b": {"real": "France",
              # https://en.wikipedia.org/wiki/Cherbourg_Naval_Base, /Port_of_Boulogne-sur-Mer, /Port_of_Calais
              "ports": {"Cherbourg": (49.6525, -1.6342), "Boulogne": (50.7283, 1.5944), "Calais": (50.9681, 1.8564)}},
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
              "ports": {"Copenhagen": (55.68, 12.6035), "Frederikshavn": (57.4318, 10.5344), "Korsør": (55.3306, 11.1339)}},
        "b": {"real": "Sweden",
              # https://en.wikipedia.org/wiki/Port_of_Gothenburg, /Port_of_Helsingborg, /Malm%C3%B6 (town)
              "ports": {"Gothenburg": (57.7, 11.93), "Helsingborg": (56.0381, 12.694), "Malmö": (55.6048, 13.0051)}},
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
              "ports": {"Hodeidah": (14.8022, 42.9511), "Mokha": (13.3203, 43.25)}},
        "b": {"real": "Eritrea and Djibouti",
              # https://en.wikipedia.org/wiki/Assab (town), /Port_of_Djibouti
              "ports": {"Assab": (13.0167, 42.7333), "Djibouti": (11.6053, 43.1392)}},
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
              "ports": {"Suez": (29.95, 32.55), "Hurghada": (27.2578, 33.8117), "Sharm El Sheikh": (27.915, 34.3275)}},
        "b": {"real": "Saudi Arabia",
              # https://en.wikipedia.org/wiki/Duba,_Saudi_Arabia, /Al-Wajh, /Haql (towns)
              "ports": {"Duba": (27.3493, 35.6962), "Al Wajh": (26.2833, 36.4167), "Haql": (29.2833, 34.9333)}},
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
              "ports": {"Khorramshahr": (30.4394, 48.1817), "Bandar-e Emam Khomeini": (30.5058, 49.0742), "Kharg Island": (29.245, 50.31)}},
        "b": {"real": "Iraq and Kuwait",
              # https://en.wikipedia.org/wiki/Umm_Qasr_Port, /Port_of_Basra, /Shuwaikh_Port
              "ports": {"Umm Qasr": (30.0534, 47.9376), "Basra": (30.3667, 47.80), "Shuwaikh": (29.3525, 47.9253)}},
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
              "ports": {"Thoothukudi": (8.8056, 78.145), "Rameswaram": (9.288, 79.313)}},
        "b": {"real": "Sri Lanka",
              # https://en.wikipedia.org/wiki/Port_of_Colombo, /Trincomalee (town), /Kankesanthurai (town)
              "ports": {"Colombo": (6.9528, 79.8447), "Trincomalee": (8.5667, 81.2333), "Kankesanthurai": (9.8153, 80.0444)}},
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
              "ports": {"Haiphong": (20.8651, 106.6838), "Vinh": (18.6667, 105.6667)}},
        "b": {"real": "China",
              # https://en.wikipedia.org/wiki/Zhanjiang, /Beihai, /Haikou (towns)
              "ports": {"Zhanjiang": (21.2701, 110.3575), "Beihai": (21.481, 109.12), "Haikou": (20.0186, 110.3488)}},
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
              "ports": {"Port Klang": (3.0, 101.4), "Singapore": (1.264, 103.84), "Sembawang": (1.4491, 103.8185)}},
        "b": {"real": "Indonesia",
              # https://en.wikipedia.org/wiki/Dumai, /Batam, /Tanjungpinang (towns)
              "ports": {"Dumai": (1.6667, 101.45), "Batam": (1.13, 104.0531), "Tanjungpinang": (0.9188, 104.4554)}},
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
              "ports": {"Zamboanga": (6.9097, 122.0639), "Jolo": (6.0602, 121.0015)}},
        "b": {"real": "Malaysia",
              # https://ports.marinelink.com/ports/port/sandakan, /tawau
              "ports": {"Sandakan": (5.8464, 118.1175), "Tawau": (4.2497, 117.9051)}},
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
              "ports": {"Key West": (24.556, -81.807), "Miami": (25.7742, -80.1711), "Port Everglades": (26.0861, -80.1153)}},
        "b": {"real": "Cuba",
              # https://en.wikipedia.org/wiki/Havana_Harbor, https://ports.marinelink.com/ports/port/mariel
              "ports": {"Havana": (23.133, -82.3418), "Mariel": (23.0008, -82.7625)}},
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
              "ports": {"Cristóbal": (9.35, -79.9), "Coco Solo": (9.3726, -79.8812)}},
        "b": {"real": "Colombia",
              # https://ports.marinelink.com/ports/port/cartagena-coctg, https://en.wikipedia.org/wiki/Turbo,_Colombia (town)
              "ports": {"Cartagena": (10.4012, -75.5286), "Turbo": (8.1, -76.7333)}},
        # From the Windward Passage to the Cristóbal breakwater, and Cartagena to Colón outside the San Blas islands,
        # both by hand from a general chart.
        "lanes": [[(11.3, -78.8), (10.8, -79.1), (10.3, -79.4), (9.9, -79.65), (9.6, -79.85), (9.40, -79.92), (9.35, -79.9)],
                  [(10.4012, -75.5286), (10.33, -75.6), (10.25, -75.8), (10.0, -76.6), (9.9, -77.6), (9.85, -78.6), (9.65, -79.4), (9.40, -79.92)]],
        "disputed": {},
    },
    {
        "name": "Falkland Islands",
        "kind": "flashpoint",
        "box": (-55.1, -69.7, -50.7, -57.3),
        # A rough median between Patagonia and West Falkland, by hand; Isla de los Estados is on side a.
        "divide": [(-50.7, -65.0), (-52.0, -64.8), (-53.5, -64.0), (-54.3, -62.5), (-55.1, -61.3)],
        "a": {"real": "Argentina",
              # https://ports.marinelink.com/ports/port/rio-gallegos, /ushuaia
              "ports": {"Río Gallegos": (-51.6141, -69.222), "Ushuaia": (-54.8095, -68.2835)}},
        "b": {"real": "United Kingdom",
              "ports": {"Stanley": (-51.6875, -57.8375)}},  # https://en.wikipedia.org/wiki/Stanley_Harbour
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
              "ports": {"Helsinki": (60.1647, 24.9583), "Kotka": (60.4639, 26.9428), "Upinniemi": (60.0292, 24.3583)}},
        "b": {"real": "Soviet Union",
              # https://en.wikipedia.org/wiki/Old_City_Harbour, /Paldiski (town), /Kronstadt
              "ports": {"Tallinn": (59.4444, 24.7667), "Paldiski": (59.35, 24.05), "Kronstadt": (59.9908, 29.7747)}},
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
              "ports": {"Busan": (35.1039, 129.0789), "Jinhae": (35.1481, 128.6338)}},
        "b": {"real": "Japan",
              # https://en.wikipedia.org/wiki/United_States_Fleet_Activities_Sasebo, /Tsushima,_Nagasaki (town)
              "ports": {"Sasebo": (33.1628, 129.7114), "Izuhara": (34.2, 129.2833)}},
        # Through the Western Channel between Busan and Tsushima, by hand.
        "lanes": [[(33.3, 127.95), (33.6, 128.3), (33.95, 128.6), (34.3, 128.85), (34.6, 128.95), (34.85, 129.25),
                   (35.1, 129.7), (35.4, 130.2), (35.65, 130.6)]],
        "disputed": {},
    },
    {
        "name": "Taiwan Strait",
        "kind": "flashpoint",
        "box": (22.3, 117.6, 26.4, 122.0),
        # The median line from 27 N 122 E to 23 N 118 E: https://en.wikipedia.org/wiki/Taiwan_Strait
        "divide": [(22.6, 117.6), (23.0, 118.0), (26.4, 121.4)],
        "a": {"real": "China",
              # https://www.wikidata.org/wiki/Q3398592, /Q1374870 (the district)
              "ports": {"Xiamen": (24.5023, 118.0845), "Mawei": (25.9923, 119.4507)}},
        "b": {"real": "Taiwan",
              # https://en.wikipedia.org/wiki/Port_of_Kaohsiung, https://www.wikidata.org/wiki/Q15929181, /Q699334
              "ports": {"Kaohsiung": (22.6133, 120.2792), "Zuoying": (22.6978, 120.2681), "Keelung": (25.131, 121.743)}},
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
              "ports": {"Wakkanai": (45.4156, 141.6731), "Otaru": (43.1833, 141.0)}},
        "b": {"real": "Soviet Union",
              # https://en.wikipedia.org/wiki/Korsakov_(town), /Kholmsk (towns)
              "ports": {"Korsakov": (46.6333, 142.7667), "Kholmsk": (47.05, 142.05)}},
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
              "ports": {"Cam Ranh": (11.8889, 109.175)}},  # https://en.wikipedia.org/wiki/Cam_Ranh_Bay (the bay)
        "b": {"real": "Philippines",
              "ports": {"Puerto Princesa": (9.74, 118.744)}},  # https://en.wikipedia.org/wiki/Puerto_Princesa (town)
        # West of the Spratlys off the Vietnamese shelf, and the Palawan Passage, both by hand.
        "lanes": [[(8.3, 109.6), (9.0, 109.8), (9.8, 110.1), (10.6, 110.3), (11.5, 110.4), (12.5, 110.6)],
                  [(8.3, 116.3), (8.9, 116.8), (9.5, 117.3), (10.0, 117.8), (10.6, 118.2), (11.2, 118.7), (11.8, 119.0)]],
        # https://www.wikidata.org/wiki/Q3273381, https://en.wikipedia.org/wiki/Taiping_Island,
        # https://www.wikidata.org/wiki/Q2232625, https://en.wikipedia.org/wiki/Southwest_Cay, https://www.wikidata.org/wiki/Q1005341
        "disputed": {"Spratly Island": (8.6447, 111.92), "Itu Aba": (10.3769, 114.3658), "Thitu": (11.0522, 114.2833),
                     "Southwest Cay": (11.4294, 114.3314), "Namyit": (10.1817, 114.36)},
    },
    {
        "name": "GIUK Gap",
        "kind": "chokepoint",
        "box": (57.2, -23.2, 65.4, -1.0),
        # Across the Iceland–Faroe–Shetland ridge by hand.
        "divide": [(57.2, -16.0), (59.5, -13.0), (61.5, -10.0), (63.2, -7.0), (65.4, -4.0)],
        "a": {"real": "United Kingdom",
              # https://en.wikipedia.org/wiki/Scapa_Flow, /Stornoway, /Lerwick
              "ports": {"Kirkwall": (58.9811, -2.9597), "Stornoway": (58.2094, -6.3849), "Lerwick": (60.1553, -1.1450)}},
        "b": {"real": "Iceland",
              # https://en.wikipedia.org/wiki/Reykjav%C3%ADk, /Keflav%C3%ADk, /Sey%C3%B0isfj%C3%B6r%C3%B0ur
              "ports": {"Reykjavík": (64.1500, -21.9333), "Keflavík": (64.0003, -22.5624), "Seyðisfjörður": (65.2598, -14.0101)}},
        # North Atlantic passage through the Faroe–Shetland Channel, by hand.
        "lanes": [[(57.2, -11.5), (58.8, -9.0), (60.2, -6.5), (61.4, -4.0), (63.2, -2.5), (65.4, -1.5)]],
        # https://en.wikipedia.org/wiki/Faroe_Islands
        "disputed": {"Faroe Islands": (62.0107, -6.7741)},
    },
    {
        "name": "North Sea",
        "kind": "trade",
        "box": (55.0, -3.8, 61.5, 8.2),
        # Approximate UK–Norway median line along 1°–2° E, by hand.
        "divide": [(55.0, 2.5), (56.5, 2.2), (58.0, 1.8), (59.5, 1.5), (61.5, 1.7)],
        "a": {"real": "United Kingdom",
              # https://en.wikipedia.org/wiki/Rosyth_Dockyard, /Port_of_Aberdeen, /Port_of_Leith
              "ports": {"Rosyth": (56.0225, -3.4394), "Aberdeen": (57.1453, -2.0833), "Leith": (55.9806, -3.1778)}},
        "b": {"real": "Norway",
              # https://en.wikipedia.org/wiki/Haakonsvern, /Port_of_Stavanger, /Kristiansand
              "ports": {"Bergen": (60.3913, 5.3221), "Stavanger": (58.9700, 5.7331), "Kristiansand": (58.1467, 7.9956)}},
        # Main north–south North Sea trunk route and east–west Scotland–Norway crossing, by hand.
        "lanes": [[(55.0, 1.5), (56.5, 1.8), (58.0, 2.0), (59.5, 2.5), (61.5, 3.0)],
                  [(55.0, 4.5), (56.5, 4.2), (58.0, 4.0), (59.5, 4.2), (61.5, 4.5)]],
        "disputed": {},
    },
    {
        "name": "Baltic Sea",
        "kind": "flashpoint",
        "box": (54.2, 13.5, 59.6, 23.4),
        # Mid-Baltic median line east of Gotland and Bornholm, by hand.
        "divide": [(54.2, 16.5), (55.2, 17.5), (56.5, 19.2), (57.8, 19.8), (59.0, 20.5), (59.6, 21.0)],
        "a": {"real": "Sweden",
              # https://en.wikipedia.org/wiki/Musk%C3%B6_naval_base, /Karlskrona_Naval_Base, /Visby
              "ports": {"Muskö": (58.9917, 18.1700), "Karlskrona": (56.1612, 15.5869), "Visby": (57.6348, 18.2948)}},
        "b": {"real": "Soviet Union",
              # https://en.wikipedia.org/wiki/Baltiysk, /Liep%C4%81ja, /Klaip%C4%97da
              "ports": {"Baltiysk": (54.6444, 19.8931), "Liepāja": (56.5489, 20.9964), "Ventspils": (57.3956, 21.5414)}},
        # Main Baltic Sea shipping trunk past Bornholm and Gotland, by hand.
        "lanes": [[(54.8, 13.5), (55.2, 15.3), (56.0, 17.0), (57.2, 19.3), (58.5, 20.2), (59.6, 21.3)]],
        # https://en.wikipedia.org/wiki/Gotland, /Bornholm
        "disputed": {"Gotland": (57.5000, 18.5000), "Bornholm": (55.1333, 14.9167)},
    },
    {
        "name": "Black Sea",
        "kind": "flashpoint",
        "box": (40.5, 28.5, 46.7, 39.0),
        # Mid-Black Sea east–west median line between Crimea/Caucasus and Anatolia, by hand.
        "divide": [(42.2, 28.5), (42.8, 30.5), (43.1, 33.0), (43.1, 35.5), (42.7, 38.0), (42.4, 39.0)],
        "a": {"real": "Soviet Union",
              # https://en.wikipedia.org/wiki/Sevastopol, /Port_of_Odesa, /Port_of_Novorossiysk
              "ports": {"Sevastopol": (44.6167, 33.5254), "Odesa": (46.4897, 30.7497), "Novorossiysk": (44.7230, 37.7819)}},
        "b": {"real": "Turkey",
              # https://en.wikipedia.org/wiki/Karadeniz_Ere%C4%9Fli, /Port_of_Samsun, /Sinop,_Turkey
              "ports": {"Ereğli": (41.2833, 31.4167), "Samsun": (41.2928, 36.3400), "Sinop": (42.0231, 35.1531)}},
        # Bosporus to Odesa and Bosporus to Novorossiysk across the Black Sea, by hand.
        "lanes": [[(41.25, 29.12), (42.3, 29.5), (43.6, 30.1), (45.0, 30.5), (46.4, 30.8)],
                  [(41.25, 29.12), (42.0, 31.0), (42.8, 33.5), (43.6, 35.8), (44.6, 37.7)]],
        # https://en.wikipedia.org/wiki/Snake_Island_(Ukraine)
        "disputed": {"Snake Island": (45.2550, 30.2042)},
    },
    {
        "name": "Gulf of Sidra",
        "kind": "flashpoint",
        "box": (31.0, 11.8, 38.2, 21.5),
        # Mid-Central Mediterranean line south of Malta and Lampedusa, by hand.
        "divide": [(34.7, 11.8), (34.6, 14.5), (34.5, 17.5), (34.4, 21.5)],
        "a": {"real": "Italy",
              # https://en.wikipedia.org/wiki/Port_of_Augusta, /Port_of_Catania, /Port_of_Messina
              "ports": {"Augusta": (37.2500, 15.2170), "Catania": (37.4922, 15.0931), "Messina": (38.1938, 15.5540)}},
        "b": {"real": "Libya",
              # https://en.wikipedia.org/wiki/Port_of_Tripoli, /Port_of_Benghazi, /Misrata
              "ports": {"Tripoli": (32.9000, 13.1900), "Benghazi": (32.1167, 20.0667), "Misrata": (32.3753, 15.2167)}},
        # Strait of Sicily to Eastern Mediterranean trunk route past Malta, by hand.
        "lanes": [[(36.3, 11.8), (35.9, 13.8), (35.5, 15.8), (35.1, 18.5), (34.8, 21.5)]],
        # https://en.wikipedia.org/wiki/Lampedusa
        "disputed": {"Lampedusa": (35.5150, 12.5800)},
    },
    {
        "name": "Sea of Japan",
        "kind": "flashpoint",
        "box": (35.2, 129.5, 43.5, 140.5),
        # Central Sea of Japan median line, by hand.
        "divide": [(37.5, 129.5), (38.5, 131.5), (39.5, 134.0), (40.8, 136.5), (42.5, 138.8), (43.5, 139.8)],
        "a": {"real": "Soviet Union",
              # https://en.wikipedia.org/wiki/Vladivostok, /Port_of_Nakhodka
              "ports": {"Vladivostok": (43.1155, 131.8855), "Nakhodka": (42.8138, 132.8935)}},
        "b": {"real": "Japan",
              # https://en.wikipedia.org/wiki/Maizuru_Naval_District, /Port_of_Niigata, /Kanazawa
              "ports": {"Maizuru": (35.4744, 135.3881), "Niigata": (37.9533, 139.0706), "Kanazawa": (36.6114, 136.6056)}},
        # Korea Strait to Tsugaru Strait through the Sea of Japan, by hand.
        "lanes": [[(35.2, 130.5), (36.8, 132.5), (38.5, 135.0), (40.2, 137.8), (41.5, 140.2)]],
        # https://en.wikipedia.org/wiki/Liancourt_Rocks, /Ulleungdo
        "disputed": {"Liancourt Rocks": (37.2422, 131.8669), "Ulleungdo": (37.5000, 130.8667)},
    },
    {
        "name": "East China Sea",
        "kind": "flashpoint",
        "box": (25.5, 119.5, 32.0, 129.5),
        # Approximate median line between the Chinese mainland and the Ryukyu Islands, by hand.
        "divide": [(25.5, 122.8), (27.0, 124.2), (28.5, 125.5), (30.0, 126.5), (32.0, 127.5)],
        "a": {"real": "China",
              # https://en.wikipedia.org/wiki/Zhoushan, /Port_of_Ningbo-Zhoushan, /Port_of_Shanghai
              "ports": {"Zhoushan": (30.0100, 122.1000), "Ningbo": (29.9600, 121.7200), "Shanghai": (31.3800, 121.5000)}},
        "b": {"real": "Japan",
              # https://en.wikipedia.org/wiki/White_Beach_Naval_Facility, /Port_of_Naha, /Amami_%C5%8Cshima
              "ports": {"White Beach": (26.2981, 127.9161), "Naha": (26.2167, 127.6667), "Naze": (28.3781, 129.4939)}},
        # Shanghai/Taiwan Strait to Japan and Korea across the East China Sea, by hand.
        "lanes": [[(25.5, 121.5), (27.2, 123.0), (29.0, 124.8), (30.5, 126.5), (32.0, 128.2)]],
        # https://en.wikipedia.org/wiki/Senkaku_Islands
        "disputed": {"Senkaku Islands": (25.7447, 123.4750)},
    },
    {
        "name": "Yellow Sea",
        "kind": "trade",
        "box": (33.0, 119.0, 39.2, 127.5),
        # Central Yellow Sea median line, by hand.
        "divide": [(33.0, 124.0), (34.5, 123.8), (36.0, 123.6), (37.5, 123.8), (39.2, 124.2)],
        "a": {"real": "China",
              # https://en.wikipedia.org/wiki/Port_of_Qingdao, /Port_of_Dalian, /Yantai
              "ports": {"Qingdao": (36.0667, 120.3167), "Dalian": (38.9200, 121.6500), "Yantai": (37.5500, 121.3900)}},
        "b": {"real": "South Korea",
              # https://en.wikipedia.org/wiki/Mokpo, /Port_of_Incheon, /Jeju_City
              "ports": {"Mokpo": (34.7700, 126.3800), "Incheon": (37.4601, 126.6249), "Jeju": (33.5269, 126.5397)}},
        # Southern Yellow Sea approach north to Bohai and Incheon, by hand.
        "lanes": [[(33.0, 123.5), (34.8, 123.2), (36.5, 123.0), (38.0, 122.4), (38.8, 121.5)],
                  [(33.0, 125.0), (34.5, 125.3), (36.0, 125.5), (37.2, 126.1), (37.45, 126.58)]],
        # https://en.wikipedia.org/wiki/Baengnyeongdo
        "disputed": {"Baengnyeong": (37.9667, 124.6500)},
    },
    {
        "name": "Arabian Sea",
        "kind": "trade",
        "box": (18.5, 62.0, 25.6, 73.2),
        # Sir Creek border and median line southwest into the Arabian Sea, by hand.
        "divide": [(25.6, 70.0), (24.4, 68.8), (23.7, 68.1), (22.5, 67.2), (20.8, 65.8), (18.5, 64.0)],
        "a": {"real": "Pakistan",
              # https://en.wikipedia.org/wiki/Port_of_Karachi, /Gwadar_Port, /Port_Qasim
              "ports": {"Karachi": (24.8400, 66.9800), "Gwadar": (25.1200, 62.3300), "Port Qasim": (24.7800, 67.3500)}},
        "b": {"real": "India",
              # https://en.wikipedia.org/wiki/Mumbai_Port, /Okha,_India, /Kandla_Port
              "ports": {"Mumbai": (18.9200, 72.8400), "Okha": (22.4700, 69.0800), "Kandla": (23.0000, 70.2200)}},
        # Gulf of Oman tanker route southeast across the Arabian Sea towards India and Asia, by hand.
        "lanes": [[(24.2, 62.0), (23.2, 64.5), (21.8, 67.0), (20.2, 69.5), (18.5, 71.5)]],
        "disputed": {},
    },
    {
        "name": "Coral Sea",
        "kind": "archipelago",
        "box": (-19.4, 145.0, -9.2, 154.5),
        # Coral Sea median line south of New Guinea and the Louisiades, by hand.
        "divide": [(-12.5, 145.0), (-13.2, 147.5), (-13.8, 150.5), (-14.5, 153.0), (-15.0, 154.5)],
        "a": {"real": "Australia",
              # https://en.wikipedia.org/wiki/HMAS_Cairns_(naval_base), /Port_of_Townsville
              "ports": {"Cairns": (-16.9300, 145.7800), "Townsville": (-19.2500, 146.8300)}},
        "b": {"real": "Papua New Guinea",
              # https://en.wikipedia.org/wiki/Port_Moresby, /Alotau
              "ports": {"Port Moresby": (-9.4700, 147.1500), "Alotau": (-10.3150, 150.4570)}},
        # Coral Sea route from Queensland north past the Louisiade Archipelago, by hand.
        "lanes": [[(-19.4, 149.5), (-17.5, 150.5), (-15.0, 151.8), (-12.5, 153.2), (-9.2, 154.2)]],
        # https://en.wikipedia.org/wiki/Tagula_Island, /Willis_Island_(Coral_Sea)
        "disputed": {"Tagula": (-11.4833, 153.4333), "Willis Island": (-16.2881, 149.9650)},
    },
]
