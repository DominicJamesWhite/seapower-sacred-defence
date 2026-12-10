# Continuous campaign map

Replaced by docs/tactical-war.md: the campaign runs in the Tactical View, and the campaign map goes.

The campaign map drops its hexagons. Ships, aircraft and bases have exact positions, the same in the campaign view and the tactical view. Ships sail along waypoints, and each waypoint shows its arrival time on the campaign clock.

## What already works this way

The war already runs on positions in km. Each 10-minute step moves every unit, searches by distance and radar reach, and starts a battle when a ship tracks an enemy within weapon range. The hexagons remain in routing, ports, air missions, patrol zones, mines, control of the sea, the enemy's plans, the commands and the map.

## Why positions jump today

- The campaign and the battle mission convert km to latitude and longitude from different centres. They drift apart by about 1% of the distance from the battle.
- Ports, airfields and shore sites sit at the middle of their hexagon in the rules, but at their real place on the map.
- The tactical view lines a group up 2 nm apart, while the map draws it at its average position.
- Ships jump to a hexagon's middle after some orders.

## Stages

Each stage builds, and the command-line sweep runs without errors before the next starts.

1. **Globe.** The campaign map is the game's 3D globe, the same map as the Tactical View, with the player's Tactical map theme. The game's own campaign map is flat; it goes back to flat when the Sacred Defence map closes.
2. **Same positions in both views.** One conversion, ports and bases at their real places, no jumps to a hexagon's middle, each ship handed over at its own position.
3. **Navigation.** A 2 km land mask from Sea Power's own terrain heights. Routes avoid land: a path over the sea cells, then straightened. The cells stay inside the rules only.
4. **Waypoints and arrival times.** Routes are lists of points. The map and the card show arrival times on the clock, such as "D4 14:20". Old saves still load.
5. **Distances in place of hexagons.** Ports, supply at sea, joining a group, fuel to port, coast watchers, enemy waters, landings.
6. **Air.** Reach from a base's real place. Strikes aim at a contact or a point. Patrols search an area.
7. **Patrol zones as shapes.** Drawn as Sea Power draws them: left-click adds a point, right-click removes the last, Escape cancels.
8. **Mines.** Minefields as shapes.
9. **Control of the sea, the enemy's aims and plans.** The enemy's objective becomes a place and a radius.
10. **Clean-up.** The hexagons leave the map and the text.

## Figures that need a decision

The project uses no invented figures. These are not in the code or the catalogue today.

| Figure | Used for | Proposal |
|---|---|---|
| In port | When a ship counts as in port | Decided: at the port itself, within one 2 km square. |
| Supply at sea | How close a supply ship must be to refuel or rearm | Decided: Sea Power's own supply range. No ship in the game sets one, so its default, 0.2 nm. |
| Joined | When a ship sailing to join a group counts as joined | Decided: within 5 nm of the leader. A guess, chosen by the user. |
| Objective | The radius of a landing or hold, and the width of a blockade lane | Decided: a landing objective is the 12 nm round its land (UN Convention on the Law of the Sea). A lane objective is a band of a given width along the place's lane line; each place gives its own width. The first real map uses its 1968 IMO scheme as written: a 1 nm separation zone with a 1.5 nm lane to its south (resolution A.161(ES.IV)). |
| Enemy waters | Where politics treats a ship as in the enemy's waters | Decided: 12 nm territorial sea, from the UN Convention on the Law of the Sea, measured from the enemy's land on the 2 km map. |
| Coast watchers | How far from the coast they see | Decided: each enemy ship's VisualIdentificationRange from its Sea Power unit file, measured from the player's coast. |
| Ship patrols | How ships move inside a patrol zone | Copy how Sea Power's own AI patrols a zone, from the game's code. |
| Air search | How the chance to find a target scales with the size of the searched area | Decided: Koopman's random search law, 1 − e^(−sweep width × track ÷ area), from the stage where patrol zones become shapes. Search is already by distance until then. |
| Strike aim | How far a target may move before a strike finds nothing | Decided: a missile strike finds the target within its missile's seeker range of the aim point, from the game's weapon files; a bomb strike within the aircraft's own search reach. |
| Fighter patrols | Where fighters stand over a zone or a task force | Copy Sea Power's own patrol zone behaviour. |

Two theatres, Islands and Distant Islands, have no real map. They stay in the command-line tool, and their links act as the routes.
