using System;
using System.Linq;
using MapControl;
using Noesis;
using SeaPower;
using SeapowerUI.ViewModels;

namespace SacredDefence.Mod;

/// <summary>
/// The map tool that puts one of the player's shore sites on the map, as the game's own map tools work:
/// <list type="bullet">
/// <item>The cursor shows a dot over the player's own land, where a site may stand, and the game's unavailable cursor elsewhere.</item>
/// <item>A left click on the player's land places the site there, or moves it, and ends the tool.</item>
/// <item>A right or middle click, or Escape, ends the tool without placing.</item>
/// </list>
/// </summary>
sealed class SitePlacer : InteractionState
{
    readonly InteractionStateManager manager;
    readonly int unitId;

    SitePlacer(InteractionStateManager manager, int unitId)
    {
        this.manager = manager;
        this.unitId = unitId;
        CursorName = "dot";
    }

    /// <summary>Hands the player the tool for one shore site.</summary>
    internal static void Start(int unitId)
    {
        var states = Globals._mainGameViewModel?.StateManager;
        if (states == null) return;
        states.PushSingleState(new SitePlacer(states, unitId));
    }

    public override HitTestResultBehavior MouseAction(object v, RoutedEventArgs args, GeoPosition at, MapBase map, ref bool handled)
    {
        bool land = OnOwnLand(at);
        if (args is MouseButtonEventArgs click)
        {
            if (click.LeftButton == MouseButtonState.Pressed)
            {
                if (land)
                {
                    var said = Session.Answer(FormattableString.Invariant($"site {unitId} {at._latitude:0.#####}:{at._longitude:0.#####}"));
                    Shipyard.Say(said.LastOrDefault() ?? "");
                    manager.PopState<SitePlacer>();
                }
                handled = true;
                return HitTestResultBehavior.Stop;
            }
            if (click.RightButton == MouseButtonState.Pressed || click.MiddleButton == MouseButtonState.Pressed)
            {
                manager.PopState<SitePlacer>(normal: false);
                handled = true;
                return HitTestResultBehavior.Stop;
            }
        }
        else CursorName = land ? "dot" : "unavailable";
        return base.MouseAction(v, args, at, map, ref handled);
    }

    public override bool KeyAction(KeyEventArgs args)
    {
        if (args.Key == Key.Escape)
        {
            manager.PopState<SitePlacer>(normal: false);
            return true;
        }
        return base.KeyAction(args);
    }

    /// <summary>Whether a point is on the player's own land, where the rules let a shore site stand.</summary>
    static bool OnOwnLand(GeoPosition at)
    {
        var c = Session.Commands?.Campaign;
        var nav = c?.Theatre.Nav();
        if (nav == null) return false;
        var (x, y) = c.Theatre.KmOf(at._latitude, at._longitude);
        return nav.IsDefenderLand(x, y);
    }
}
