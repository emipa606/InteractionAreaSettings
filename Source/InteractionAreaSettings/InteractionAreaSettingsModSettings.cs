using System.Collections.Generic;
using Verse;

namespace InteractionAreaSettings;

/// <summary>
///     Definition of the settings for the mod
/// </summary>
internal class InteractionAreaSettingsModSettings : ModSettings
{
    public Dictionary<string, IntRange> BuildingDistanceRange = new();

    private List<string> buildingDistanceRangeKeys;

    private List<IntRange> buildingDistanceRangeValues;

    public Dictionary<string, bool> BuildingInSameRoom = new();

    private List<string> buildingInSameRoomKeys;

    private List<bool> buildingInSameRoomValues;

    public Dictionary<string, int> BuildingRectWidth = new();

    private List<string> buildingRectWidthKeys;

    private List<int> buildingRectWidthValues;
    public bool VerboseLogging;

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref VerboseLogging, "VerboseLogging");
        Scribe_Collections.Look(ref BuildingInSameRoom, "BuildingInSameRoom", LookMode.Value,
            LookMode.Value,
            ref buildingInSameRoomKeys, ref buildingInSameRoomValues);
        Scribe_Collections.Look(ref BuildingDistanceRange, "BuildingDistanceRange", LookMode.Value,
            LookMode.Value,
            ref buildingDistanceRangeKeys, ref buildingDistanceRangeValues);
        Scribe_Collections.Look(ref BuildingRectWidth, "BuildingRectWidth", LookMode.Value,
            LookMode.Value,
            ref buildingRectWidthKeys, ref buildingRectWidthValues);
    }
}