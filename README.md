# Loot Beams

A mod for The Spell Brigade: every Health Potion, Magnet and Artifact on the ground gets a tall beam of light in its
own colour (red, blue, gold), so you can spot it from across the map. The beam fades as you walk up to the item.

The mod finds pickups through the game's own off-screen pointers, so it beams exactly the items the game itself
tracks. It is visual only and changes nothing in the game.

## Building

Copy `GamePaths.props.user.example` to `GamePaths.props.user` and point it at your BepInEx folder. Then, with the game
closed:

```bash
dotnet build src/SpellBrigadeLootBeams -c Release -p:DeployToGame=true
```

Tests: `dotnet test tests/SpellBrigadeLootBeams.Tests`. Thunderstore zip: `dotnet build src/SpellBrigadeLootBeams -c Release -t:Package`.

## My other mods

- [Dash](https://github.com/stefanws0/Spell-brigade-dash)
- [Health Bars](https://github.com/stefanws0/Spell-brigade-health-bars)
- [Lama Pen](https://github.com/stefanws0/Spell-brigade-lama-pen)
- [Minimap](https://github.com/stefanws0/Spell-Bridge-Minimap)
- [Mouse Ping](https://github.com/stefanws0/Spell-brigade-mouse-ping)
