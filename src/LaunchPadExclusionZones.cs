using System.Runtime.CompilerServices;
using Brutal.Numerics;
using HarmonyLib;
using KSA;

namespace AndoyaSpaceport;

/// <summary>
/// Keeps the game from stopping at load when a body has a location after its sixth launch pad.
/// GroundClutterPlacementData.PopulateLaunchPadExclusionZones gives each launch pad of a body (a LandmarkReference
/// with IsLaunchPad and a static object with a FootprintRadius above 0) one of the
/// ClutterCubeCellGrid.MAX_LAUNCH_PAD_EXCLUSION_ZONES ground clutter exclusion zones, but it throws for every location
/// that comes after the sixth pad. Stock Earth has six pads at the end of its Locations list, so each location that a
/// mod appends to Earth stops the PlanetRenderer constructor when ground clutter is on.
/// The prefix does the same fill without the throw: the first six pads get their zones as in the game, a later pad
/// gets none (one log line names those pads), and all other locations are skipped. The Locations list itself does not
/// change. The zones depend only on the Locations list, so more than one mod can carry this prefix: each copy writes
/// the same zones, in any order, and no copy has to know of the others.
/// </summary>
internal static class LaunchPadExclusionZones
{
    private const int ZoneCount = ClutterCubeCellGrid.MAX_LAUNCH_PAD_EXCLUSION_ZONES;

    private static Action<string> _log = _ => { };
    private static bool _warned;
    private static bool _patched;

    // Patches once per process and returns false when the patch is already in place, so a second call of the mod
    // hooks does not add a second copy of the prefix.
    internal static bool Install(Harmony harmony, Action<string> log)
    {
        if (_patched)
            return false;
        _log = log;
        // The constant is copied into this assembly at build time, so a game build with another zone count would
        // make the fill write past the array or leave zones unset.
        int runtimeCount = Unsafe.SizeOf<GroundClutterGpuResources.ExclusionZoneArray>() / Unsafe.SizeOf<float4>();
        if (runtimeCount != ZoneCount)
            throw new InvalidOperationException("The game has " + runtimeCount + " launch pad exclusion zones, this build expects " + ZoneCount + ".");
        harmony.Patch(AccessTools.Method(typeof(GroundClutterPlacementData), "PopulateLaunchPadExclusionZones"),
            prefix: new HarmonyMethod(typeof(LaunchPadExclusionZones), nameof(Prefix)));
        _patched = true;
        return true;
    }

    // Harmony gives the private field GroundClutterPlacementData._celestial as ____celestial. The game calls this once
    // per clutter ecotype of a body, while it builds the renderers.
    private static bool Prefix(ref GroundClutterGpuResources.ExclusionZoneArray zones, Celestial ____celestial)
    {
        int i = 0;
        try
        {
            List<string>? dropped = null;
            CelestialTemplate? body = ____celestial.BodyTemplate;
            if (body != null)
            {
                foreach (LocationReference location in body.Locations)
                {
                    if (location is not LandmarkReference { IsLaunchPad: true } pad)
                        continue;
                    StaticObject? staticObject = pad.GetStaticObject();
                    if (staticObject == null || staticObject.FootprintRadius <= 0.0)
                        continue;
                    if (i >= ZoneCount)
                    {
                        (dropped ??= new List<string>()).Add(pad.Key);
                        continue;
                    }
                    float w = (float)((staticObject.FootprintRadius + LocationReference.CLUTTER_CLEARANCE_METERS) / ____celestial.MeanRadius);
                    zones[i] = new float4(float3.Pack(pad.ForwardCcf), w);
                    i++;
                }
            }
            if (dropped != null && !_warned)
            {
                _warned = true;
                _log("[AndoyaSpaceport clutter] " + ____celestial.Id + " has more than " + ZoneCount + " launch pads; ground clutter can grow at: " + string.Join(", ", dropped));
            }
        }
        catch (Exception e)
        {
            if (!_warned)
            {
                _warned = true;
                _log("[AndoyaSpaceport clutter] FAILED to fill the exclusion zones, the zones after " + i + " stay empty: " + e);
            }
        }
        for (; i < ZoneCount; i++)
            zones[i] = float4.Zero;
        return false;
    }
}
