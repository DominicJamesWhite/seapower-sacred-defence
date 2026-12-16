namespace SacredDefence;

/// <summary>One hexagon of sea in a place, as tools/places.py builds it from Sea Power's own depths.</summary>
public class PlaceCell
{
    /// <summary>A grid reference: a letter for the column, a number for the row from the south.</summary>
    public string Name;
    public double Lat, Lon;
    /// <summary>Its middle in km east and north of the place's south-west corner.</summary>
    public double X, Y;
    /// <summary>The middle of its depths at 19 points, in metres.</summary>
    public double DepthM;
    /// <summary>The cells it shares an edge with.</summary>
    public int[] Links;
    /// <summary>Whether each coast's land borders it, as tools/places.py writes them: side A and side B.</summary>
    public bool ACoast, BCoast;
    /// <summary>The same, once a campaign has chosen which coast is the player's, the defender's. See PlaceCells.For.</summary>
    public bool AttackerCoast, DefenderCoast;

    internal PlaceCell Copy() => (PlaceCell)MemberwiseClone();
}

/// <summary>A named place on land: a port, an airfield or disputed land, and the sea cell nearest it.</summary>
/// <summary>A bloc's distant power's home base nearest a region, how far it is by sea, and the cell its passage ends in.
/// From tools/passages.py.</summary>
public class PlaceHome
{
    public string Bloc, Name;
    public int Nm, Cell;

    public PlaceHome(string bloc, string name, int nm, int cell)
    {
        Bloc = bloc;
        Name = name;
        Nm = nm;
        Cell = cell;
    }
}

/// <summary>A supplier's export yard's passage to a place: where a ship bought from that supplier sails from
/// (tools/research/supplier-yards.md), how far by sea, and the cell the passage ends in (tools/passages.py).</summary>
public class PlaceYard
{
    public string Supplier, Name;
    public int Nm, Cell;

    public PlaceYard(string supplier, string name, int nm, int cell)
    {
        Supplier = supplier;
        Name = name;
        Nm = nm;
        Cell = cell;
    }
}

/// <summary>A home port's harbour, from the game's own heights (tools/places.py): its berth slots, nearest the port
/// first, and its anchorage, where ships rearm, with the anchorage's slots. Points as latitude and longitude.</summary>
public class PlaceHarbour
{
    public (double Lat, double Lon)[] Berths, AnchorageSlots;
    public double AnchorageLat, AnchorageLon;

    public PlaceHarbour(double[] berths, double anchorageLat, double anchorageLon, double[] anchorage)
    {
        Berths = Pairs(berths);
        AnchorageLat = anchorageLat;
        AnchorageLon = anchorageLon;
        AnchorageSlots = Pairs(anchorage);
    }

    static (double, double)[] Pairs(double[] flat)
    {
        var pairs = new (double, double)[flat.Length / 2];
        for (int i = 0; i < pairs.Length; i++) pairs[i] = (flat[2 * i], flat[2 * i + 1]);
        return pairs;
    }
}

public class PlaceSite
{
    public string Name;
    public double Lat, Lon;
    public int Cell;

    public PlaceSite(string name, double lat, double lon, int cell)
    {
        Name = name;
        Lat = lat;
        Lon = lon;
        Cell = cell;
    }
}

