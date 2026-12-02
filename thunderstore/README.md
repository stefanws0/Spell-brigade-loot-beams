# Loot Beams

In the middle of a fight it's easy to run right past a Health Potion or a Magnet. With this mod every one of them
gets a tall, softly pulsing beam of light, so you can spot it from across the map.

Each kind has its own colour:

- Health Potion: red
- Magnet: blue
- Artifact: gold

When an item drops, its beam flares up big and bright for a moment so you notice it, then settles down. The beam fades away as you walk up to the item, so it never hides what you're grabbing. It's purely visual and only
on your own screen: other players see beams only if they have the mod too.

Items from other mods can get a beam too. The Trinkets mod uses this: every trinket on the ground gets a slimmer beam in
its own colour, which clears away when you get close. A potion the Collector bird (Arcane Row) carries has no beam
while it's in the air.

## Settings

In `BepInEx/config/com.stefanws0.spellbrigadelootbeams.cfg`, created on first launch:

- `Enabled`: the mod on or off
- `Health`, `Magnet`, `Artifact` (Pickups): which kinds get a beam
- `OtherMods`, `OtherModsSize`, `OtherModsOpacity`, `OtherModsFadeDistance` (Pickups): beams on other mods' items, and
  how big, how bright and how far away they fade
- `Health`, `Magnet`, `Artifact` (Colors): each kind's colour, as `#RRGGBB` or `#RRGGBBAA`
- `Height`, `Width`: the beam's size in world units
- `Opacity`: how solid the beam is
- `CoreWidth`: width of the bright white centre line (0 = none)
- `Seconds`, `Scale` (Burst): how long and how big the flare is when an item drops (0 seconds = no flare)
- `FadeDistance`: how close you get before the beam starts fading (0 = never)
- `PulseSpeed`, `PulseAmount`: the slow pulse (0 = steady)
- `ScanInterval`: seconds between looking for new pickups
- `LogPickups`: log every pickup the mod finds, for bug reports
- `TestHotkeys`: Ctrl+L drops a Health Potion next to you, for testing (host only, off by default)

Source and bug reports: https://github.com/stefanws0/Spell-brigade-loot-beams
