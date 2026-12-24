# Changelog

## 1.1.3

- Draw the shadows of the site in the same way as KSA 2026.12.16.6121, which now sets the size of the sun shadow map while it draws. The shadows of the site stay right when that size is changed in the shadow debug window of the running game. Nothing else changes, and 1.1.2 works on this game build too.
- Mark the mod as compatible with KSA 2026.12.16.6121.

## 1.1.2

- Fix the game stopping while it loads with ground clutter on in KSA 2026.12.7.6067. The game has ground clutter exclusion zones for six launch pads on a planet, the six stock pads use all of them, and the site is the seventh launch pad of Earth. The code part of the mod now fills the six zones of the stock pads and skips the site instead of stopping. This needs StarMap; without StarMap, turn off ground clutter.
- Add a ground station to the site with the range of the stock launch pads, so an uncrewed vehicle on the pad has a signal.
- Mark the mod as compatible with KSA 2026.12.7.6067.

## 1.1.1

- Mark the mod as compatible with KSA 2026.11.25.5949. No functional changes.

## 1.1.0

- Move the launch site about 390 m north-west to the new coast of KSA 2026.11.16.5901. In this game build the terrain at the old place changed, and the pad stood in a pit about 16 m deep, away from the water. The pad, the buildings, the lamps and the colliders are the same as in 1.0.2.
- Saves: a vehicle that stands on the pad or near the site in a save from 1.0.x stays at its old position, which is now inside the ground. Launch or recover such vehicles before you update, or start them again from the launch menu. New launches use the new pad.

## 1.0.2

- Update the documented game build to KSA 2026.11.16.5901. No functional changes.

## 1.0.1

Correct texture coordinates on two hidden surfaces, validated against KSA build version 2026.11.10.5801. The ground skirt under the site had no texture area, and the faces in the corner of the rock armour where the causeway leaves the quay had their texture coordinates on a line. The game builds the surface shading of a face from its texture coordinates, so these faces had no valid shading data. The skirt now has a plain texture area of its own, and the armour corner takes the rock texture at its true width. Both surfaces are covered by the terrain or by the rock slopes, so the site looks the same as before. Only the meshes and the textures of these faces changed: the layout of the site, its colliders, the code part and saved games are the same as in 1.0.0.

## 1.0.0

First release, validated against KSA build version 2026.11.10.5801: the launch site Andoya Spaceport on Earth with one pad, tower, tank farm and hall, lamps at night, sun shadows, and walkable tower stairs and flame trench.
