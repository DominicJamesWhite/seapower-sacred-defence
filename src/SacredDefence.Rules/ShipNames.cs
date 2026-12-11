using System;
using System.Collections.Generic;
using System.Linq;

namespace SacredDefence;

/// <summary>
/// The names navies give their ships. Each invented nation has its own list, of old heroes, peoples, rivers, mountains,
/// winds and beasts of its land. A nation that runs out takes names from the common list, then names its ships a second time,
/// with II after the name. The names are a design choice.
/// </summary>
public static class ShipNames
{
    static readonly Dictionary<string, string> Lists = new Dictionary<string, string>
    {
        ["Illyra"] = "Teuta,Bardylis,Agron,Gentius,Pleuratus,Glaucias,Scerdilaidas,Dardan,Taulant,Labeates,Enchele,Drin,Vjosa,Shala,Korab,Tomorr,Zana,Kulshedra,Shqiponja,Bora",
        ["Platena"] = "Pampero,Sudestada,Zonda,Pampa,Quebracho,Ceibo,Ombu,Aconcagua,Lanin,Iguazu,Parana,Bermejo,Puma,Yaguarete,Condor,Hornero,Gaucho,Querandi,Tehuelche,Cardon",
        ["Valdora"] = "Lautaro,Caupolican,Galvarino,Colo Colo,Fresia,Tucapel,Janequeo,Huemul,Copihue,Araucaria,Osorno,Llaima,Villarrica,Atacama,Biobio,Elqui,Maule,Caleuche,Trauco,Pillan",
        ["Cathay"] = "Azure Dragon,Vermilion Bird,White Tiger,Black Tortoise,Qilin,Phoenix,Kunlun,Taishan,Huashan,Hengshan,Songshan,Yangtze,Huai,Jialing,Nezha,Houyi,Kuafu,Jingwei,Pangu,Mulan,Dongting,Poyang,Great Wall",
        ["Caldera"] = "Nevado,Galeras,Tolima,Sierra Nevada,Magdalena,Cauca,Atrato,Guajira,Tayrona,Muisca,Quimbaya,Calima,El Dorado,Bachue,Bochica,Jaguar,Anaconda,Caiman,Orquidea,Frailejon",
        ["Antilla"] = "Hatuey,Guama,Anacaona,Caonabo,Siboney,Yumuri,Almendares,Cauto,Turquino,Escambray,Ceiba,Palma Real,Tocororo,Zunzun,Caguama,Manjuari,Huracan,Centella,Mambi,Guanahani",
        ["Jutmark"] = "Dannebrog,Holger,Skjold,Niels Juel,Absalon,Valdemar,Gorm,Thyra,Freja,Heimdal,Nidhug,Havfruen,Svanen,Falken,Delfinen,Nordkaperen,Springeren,Limfjord,Skagen,Vedel",
        ["Kemet"] = "Narmer,Djoser,Sneferu,Ahmose,Hatshepsut,Thutmose,Horemheb,Seti,Merneptah,Taharqa,Horus,Sobek,Sekhmet,Bastet,Anubis,Khnum,Wadjet,Nekhbet,Memphis,Pelusium,Avaris,Apep",
        ["Danakil"] = "Afar,Dahlak,Massawa,Zula,Adulis,Punt,Tadjoura,Ghoubbet,Assal,Dubbi,Nabro,Alid,Ardoukoba,Awash,Barka,Anseba,Oryx,Kudu,Caracal,Samoom",
        ["Kalevia"] = "Vainamoinen,Ilmarinen,Lemminkainen,Louhi,Kullervo,Ahti,Tapio,Vellamo,Otso,Iku-Turso,Sampo,Karjala,Hame,Turunmaa,Uusimaa,Saimaa,Paijanne,Hurja,Tuima,Tuisku,Myrsky",
        ["Gallia"] = "Vercingetorix,Brennus,Ambiorix,Commius,Dumnorix,Durandal,Roland,Olivier,Oriflamme,Mistral,Tramontane,Garonne,Dordogne,Cevennes,Vosges,Intrepide,Audacieux,Foudroyant,Temeraire,Redoutable,Invincible,Hardi",
        ["Achaea"] = "Achilles,Ajax,Diomedes,Odysseus,Nestor,Agamemnon,Patroklos,Idomeneus,Teukros,Atalanta,Theseus,Perseus,Argo,Triton,Nereus,Proteus,Amphitrite,Thetis,Boreas,Zephyros,Aiolos,Mycenae,Tiryns,Pylos",
        ["Dravida"] = "Rajendra,Karikala,Nedunjeliyan,Pallava,Pandya,Chera,Chola,Kadamba,Kaveri,Vaigai,Godavari,Tungabhadra,Nilgiri,Anaimalai,Makara,Garuda,Vajra,Trishul,Airavata,Sharabha,Yali",
        ["Sundara"] = "Gajah Mada,Hayam Wuruk,Airlangga,Sanjaya,Purnawarman,Srivijaya,Majapahit,Mataram,Pajajaran,Krakatau,Merapi,Rinjani,Semeru,Kerinci,Nagapasa,Pasopati,Cakra,Trisula,Sardula,Cendrawasih,Rajawali,Jalak",
        ["Parsa"] = "Rostam,Sohrab,Arash,Kaveh,Esfandiar,Siavash,Zal,Garshasp,Bahram,Simurgh,Alborz,Damavand,Zagros,Alvand,Sahand,Sabalan,Karun,Palang,Derafsh,Persepolis,Pasargad,Artemisia",
        ["Mesene"] = "Gilgamesh,Enkidu,Sargon,Naram-Sin,Gudea,Ur-Nammu,Hyspaosines,Charax,Uruk,Lagash,Eridu,Larsa,Nippur,Lugalbanda,Ninurta,Ishtar,Anzu,Humbaba,Tiamat,Euphrates,Tigris,Shamal",
        ["Ausonia"] = "Enea,Turno,Camilla,Pallante,Evandro,Latino,Lavinia,Scirocco,Maestrale,Grecale,Libeccio,Aliseo,Vesuvio,Stromboli,Etna,Lupo,Sagittario,Perseo,Pegaso,Centauro,Cigno,Airone,Alcione,Sparviero",
        ["Yamato"] = "Asagiri,Yugiri,Amagiri,Hatsukaze,Yukikaze,Akikaze,Minekaze,Shirayuki,Miyuki,Isonami,Uranami,Kiyonami,Asashio,Arashio,Kuroshio,Oyashio,Fuji,Tateyama,Hakusan,Susanoo,Raijin,Ryujin",
        ["Langkasuka"] = "Hang Tuah,Hang Jebat,Hang Kasturi,Hang Lekir,Hang Lekiu,Bendahara,Laksamana,Temasek,Kedah,Pahang,Perak,Kinabalu,Gunung Jerai,Harimau,Seladang,Helang,Todak,Yu,Jerung,Naga,Keris,Badik",
        ["Tingitana"] = "Atlas,Antaeus,Tingis,Lixus,Volubilis,Juba,Bocchus,Masinissa,Ptolemy,Aedemon,Rif,Toubkal,Sebou,Moulouya,Draa,Chergui,Levanter,Barbary Lion,Fennec,Hesperides",
        ["Mosquitia"] = "Miskito,Rama,Sumo,Coco,Prinzapolka,Escondido,Bluefields,Bonanza,Tawira,Wihta,Momotombo,Cosiguina,Mombacho,Masaya,Manatee,Tarpon,Quetzal,Ocelot,Guardabarranco,Chubasco",
        ["Kogurya"] = "Jumong,Yuri,Gwanggaeto,Jangsu,Eulji Mundeok,Yeon Gaesomun,Ondal,Yang Manchun,Haemosu,Samjogo,Chollima,Kaema,Taebaek,Myohyang,Chilbo,Yalu,Taedong,Paektu,Hyonmu,Chujak",
        ["Magan"] = "Al Azd,Malik,Julanda,Ahmad ibn Majid,Sohar,Qalhat,Dhofar,Zafar,Jebel Shams,Jebel Akhdar,Hajar,Musandam,Batinah,Sambuk,Baghlah,Shamal,Kaus,Oryx,Saqr,Dana,Hili",
        ["Darien"] = "Urraca,Quibian,Panquiaco,Comogre,Careta,Kuna,Embera,Guaymi,Chagres,Tuira,Chucunaque,Baru,Volcan,Harpia,Quetzal,Tigrillo,Marlin,Pez Vela,Portobelo,Santa Maria",
        ["Maharlika"] = "Lapu-Lapu,Humabon,Sikatuna,Kudarat,Lakandula,Soliman,Magat,Kalantiaw,Bernardo Carpio,Lam-ang,Bakunawa,Apo,Mayon,Pinatubo,Banahaw,Cagayan,Agusan,Pasig,Agila,Tamaraw,Amihan,Habagat",
        ["Hejaz"] = "Antarah,Hatim,Imru al-Qais,Labid,Kinda,Lihyan,Nabataea,Dedan,Hegra,Tayma,Sarawat,Radwa,Tuwaiq,Samum,Shihab,Barq,Raad,Saqr,Nimr,Dhib,Asad",
        ["Silla"] = "Kim Yu-sin,Jang Bogo,Munmu,Jinheung,Seondeok,Muyeol,Hwarang,Isabu,Gwanchang,Gyeongju,Cheonma,Haetae,Geobukseon,Jiri,Seorak,Halla,Nakdong,Seomjin,Ulleung,Cheongnyong",
        ["Varangia"] = "Rurik,Oleg,Igor,Svyatoslav,Dobrynya,Ilya Muromets,Alyosha Popovich,Sadko,Svyatogor,Mikula,Peresvet,Oslyabya,Vityaz,Druzhina,Burya,Grozny,Smely,Stroyny,Krasny Kavkaz,Bditelny,Stremitelny,Gremyashchy,Volkhov,Ladoga",
        ["Hesperia"] = "Viriato,Pelayo,Indibil,Mandonio,Argantonio,Hercules,Tizona,Colada,Covadonga,Numancia,Sagunto,Cantabria,Asturias,Galerna,Cierzo,Levante,Poniente,Ebro,Guadiana,Teide,Intrepido,Relampago,Temerario,Azor",
        ["Taprobane"] = "Vijaya,Pandukabhaya,Dutugemunu,Elara,Parakrama,Kashyapa,Gemunu,Sigiriya,Mahaweli,Kelani,Gajabahu,Nandimitra,Suranimala,Samanala,Sinha,Garuda,Makara,Sayura,Sagara",
        ["Gothia"] = "Beowulf,Starkad,Ragnar,Ingvar,Orvar Odd,Adils,Ane,Svipdag,Hugin,Munin,Sleipner,Gungner,Mjolner,Fenris,Ran,Aegir,Najad,Neptun,Sjobjornen,Sjolejonet,Ostergotland,Halland,Visby,Vinga",
        ["Formosa"] = "Penghu,Jade Mountain,Alishan,Taroko,Dajia,Zhuoshui,Tamsui,Kavalan,Siraya,Paiwan,Amis,Tao,Atayal,Koxinga,Cheng Ching,Clouded Leopard,Sea Dragon,Sea Tiger,Blue Magpie,Plum Blossom,Typhoon,Black Current",
        ["Byzacena"] = "Hannibal,Hamilcar,Hasdrubal,Hanno,Mago,Maharbal,Dido,Sophonisba,Jugurtha,Thapsus,Hadrumetum,Zama,Utica,Leptis,Kerkenna,Djerba,Medjerda,Ghibli,Tanit,Melqart,Numida,Flamingo",
        ["Anatolia"] = "Ertugrul,Alp Arslan,Kilij Arslan,Suleymansah,Caka Bey,Turgut,Piri,Kemal Reis,Oruc,Barbaros,Suppiluliuma,Hattusa,Midas,Croesus,Ararat,Erciyes,Uludag,Bozkurt,Yildirim,Poyraz,Lodos,Simsek,Sakarya,Menderes",
        ["Albion"] = "Boadicea,Caractacus,Cassivellaunus,Cunobelin,Arthur,Gawain,Galahad,Lancelot,Excalibur,Gogmagog,Albion's Pride,Severn,Humber,Tamar,Dauntless,Resolute,Vigilant,Valiant,Swift,Warspite,Implacable,Undaunted,Avalon,Merlin",
        ["Atlantica"] = "Independence,Liberty,Union,Republic,Ranger,Pioneer,Pathfinder,Minuteman,Patriot,Yorktown,Saratoga,Ticonderoga,Trenton,Princeton,Cumberland,Shenandoah,Susquehanna,Potomac,Roanoke,Tuscarora,Seneca,Mohawk,Wampanoag,Constellation",
        ["Champa"] = "Po Rome,Po Klong Garai,Che Bong Nga,Sri Banoy,Indrapura,Vijaya,Kauthara,Panduranga,Simhapura,Po Nagar,Harivarman,Jaya Simhavarman,Nandin,Naga,Garuda,Makara,Truong Son,Thu Bon,Da Rang,Hoan Kiem,Lac Long",
        ["Saba"] = "Bilqis,Karibil Watar,Yathaamar,Sumuhuali,Almaqah,Marib,Timna,Shabwa,Qataban,Himyar,Hadramawt,Zafar,Sirwah,Socotra,Perim,Hanish,Zubair,Shahara,Leopard,Frankincense",
    };

