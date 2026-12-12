using System.Collections.Generic;

namespace SacredDefence;

/// <summary>
/// Where the computer's ships and aircraft may go, by the law of the sea and the escalation ladder. The human's forces go
/// where the human sends them.
/// <list type="bullet">
/// <item>Ships in peace may pass straight through the other side's 12 nm sea, as warships may by innocent passage under the
/// UN Convention on the Law of the Sea, but not keep station there. A probe the computer sends on purpose is the one
/// exception.</item>
/// <item>Ships in war keep out of the enemy's 12 nm sea until their side reaches rung 1. Passage in war is not innocent.</item>
/// <item>Ships may pass through a third country's 12 nm sea but not keep station there: a neutral country's waters hold a
/// belligerent's warship at most 24 hours (Hague Convention XIII, 1907, Article 12).</item>
/// <item>Aircraft have no right of passage over another state's land or 12 nm sea (Chicago Convention, Article 3(c)).
/// They keep out of the other side's airspace in peace, and in war until their side reaches rung 1. They never enter a
/// third country's airspace (San Remo Manual, 1994, paragraph 18).</item>
/// </list>
/// A ship's station in closed waters moves to the nearest sea square where it may stay, and a flight's to the nearest
/// square of open airspace. Routes go round closed waters and airspace, or cross as little of them as they can when they
/// start or end inside.
/// </summary>
public partial class Campaign
{
    /// <summary>The realm of a side's own land and waters on the map.</summary>
    Realm RealmOf(Side side) => side == Player ? Realm.Defender : Realm.Attacker;

    /// <summary>Whether the computer's forces of a side are held to borders: the human's never are.</summary>
    bool HeldToBorders(Side side) => side == Computer;

    /// <summary>The enemy's realm a side's ships may not pass through now, or Open if none.</summary>
    public Realm ClosedWaters(Side side) =>
        HeldToBorders(side) && AtWar && RungOf(side) < 1 && Theatre.Nav() != null ? RealmOf(Enemy(side)) : Realm.Open;

    /// <summary>The realms whose airspace a side's aircraft may not enter now.</summary>
    public Realm[] ClosedAirspace(Side side)
    {
        if (!HeldToBorders(side) || Theatre.Nav() == null) return System.Array.Empty<Realm>();
        return AtWar && RungOf(side) >= 1 ? new[] { Realm.Neutral } : new[] { Realm.Neutral, RealmOf(Enemy(side)) };
    }

    /// <summary>Whether a ship of a side may keep station at a point now.</summary>
    public bool MayStay(Side side, Unit u, double x, double y)
    {
        if (!HeldToBorders(side) || Theatre.Nav() is not Navigation nav) return true;
        var realm = nav.RealmAt(x, y);
        if (realm == Realm.Neutral) return false;
        if (realm != RealmOf(Enemy(side))) return true;
        if (AtWar) return RungOf(side) >= 1;
        return u != null && Intrusions.TryGetValue(u.Id, out var i) && i.Sent;
    }

    /// <summary>Whether a side's aircraft may fly over a point now.</summary>
    public bool MayFly(Side side, double x, double y)
    {
        if (Theatre.Nav() is not Navigation nav) return true;
        var realm = nav.RealmAt(x, y);
        foreach (var r in ClosedAirspace(side)) if (r == realm) return false;
        return true;
    }

    /// <summary>A ship's goal, moved to the nearest sea square where it may stay if it may not stay there.</summary>
    (double x, double y) Allowed(Side side, Unit u, (double x, double y) goal)
    {
        if (MayStay(side, u, goal.x, goal.y) || Theatre.Nav() is not Navigation nav) return goal;
        // Asked for every ship at every step, so answers are kept: they change only with the phase or the rung.
        var key = (System.Math.Round(goal.x, 2), System.Math.Round(goal.y, 2), side == Player, AtWar, RungOf(side) >= 1);
        if (!allowed.TryGetValue(key, out var moved))
        {
            if (allowed.Count >= 512) allowed.Clear();
            moved = allowed[key] = nav.NearestWhere(goal.x, goal.y, atSea: true, (x, y) => MayStay(side, null, x, y)) ?? goal;
        }
        return moved;
    }

    readonly Dictionary<(double, double, bool, bool, bool), (double x, double y)> allowed = new();

    /// <summary>A flight's goal, moved to the nearest square of open airspace if it is closed.</summary>
    (double x, double y) AllowedInAir(Side side, (double x, double y) goal)
    {
        if (MayFly(side, goal.x, goal.y) || Theatre.Nav() is not Navigation nav) return goal;
        return nav.NearestWhere(goal.x, goal.y, atSea: false, (x, y) => MayFly(side, x, y)) ?? goal;
    }

    /// <summary>The points a flight flies through to where it is heading, round closed airspace, not counting where it
    /// is. A straight line for the human's.</summary>
    public List<(double x, double y)> AirPathOf(Flight f)
    {
        var (gx, gy) = Heading(f);
        if (Theatre.Nav() is not Navigation nav) return new List<(double x, double y)> { (gx, gy) };
        return nav.AirPath(f.X, f.Y, gx, gy, ClosedAirspace(f.Side));
    }

    /// <summary>Whether a side may start a fight in a third country's 12 nm sea or airspace: never. A neutral's waters may
    /// not be used for hostile acts (Hague Convention XIII, Article 2; San Remo Manual, paragraph 15).</summary>
    bool NeutralAt(double x, double y) => Theatre.Nav()?.RealmAt(x, y) == Realm.Neutral;
}
