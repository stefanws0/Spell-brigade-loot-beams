# Changelog

## 0.3.5

- Finds your wizard through the game's own player list instead of searching the whole level.

## 0.3.4

- Store page only: the description now covers beams on other mods' items (Trinkets) and their settings. Nothing changed in the mod itself.

## 0.3.3

- A pickup carried off the ground (Arcane Row's Collector bird fetching a potion) has no beam while it's in the air, so the bird stays visible; the beam comes back if it's set down.

## 0.3.2

- Self-test support: beams hide while the Test Kit (0.3.12+) asks for it during a close-up capture. No effect in normal play.

## 0.3.1

- Beams on other mods' items (Trinkets) are slimmer, shorter and a bit dimmer, and clear away within 6 units of your wizard, so seven trinkets at once don't hide the fight (Pickups.OtherModsSize / OtherModsOpacity / OtherModsFadeDistance).

## 0.3.0

- Beams on items other mods drop, in their own colour (Trinkets uses this). Other mods call `LootBeamsApi.Show` through reflection; turn off with Pickups.OtherMods.

## 0.2.0

- Brighter beams: wider, taller and fully solid by default, with a near-white core down the middle.
- When an item drops, its beam starts bigger and brighter and settles to the normal look (Burst.Seconds, Burst.Scale).

## 0.1.0

- First release: a coloured beam above every Health Potion, Magnet and Artifact on the ground.