    const string Common = "Falcon,Osprey,Kestrel,Merlin,Heron,Cormorant,Petrel,Albatross,Lynx,Panther,Wolf,Boar,Stag,Viper,Cobra,Scorpion,"
        + "Barracuda,Marlin,Swordfish,Dolphin,Orca,Stingray,Manta,Sea Lion,Thunder,Lightning,Tempest,Hurricane,Cyclone,Whirlwind,"
        + "Sentinel,Guardian,Vanguard,Defender,Avenger,Dauntless,Resolute,Steadfast,Vigilant,Intrepid,Courageous,Triumph,Victory,Valour,"
        + "Comet,Meteor,Aurora,Polaris,Orion,Sirius,Vega,Antares,Rigel,Altair,Spear,Sabre,Lance,Javelin,Trident,Rapier";

    /// <summary>A nation's names in an order drawn from the seed, then the common names in theirs. The draw is its own, so
    /// the rest of a campaign's draws do not depend on it.</summary>
    public static List<string> Shuffled(string nation, int seed)
    {
        var random = new Random(seed);
        List<string> Mix(string text) => text.Split(',').Select(n => (n, random.Next())).OrderBy(x => x.Item2).Select(x => x.n).ToList();
        var names = nation != null && Lists.TryGetValue(nation, out var own) ? Mix(own) : new List<string>();
        return names.Concat(Mix(Common).Except(names)).ToList();
    }

    /// <summary>Whether a nation has its own list.</summary>
    public static bool Has(string nation) => nation != null && Lists.ContainsKey(nation);
}
