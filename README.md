# Andoya Spaceport [![License: MIT](https://img.shields.io/badge/code-MIT-yellow.svg)](LICENSE) [![License: CC BY 4.0](https://img.shields.io/badge/art-CC%20BY%204.0-lightgrey.svg)](LICENSE-ART)

A launch site for [Kitten Space Agency](https://ahwoo.com/app/100000/kitten-space-agency) at Andoya, an island in northern Norway at 69 degrees north. It adds "Andoya Spaceport" to the launch site list of the vehicle editor. No stock launch site is changed.

## Compatibility

Validated against KSA build version **2026.12.16.6121**.

[![Watch the Prisma launch video](https://img.youtube.com/vi/jkoOCArH9X4/maxresdefault.jpg)](https://youtu.be/jkoOCArH9X4)

*The launch video, made in the game with these mods.*

![The pad and the tank farm in low sun](images/listing/pad-and-tanks.jpg)

## What is in it

- One launch pad on a quay, with a flame trench to the sea, rock armour and a road.
- Access tower, light masts, pipe racks, valve skids, tank farm, containers, a hall, a trailer and a wheel loader.
- Lamps that light the pad at night and fade in when the sun sinks below 8 degrees.
- Sun shadows of the whole site when the vessel shadows are on in the graphics settings. The game draws no shadows for launch sites, so the mod adds them.
- A kitten can walk the tower stairs and the open flame trench.
- A ground station with the range of the stock launch pads, so an uncrewed vehicle on the pad has a signal.

![Night at the site](images/listing/night.jpg)

## Launching

Keep legs, fins and boosters within about 15 m of the vehicle axis; a base wider than about 28 m does not fit the pad. At 69 degrees north the sun does not rise for some weeks around the winter solstice, so a new game can start in the dark.

The layout of the pad and the tank farm follows public aerial pictures; the other sizes are estimates. The site stands about 1.5 km west-north-west of the real pad, because the game terrain there is a hillside.

## Install

Install [StarMap](https://github.com/StarMapLoader/StarMap) too. KSA has ground clutter exclusion zones for six launch pads on a planet, and the six stock pads use all of them. Andoya Spaceport is the seventh launch pad of Earth, so the code part of the mod lets the game skip the zone for it; without that code, the game stops while it loads when ground clutter is on. The code part also adds the pad lamps and the site shadows. Without StarMap, turn off ground clutter in the graphics settings.

- Borea: install Andoya Spaceport from the content list.
- By hand: copy `AndoyaSpaceport` from the release zip into `Documents/My Games/Kitten Space Agency/mods/` and enable it.

To remove the mod, delete its folder.

Works well with [Prisma by Purrline Rocketworks](https://github.com/Maximilian-Nesslauer/KSA-PurrlinePrisma), a small launcher that fits the pad.

## Build the code

The release zip has the built `AndoyaSpaceport.dll`; git has only the source in `src/`. Build with `dotnet build -c Release` in `src/` and `-p:KsaDir=<KSA install folder>` `-p:StarMapDir=<folder with 0Harmony.dll>` (or the environment variables `KSA_DIR` and `STARMAP_DIR`), then copy the DLL into the mod folder.

## Licence

Code and game data: MIT ([LICENSE](LICENSE)). Meshes, textures and pictures: CC BY 4.0 ([LICENSE-ART](LICENSE-ART)). Credits: [NOTICE.md](NOTICE.md).

## Links

[Forum thread](https://forums.ahwoo.com/forums/kitten-space-agency/mod-releases/andoya-spaceport.1635/) | [Issues](https://github.com/Maximilian-Nesslauer/KSA-AndoyaSpaceport/issues)
