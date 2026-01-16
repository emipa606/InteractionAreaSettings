using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace InteractionAreaSettings;

[StaticConstructorOnStartup]
public static class Main
{
    public static readonly List<ThingDef> AllBuildings;

    public static readonly Dictionary<string, bool> VanillaBuildingInSameRoom = new();

    public static readonly Dictionary<string, int> VanillaBuildingRectWidth = new();

    public static readonly Dictionary<string, IntRange> VanillaBuildingDistanceRange = new();

    public static readonly Texture2D Search = ContentFinder<Texture2D>.Get("Icons/magnify");

    static Main()
    {
        AllBuildings = DefDatabase<ThingDef>.AllDefsListForReading
            .Where(def => def.building != null && !def.IsFrame &&
                          (def.building.watchBuildingStandRectWidth != 3 ||
                           def.building.watchBuildingStandDistanceRange != IntRange.One ||
                           def.building.watchBuildingInSameRoom)).ToList();
        InteractionAreaSettingsMod.Instance.Settings.BuildingInSameRoom ??= new Dictionary<string, bool>();

        InteractionAreaSettingsMod.Instance.Settings.BuildingRectWidth ??= new Dictionary<string, int>();

        InteractionAreaSettingsMod.Instance.Settings.BuildingDistanceRange ??= new Dictionary<string, IntRange>();

        saveVanilla();
        UpdateBuildings();
    }

    public static void UpdateBuildings()
    {
        foreach (var buildingDef in AllBuildings)
        {
            buildingDef.building.watchBuildingInSameRoom =
                InteractionAreaSettingsMod.Instance.Settings.BuildingInSameRoom.TryGetValue(buildingDef.defName,
                    out var sameRoom)
                    ? sameRoom
                    : VanillaBuildingInSameRoom[buildingDef.defName];

            buildingDef.building.watchBuildingStandRectWidth =
                InteractionAreaSettingsMod.Instance.Settings.BuildingRectWidth.TryGetValue(buildingDef.defName,
                    out var rectWidth)
                    ? rectWidth
                    : VanillaBuildingRectWidth[buildingDef.defName];

            buildingDef.building.watchBuildingStandDistanceRange =
                InteractionAreaSettingsMod.Instance.Settings.BuildingDistanceRange.TryGetValue(buildingDef.defName,
                    out var distanceRange)
                    ? distanceRange
                    : VanillaBuildingDistanceRange[buildingDef.defName];
        }
    }

    public static bool HaveAnySavedSettings()
    {
        return InteractionAreaSettingsMod.Instance.Settings.BuildingInSameRoom.Any() ||
               InteractionAreaSettingsMod.Instance.Settings.BuildingRectWidth.Any() ||
               InteractionAreaSettingsMod.Instance.Settings.BuildingDistanceRange.Any();
    }

    public static bool HaveAnySavedSettings(string defName)
    {
        return InteractionAreaSettingsMod.Instance.Settings.BuildingInSameRoom.ContainsKey(defName) ||
               InteractionAreaSettingsMod.Instance.Settings.BuildingRectWidth.ContainsKey(defName) ||
               InteractionAreaSettingsMod.Instance.Settings.BuildingDistanceRange.ContainsKey(defName);
    }

    private static void saveVanilla()
    {
        foreach (var buildingDef in AllBuildings)
        {
            VanillaBuildingInSameRoom[buildingDef.defName] = buildingDef.building.watchBuildingInSameRoom;
            VanillaBuildingRectWidth[buildingDef.defName] = buildingDef.building.watchBuildingStandRectWidth;
            VanillaBuildingDistanceRange[buildingDef.defName] = buildingDef.building.watchBuildingStandDistanceRange;
        }
    }

    public static void ResetToVanilla(string defName)
    {
        var buildingDef = DefDatabase<ThingDef>.GetNamedSilentFail(defName);

        if (!VanillaBuildingRectWidth.TryGetValue(buildingDef.defName, out _))
        {
            return;
        }

        buildingDef.building.watchBuildingInSameRoom = VanillaBuildingInSameRoom[buildingDef.defName];
        buildingDef.building.watchBuildingStandRectWidth = VanillaBuildingRectWidth[buildingDef.defName];
        buildingDef.building.watchBuildingStandDistanceRange = VanillaBuildingDistanceRange[buildingDef.defName];
        InteractionAreaSettingsMod.Instance.Settings.BuildingInSameRoom.Remove(buildingDef.defName);
        InteractionAreaSettingsMod.Instance.Settings.BuildingRectWidth.Remove(buildingDef.defName);
        InteractionAreaSettingsMod.Instance.Settings.BuildingDistanceRange.Remove(buildingDef.defName);
    }

    public static void ResetToVanilla()
    {
        foreach (var buildingDef in AllBuildings)
        {
            if (!VanillaBuildingRectWidth.TryGetValue(buildingDef.defName, out _))
            {
                continue;
            }

            buildingDef.building.watchBuildingInSameRoom = VanillaBuildingInSameRoom[buildingDef.defName];
            buildingDef.building.watchBuildingStandRectWidth = VanillaBuildingRectWidth[buildingDef.defName];
            buildingDef.building.watchBuildingStandDistanceRange = VanillaBuildingDistanceRange[buildingDef.defName];
        }

        InteractionAreaSettingsMod.Instance.Settings.BuildingRectWidth = new Dictionary<string, int>();
        InteractionAreaSettingsMod.Instance.Settings.BuildingInSameRoom = new Dictionary<string, bool>();
        InteractionAreaSettingsMod.Instance.Settings.BuildingDistanceRange = new Dictionary<string, IntRange>();
    }
}