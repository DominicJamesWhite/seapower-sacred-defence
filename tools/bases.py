"""Each side's military air bases and main naval base in 1985, for every place. Sources and evidence for each site are in
tools/research/military-bases.md.

- "air": military air bases inside the place's box. A base counts when a source dates military use to 1985, or shows
  use both before and after 1985. A base sharing a runway with a civil airport counts when a named military unit flew
  from it. Civil airports never count.
- "naval": the side's main naval base inside the box, or None where it lies outside. A base that sources name as a
  base counts even where its 1985 date is unconfirmed.

places.py places more air bases where a side has fewer than MIN_AIR_BASES, and places a naval base where there is none.
"""

# One raid should not ground a side's whole air arm. A design choice.
MIN_AIR_BASES = 2

BASES = {
    "Strait of Hormuz": {
        "a": {"naval": ("Bandar Abbas naval base", (27.1417, 56.2053)),
              "air": {"Bandar Abbas air base": (27.2181, 56.3778), "Havadarya": (27.1583, 56.1725)}},
        "b": {"naval": None,
              "air": {"Al Dhafra": (24.2482, 54.5477), "Bateen": (24.4271, 54.4599), "Khasab": (26.1710, 56.2406)}},
    },
    "Strait of Gibraltar": {
        "a": {"naval": ("Rota", (36.6208, -6.3316)), "air": {"Rota": (36.6452, -6.3495)}},
        "b": {"naval": ("Tangier naval base", (35.7767, -5.8039)), "air": {}},
    },
    "Strait of Sicily": {
        "a": {"naval": ("Augusta", (37.2500, 15.2170)),
              "air": {"Sigonella": (37.4017, 14.9222), "Comiso": (36.9917, 14.6069), "Trapani-Birgi": (37.9119, 12.4933),
                      "Pantelleria": (36.8164, 11.9686)}},
        "b": {"naval": ("Bizerte", (37.2778, 9.8639)), "air": {"Bizerte Sidi Ahmed": (37.2434, 9.7864)}},
    },
    "Strait of Otranto": {
        "a": {"naval": ("Taranto", (40.4751, 17.2471)),
              "air": {"Gioia del Colle": (40.7642, 16.9333), "Lecce-Galatina": (40.2392, 18.1331),
                      "Brindisi Casale": (40.6575, 17.9469), "Taranto-Grottaglie": (40.5175, 17.4031)}},
        "b": {"naval": ("Pasha Liman", (40.3239, 19.4192)),
              "air": {"Kuçovë": (40.7719, 19.9019), "Rinas": (41.4147, 19.7206), "Gjadër": (41.8952, 19.5987),
                      "Farkë": (41.3150, 19.8833)}},
    },
    "Aegean Sea": {
        "a": {"naval": ("Salamis", (37.9736, 23.5333)),
              "air": {"Elefsis": (38.0681, 23.5539), "Tanagra": (38.3398, 23.5650), "Dekelia": (38.1094, 23.7842),
                      "Megara": (37.9811, 23.3654), "Souda": (35.5317, 24.1497), "Kasteli": (35.1934, 25.3281),
                      "Maritsa": (36.3844, 28.1178)}},
        "b": {"naval": ("İzmir", (38.4244, 27.1322)),
              "air": {"Çiğli": (38.5128, 27.0100), "Gaziemir": (38.3191, 27.1594), "Balıkesir": (39.6194, 27.9261),
                      "Bandırma": (40.3178, 27.9772), "Akhisar": (38.8089, 27.8339)}},
    },
    "Strait of Dover": {
        "a": {"naval": ("Portsmouth", (50.8042, -1.1025)),
              "air": {"Manston": (51.3480, 1.3500), "Odiham": (51.2342, -0.9428), "Northolt": (51.5531, -0.4183),
                      "Lyneham": (51.5053, -1.9933), "Greenham Common": (51.3786, -1.2822),
                      "Boscombe Down": (51.1575, -1.7469), "Farnborough": (51.2753, -0.7775),
                      "Lee-on-Solent": (50.8150, -1.2044), "Portland": (50.5689, -2.4506),
                      "Middle Wallop": (51.1489, -1.5700), "Netheravon": (51.2453, -1.7589)}},
        # Creil closed on 1 July 1985.
        "b": {"naval": ("Cherbourg", (49.6525, -1.6342)),
              "air": {"Évreux-Fauville": (49.0286, 1.2197), "Villacoublay": (48.7731, 2.1997)}},
    },
    "Danish Straits": {
        "a": {"naval": ("Holmen", (55.6800, 12.6035)),
              "air": {"Værløse": (55.7672, 12.3433), "Aalborg": (57.0928, 9.8492), "Tirstrup": (56.3042, 10.6192)}},
        "b": {"naval": ("Nya Varvet", (57.6850, 11.8911)),
              "air": {"Ängelholm": (56.2961, 12.8472), "Ljungbyhed": (56.0828, 13.2125)}},
    },
    "Gulf of Finland": {
        "a": {"naval": ("Upinniemi", (60.0292, 24.3583)), "air": {"Utti": (60.8964, 26.9381)}},
        "b": {"naval": ("Kronstadt", (59.9908, 29.7747)),
              "air": {"Ämari": (59.2622, 24.2186), "Tapa": (59.2350, 25.9517), "Haapsalu": (58.9117, 23.4883),
                      "Levashovo": (60.0867, 30.1933), "Gorelovo": (59.7682, 30.0629), "Siversky": (59.3567, 30.0367)}},
    },
    "Bab el-Mandeb": {
        "a": {"naval": ("Hodeidah naval base", (14.8022, 42.9511)),
              "air": {"Hodeidah air base": (14.7530, 42.9763), "Taiz air base": (13.6858, 44.1392)}},
        "b": {"naval": ("Assab naval base", (13.0167, 42.7333)), "air": {"Air Base 188": (11.5469, 43.1514)}},
    },
    "Gulf of Suez and Strait of Tiran": {
        "a": {"naval": ("Safaga", (26.7575, 33.9367)), "air": {"Kibrit": (30.2458, 32.4900)}},
        "b": {"naval": None, "air": {"King Faisal Air Base": (28.3731, 36.6214)}},
    },
    "Shatt al-Arab": {
        # Khorramshahr naval base was closed by war damage from 1980.
        "a": {"naval": None, "air": {"Omidiyeh": (30.8352, 49.5349)}},
        "b": {"naval": ("Umm Qasr", (30.0168, 47.9493)),
              "air": {"Shaibah": (30.4261, 47.6428), "Ali Al Salem": (29.3469, 47.5201),
                      "Ahmad al-Jaber": (28.9348, 47.7919)}},
    },
    "Palk Strait": {
        "a": {"naval": None, "air": {"Ramnad": (9.3251, 78.9715)}},
        "b": {"naval": ("Trincomalee dockyard", (8.5524, 81.2379)),
              "air": {"China Bay": (8.5392, 81.1813), "Palaly": (9.7923, 80.0701), "Vavuniya": (8.7410, 80.4978),
                      "Anuradhapura": (8.3015, 80.4285), "Hingurakgoda": (8.0498, 80.9814),
                      "Sigiriya": (7.9567, 80.7285)}},
    },
    "Gulf of Tonkin": {
        "a": {"naval": ("Haiphong naval base", (20.8651, 106.6838)),
              "air": {"Kép": (21.3897, 106.2525), "Gia Lâm": (21.0410, 105.8860), "Phúc Yên": (21.2211, 105.8072)}},
        "b": {"naval": ("Zhanjiang naval base", (21.1667, 110.4000)),
              "air": {"Suixi": (21.3958, 110.2000), "Lingshui": (18.4963, 109.9881)}},
    },
    "Strait of Malacca": {
        "a": {"naval": ("Brani", (1.2567, 103.8330)),
              "air": {"Tengah": (1.3875, 103.7083), "Paya Lebar": (1.3603, 103.9094), "Sembawang": (1.4253, 103.8128),
                      "Changi West": (1.3763, 103.9832), "Sungai Besi": (3.1114, 101.7028)}},
        "b": {"naval": ("Tanjungpinang naval base", (0.9188, 104.4554)), "air": {}},
    },
    "Sulu and Celebes Seas": {
        "a": {"naval": ("Zamboanga naval station", (6.9179, 122.0412)), "air": {"Edwin Andrews": (6.9225, 122.0597)}},
        "b": {"naval": ("Sri Tawau", (4.2583, 117.8944)), "air": {}},
    },
    "Florida Straits": {
        "a": {"naval": ("Key West naval station", (24.5560, -81.8070)),
              "air": {"Key West naval air station": (24.5758, -81.6889), "Homestead": (25.4883, -80.3836)}},
        "b": {"naval": ("Mariel", (22.9936, -82.7539)),
              "air": {"San Antonio de los Baños": (22.8717, -82.5094), "Playa Baracoa": (23.0328, -82.5794)}},
    },
    "Panama Canal": {
        "a": {"naval": ("Rodman", (8.9522, -79.5731)),
              "air": {"Howard": (8.9150, -79.5994), "Río Hato": (8.3758, -80.1278)}},
        "b": {"naval": ("Cartagena naval base", (10.4117, -75.5486)), "air": {}},
    },
    "San Andrés": {
        "a": {"naval": ("Puerto Cabezas naval base", (14.0281, -83.3808)),
              "air": {"Puerto Cabezas air base": (14.0472, -83.3867)}},
        "b": {"naval": ("San Andrés naval base", (12.5478, -81.7189)), "air": {}},
    },
    "Beagle Channel": {
        "a": {"naval": ("Ushuaia naval base", (-54.8028, -68.2972)),
              "air": {"Ushuaia naval air base": (-54.8228, -68.3042)}},
        "b": {"naval": ("Puerto Williams", (-54.9330, -67.6170)), "air": {}},
    },
    "Falkland Islands": {
        "a": {"naval": ("Ushuaia naval base", (-54.8028, -68.2972)),
              "air": {"Río Gallegos": (-51.6088, -69.3089), "Río Grande": (-53.7777, -67.7494),
                      "Ushuaia naval air base": (-54.8228, -68.3042)}},
        "b": {"naval": ("Mare Harbour", (-51.8992, -58.4559)),
              "air": {"Mount Pleasant": (-51.8228, -58.4472), "Stanley": (-51.6856, -57.7775)}},
    },
    "Korea Strait": {
        "a": {"naval": ("Jinhae", (35.1333, 128.6333)),
              "air": {"Gimhae": (35.1794, 128.9383), "Sacheon": (35.0885, 128.0704)}},
        "b": {"naval": ("Sasebo", (33.1621, 129.7124)),
              "air": {"Tsuiki": (33.6850, 131.0403), "Ashiya": (33.8814, 130.6517), "Ōmura": (32.9299, 129.9325),
                      "Ozuki": (34.0469, 131.0522), "Metabaru": (33.3253, 130.4136)}},
    },
    "Northern Limit Line": {
        "a": {"naval": ("Haeju", (38.0333, 125.7167)), "air": {"Taetan": (38.1311, 125.2332)}},
        "b": {"naval": ("Incheon naval station", (37.4833, 126.6333)),
              "air": {"Osan": (37.0906, 127.0297), "Suwon": (37.2386, 127.0069), "Seoul Air Base": (37.4458, 127.1139),
                      "Desiderio": (36.9607, 127.0336)}},
    },
    "Taiwan Strait": {
        "a": {"naval": ("Xiamen naval base", (24.4500, 118.0667)),
              "air": {"Fuzhou Yixu": (26.0039, 119.3128), "Longtian": (25.5728, 119.4600), "Huian": (25.0261, 118.8070),
                      "Zhangzhou": (24.5615, 117.6564)}},
        "b": {"naval": ("Zuoying", (22.7044, 120.2800)),
              "air": {"Ching Chuan Kang": (24.2600, 120.6200), "Tainan": (22.9503, 120.2056),
                      "Pingtung": (22.6722, 120.4617), "Gangshan": (22.7825, 120.2630), "Chiayi": (23.4631, 120.3906),
                      "Hsinchu": (24.8181, 120.9392), "Taoyuan": (25.0500, 121.2330), "Chiashan": (24.0231, 121.6178),
                      "Magong": (23.5667, 119.6300), "Shang-yi": (24.4278, 118.3592)}},
    },
    "La Pérouse Strait": {
        # Yoichi, the nearest naval unit, lies just outside the box.
        "a": {"naval": None,
              "air": {"Chitose": (42.7944, 141.6664), "Okadama": (43.1175, 141.3814), "Tokachi": (42.8903, 143.1583),
                      "Asahikawa": (43.7947, 142.3658)}},
        "b": {"naval": ("Korsakov", (46.6330, 142.7670)),
              "air": {"Sokol": (47.2617, 142.7683), "Burevestnik": (44.9200, 147.6217), "Korsakov air base": (46.7092, 142.8694)}},
    },
    "Spratly Islands": {
        "a": {"naval": ("Cam Ranh", (11.9981, 109.2194)),
              "air": {"Cam Ranh air base": (11.9981, 109.2194), "Phan Rang": (11.6336, 108.9519),
                      "Nha Trang": (12.2275, 109.1928), "Spratly Island": (8.6447, 111.9200)}},
        "b": {"naval": ("Puerto Princesa naval station", (9.7400, 118.7440)),
              "air": {"Antonio Bautista": (9.7442, 118.7589), "Rancudo": (11.0522, 114.2833)}},
    },
}
