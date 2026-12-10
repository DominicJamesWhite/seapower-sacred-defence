"""The invented nation that holds each real coast in the campaign.

A real country keeps the same invented name and flag in every region it appears in. The names come from old or
regional names for the land, so a player can guess the coast without the game naming a real state.

A flag is a design choice, not a real flag: "h" for bands from top to bottom or "v" for bands from left to right,
then each band's colour.
"""

NATIONS = {
    "Albania": ("Illyra", "h #b3261e #1c1c1c #b3261e"),
    "Argentina": ("Platena", "h #7fb2e0 #f4f1e8 #7fb2e0 #f4f1e8"),
    "Chile": ("Valdora", "v #1f3f8c #f4f1e8 #c8102e"),
    "China": ("Cathay", "h #c8102e #e8b923"),
    "Colombia": ("Caldera", "h #e8b923 #1f3f8c #1f3f8c #c8102e"),
    "Cuba": ("Antilla", "v #1f3f8c #f4f1e8 #1f3f8c"),
    "Denmark": ("Jutmark", "v #c8102e #f4f1e8"),
    "Egypt": ("Kemet", "h #1c1c1c #e8b923 #1c1c1c"),
    "Eritrea and Djibouti": ("Danakil", "v #2e7d32 #7fb2e0 #e8b923"),
    "Finland": ("Kalevia", "h #f4f1e8 #1f3f8c #f4f1e8 #f4f1e8"),
    "France": ("Gallia", "h #1f3f8c #f4f1e8 #c8102e"),
    "Greece": ("Achaea", "v #f4f1e8 #2a5caa #f4f1e8"),
    "India": ("Dravida", "v #e8892c #f4f1e8 #2e7d32"),
    "Indonesia": ("Sundara", "v #c8102e #f4f1e8 #c8102e"),
    "Iran": ("Parsa", "h #2e7d32 #e8b923 #c8102e"),
    "Iraq and Kuwait": ("Mesene", "v #1c1c1c #2e7d32 #f4f1e8"),
    "Italy": ("Ausonia", "h #2e7d32 #f4f1e8 #2e7d32"),
    "Japan": ("Yamato", "h #f4f1e8 #c8102e #f4f1e8"),
    "Malaysia and Singapore": ("Langkasuka", "h #1f3f8c #e8b923 #c8102e"),
    "Malaysia": ("Langkasuka", "h #1f3f8c #e8b923 #c8102e"),
    "Morocco": ("Tingitana", "v #2e7d32 #c8102e"),
    "Nicaragua": ("Mosquitia", "v #2a5caa #f4f1e8 #2e7d32"),
    "North Korea": ("Kogurya", "h #c8102e #1f3f8c #c8102e"),
    "Oman and the UAE": ("Magan", "v #c8102e #f4f1e8 #2e7d32"),
    "Panama": ("Darien", "v #f4f1e8 #2a5caa #c8102e #f4f1e8"),
    "Philippines": ("Maharlika", "h #1f3f8c #e8b923 #1f3f8c"),
    "Saudi Arabia": ("Hejaz", "h #2e7d32 #f4f1e8"),
    "South Korea": ("Silla", "h #f4f1e8 #1f3f8c #f4f1e8"),
    "Soviet Union": ("Varangia", "h #f4f1e8 #c8102e #c8102e"),
    "Spain": ("Hesperia", "v #e8b923 #c8102e #e8b923"),
    "Sri Lanka": ("Taprobane", "v #e8892c #8b1a1a #8b1a1a"),
    "Sweden": ("Gothia", "h #2a5caa #e8b923 #2a5caa #2a5caa"),
    "Taiwan": ("Formosa", "h #1f3f8c #f4f1e8 #c8102e #c8102e"),
    "Tunisia": ("Byzacena", "v #c8102e #f4f1e8 #c8102e #c8102e"),
    "Turkey": ("Anatolia", "h #c8102e #f4f1e8 #c8102e #c8102e"),
    "United Kingdom": ("Albion", "v #1f3f8c #c8102e #1f3f8c"),
    "United States": ("Atlantica", "h #1f3f8c #f4f1e8 #c8102e #f4f1e8 #c8102e"),
    "Vietnam": ("Champa", "h #c8102e #e8b923 #c8102e"),
    "Yemen": ("Saba", "h #c8102e #f4f1e8 #2e7d32"),
}
