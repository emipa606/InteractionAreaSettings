using System.Collections.Generic;
using Verse;

namespace InteractionAreaSettings;

/// <summary>
///     Definition of the settings for the mod
/// </summary>
internal class InteractionAreaSettingsModSettings : ModSettings
{
    public Dictionary<string, IntRange> BuildingDistanceRange = new();

    public Dictionary<string, bool> BuildingInSameRoom = new();

    public Dictionary<string, int> BuildingRectWidth = new();
    public bool VerboseLogging;

    private List<string> buildingDistanceRangeKeys;

    private List<IntRange> buildingDistanceRangeValues;

    private List<string> buildingInSameRoomKeys;

    private List<bool> buildingInSameRoomValues;

    private List<string> buildingRectWidthKeys;

    private List<int> buildingRectWidthValues;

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