/// <summary>A piece of the real map a war can be fought over, cut into hexagons of sea.</summary>
public class PlaceCells
{
    public string Name;
    /// <summary>What the region is, for the setup screen's groups: chokepoint, trade, archipelago or flashpoint.</summary>
    public string Kind;
    /// <summary>The invented nation on each coast, and its flag: "h" or "v" for the bands' direction, then each band's
    /// colour. From tools/nations.py.</summary>
    public string ANation, AFlag, BNation, BFlag;
    /// <summary>The player's nation and the opponent's, once For has chosen.</summary>
    public string PlayerNation => PlayerIsA ? ANation : BNation;
    public string OpponentNation => PlayerIsA ? BNation : ANation;
    /// <summary>Distance between the middles of neighbouring cells, and from a cell's middle to its corners, in km.</summary>
    public double CellKm, SizeKm;
    /// <summary>The latitude the place's km are measured at.</summary>
    public double Lat0;
    public PlaceCell[] Cells;
    /// <summary>Each coast's ports and airfields, as tools/places.py writes them.</summary>
    public PlaceSite[] APorts, AAirfields, BPorts, BAirfields;
    /// <summary>The same by role, once a campaign has chosen which coast is the player's. See For.</summary>
    public PlaceSite[] AttackerPorts, AttackerAirfields, DefenderPorts, DefenderAirfields;
    /// <summary>Spots on land beside each coast's naval base, nearest first, for its ammunition depot and dry docks, as
    /// tools/places.py writes them.</summary>
    public PlaceSite[] ABaseSpots = System.Array.Empty<PlaceSite>(), BBaseSpots = System.Array.Empty<PlaceSite>();
    public PlaceSite[] AttackerBaseSpots, DefenderBaseSpots;
    /// <summary>Whether side A is the player's coast, once For has chosen.</summary>
    public bool PlayerIsA;
    /// <summary>Cells on shipping lanes.</summary>
    public int[] Lanes;
    public PlaceSite[] Disputed;
    /// <summary>Where each bloc's distant power would sail from. A bloc whose own country holds a coast here has none.</summary>
    public PlaceHome[] Homes;
    /// <summary>Each supplier's export yard's passage here.</summary>
    public PlaceYard[] Yards = System.Array.Empty<PlaceYard>();
    /// <summary>Each coast's home port's harbour, and the same by role once For has chosen.</summary>
    public PlaceHarbour AHarbour, BHarbour, DefenderHarbour, AttackerHarbour;
    /// <summary>
    /// Sea and land from Sea Power's own heights, in squares MaskKm across, measured like the cells' km. Mask[0] is the
    /// southmost row, and each row runs west to east. As tools/places.py writes it: '.' is sea; 'a', 'b' and 'x' are sea
    /// within 12 nm of side A's land, side B's, or both; 'A' and 'B' are each side's land; '#' is other land. Once For has
    /// chosen the player's coast: '.' is sea, 'e' is sea within 12 nm of the attacker's land, 'd' is the defender's land
    /// and '#' is other land.
    /// </summary>
    public double MaskKm;
    public string[] Mask;
    /// <summary>The mask as tools/places.py writes it, with both sides' land and territorial sea, kept by For.</summary>
    public string[] SidesMask;
    /// <summary>The same as SidesMask over a wider box, TintPad squares wider on every side, so the countries run on past
    /// the place's box to their own borders. For the map's tint, and for where shore sites may stand.</summary>
    public string[] TintMask;
    public int TintPad;

    /// <summary>Expands a run-length-encoded mask from PlaceData.cs: rows separated by '|', each run written as count
    /// (omitted when 1) followed by the mask character.</summary>
    public static string[] DecodeMask(string rle)
    {
        var parts = rle.Split('|');
        var rows = new string[parts.Length];
        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < parts.Length; i++)
        {
            sb.Clear();
            var p = parts[i];
            int count = 0;
            for (int j = 0; j < p.Length; j++)
            {
                char c = p[j];
                if (c >= '0' && c <= '9') count = count * 10 + (c - '0');
                else
                {
                    sb.Append(c, count == 0 ? 1 : count);
                    count = 0;
                }
            }
            rows[i] = sb.ToString();
        }
        return rows;
    }
    /// <summary>Squares of the mask marked sea that hold a small island, as row * columns + column: tools/places.py.</summary>
    public int[] Islets = System.Array.Empty<int>();
    /// <summary>Squares of the sides' land by the sea that are under water at their middle as a mission draws the ground,
    /// as row * columns + column: tools/game_terrain.py. The computer stands no shore site there.</summary>
    public int[] Wet = System.Array.Empty<int>();

    /// <summary>The place with one coast as the player's, the defender's, and the other as the attacker's.</summary>
    public PlaceCells For(bool playerIsA)
    {
        var p = (PlaceCells)MemberwiseClone();
        p.PlayerIsA = playerIsA;
        p.Cells = new PlaceCell[Cells.Length];
        for (int i = 0; i < Cells.Length; i++)
        {
            var c = Cells[i].Copy();
            (c.DefenderCoast, c.AttackerCoast) = playerIsA ? (c.ACoast, c.BCoast) : (c.BCoast, c.ACoast);
            p.Cells[i] = c;
        }
        (p.DefenderPorts, p.DefenderAirfields, p.AttackerPorts, p.AttackerAirfields) =
            playerIsA ? (APorts, AAirfields, BPorts, BAirfields) : (BPorts, BAirfields, APorts, AAirfields);
        (p.DefenderHarbour, p.AttackerHarbour) = playerIsA ? (AHarbour, BHarbour) : (BHarbour, AHarbour);
        (p.DefenderBaseSpots, p.AttackerBaseSpots) = playerIsA ? (ABaseSpots, BBaseSpots) : (BBaseSpots, ABaseSpots);
        p.SidesMask = Mask;
        char mine = playerIsA ? 'A' : 'B', theirWaters = playerIsA ? 'b' : 'a';
        p.Mask = new string[Mask.Length];
        for (int r = 0; r < Mask.Length; r++)
        {
            var row = Mask[r].ToCharArray();
            for (int k = 0; k < row.Length; k++)
                row[k] = row[k] == mine ? 'd'
                    : row[k] == 'A' || row[k] == 'B' ? '#'
                    : row[k] == theirWaters || row[k] == 'x' ? 'e'
                    : row[k] == 'a' || row[k] == 'b' ? '.'
                    : row[k];
            p.Mask[r] = new string(row);
        }
        return p;
    }
}

public static partial class PlaceData { }
