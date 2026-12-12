using System;
using MapControl;
using Noesis;
using SeaPower;
using SeapowerUI.ViewModels;

namespace SacredDefence.Mod;

/// <summary>
/// The map tool that picks a point for standing orders, as SitePlacer places a site:
/// <list type="bullet">
/// <item>A left click picks the point, at sea, or any point when it is a ship that is picked.</item>
/// <item>A right or middle click, or Escape, ends the tool.</item>
/// </list>
/// </summary>
sealed class PointPicker : InteractionState
{
    readonly InteractionStateManager manager;
    readonly bool ship;
    readonly Action<double, double> done;

    PointPicker(InteractionStateManager manager, bool ship, Action<double, double> done)
    {
        (this.manager, this.ship, this.done) = (manager, ship, done);
        CursorName = "dot";
    }

    /// <summary>Hands the player the tool. The point comes in km on the theatre's map.</summary>
    internal static void Start(bool ship, Action<double, double> done)
    {
        var states = Globals._mainGameViewModel?.StateManager;
        if (states == null) return;
        states.PushSingleState(new PointPicker(states, ship, done));
    }

    public override HitTestResultBehavior MouseAction(object v, RoutedEventArgs args, GeoPosition at, MapBase map, ref bool handled)
    {
        var c = Session.Commands?.Campaign;
        if (c?.Theatre.Place == null) return base.MouseAction(v, args, at, map, ref handled);
        var (x, y) = c.Theatre.KmOf(at._latitude, at._longitude);
        bool good = ship || c.Theatre.Nav()?.IsSea(x, y) != false;
        if (args is MouseButtonEventArgs click)
        {
            if (click.LeftButton == MouseButtonState.Pressed)
            {
                if (good)
                {
                    manager.PopState<PointPicker>();
                    done(x, y);
                }
                handled = true;
                return HitTestResultBehavior.Stop;
            }
            if (click.RightButton == MouseButtonState.Pressed || click.MiddleButton == MouseButtonState.Pressed)
            {
                manager.PopState<PointPicker>(normal: false);
                handled = true;
                return HitTestResultBehavior.Stop;
            }
        }
        else CursorName = good ? "dot" : "unavailable";
        return base.MouseAction(v, args, at, map, ref handled);
    }

    public override bool KeyAction(KeyEventArgs args)
    {
        if (args.Key != Key.Escape) return base.KeyAction(args);
        manager.PopState<PointPicker>(normal: false);
        return true;
    }
}
