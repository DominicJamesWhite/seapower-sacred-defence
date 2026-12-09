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
    /// <summary>Whether each side's land borders it.</summary>
    public bool AttackerCoast, DefenderCoast;
}

/// <summary>A named place on land: a port, an airfield or disputed land, and the sea cell nearest it.</summary>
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
    /// <summary>Distance between the middles of neighbouring cells, and from a cell's middle to its corners, in km.</summary>
    public double CellKm, SizeKm;
    /// <summary>The latitude the place's km are measured at.</summary>
    public double Lat0;
    public PlaceCell[] Cells;
    public PlaceSite[] AttackerPorts, AttackerAirfields, DefenderPorts, DefenderAirfields;
    /// <summary>Cells on shipping lanes.</summary>
    public int[] Lanes;
    public PlaceSite[] Disputed;
    /// <summary>Sea and land from Sea Power's own heights, in squares MaskKm across, measured like the cells' km: '.' is
    /// sea, 'e' is sea within 12 nm of the attacker's land, 'd' is the defender's land and '#' is other land. Mask[0] is the southmost row, and each row runs west to east.</summary>
    public double MaskKm;
    public string[] Mask;
}

public static partial class PlaceData { }
