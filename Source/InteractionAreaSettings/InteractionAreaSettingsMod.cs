using System;
using System.Linq;
using Mlie;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace InteractionAreaSettings;

[StaticConstructorOnStartup]
internal class InteractionAreaSettingsMod : Mod
{
    private const int ButtonSpacer = 200;

    private const float ColumnSpacer = 0.1f;

    /// <summary>
    ///     The instance of the settings to be read by the mod
    /// </summary>
    public static InteractionAreaSettingsMod Instance;

    private static readonly Vector2 buttonSize = new(120f, 25f);

    private static readonly Vector2 iconSize = new(24f, 24f);
    private static readonly Vector2 imageSize = new(128f, 128f);

    private static float leftSideWidth;

    private static Listing_Standard listingStandard;

    private static Vector2 tabsScrollPosition;

    private static string currentVersion;
    private static readonly Vector2 searchSize = new(280f, 24f);
    private static string searchText = "";


    /// <summary>
    ///     The private settings
    /// </summary>
    public readonly InteractionAreaSettingsModSettings Settings;


    /// <summary>
    ///     Constructor
    /// </summary>
    /// <param name="content"></param>
    public InteractionAreaSettingsMod(ModContentPack content)
        : base(content)
    {
        Instance = this;
        currentVersion = VersionFromManifest.GetVersionFromModMetaData(content.ModMetaData);
        Settings = GetSettings<InteractionAreaSettingsModSettings>();
    }

    private static string SelectedDef { get; set; } = "Settings";

    /// <summary>
    ///     The settings-window
    /// </summary>
    /// <param name="inRect"></param>
    public override void DoSettingsWindowContents(Rect inRect)
    {
        base.DoSettingsWindowContents(inRect);

        var rect2 = inRect.ContractedBy(1);
        leftSideWidth = rect2.ContractedBy(10).width / 5 * 2;

        listingStandard = new Listing_Standard();

        drawOptions(rect2);
        drawTabsList(rect2);
        Settings.Write();
    }

    /// <summary>
    ///     The title for the mod-settings
    /// </summary>
    /// <returns></returns>
    public override string SettingsCategory()
    {
        return "Interaction Area Settings";
    }

    private static void drawButton(Action action, string text, Vector2 pos)
    {
        var rect = new Rect(pos.x, pos.y, buttonSize.x, buttonSize.y);
        if (!Widgets.ButtonText(rect, text, true, false, Color.white))
        {
            return;
        }

        SoundDefOf.Designate_DragStandard_Changed.PlayOneShotOnCamera();
        action();
    }

    public override void WriteSettings()
    {
        base.WriteSettings();
        Main.UpdateBuildings();
    }

    private static void drawIcon(ThingDef thingDef, Rect rect)
    {
        if (thingDef?.graphicData?.Graphic?.MatSingle?.mainTexture == null)
        {
            return;
        }

        var texture2D = thingDef.graphicData.Graphic.MatSingle.mainTexture;
        if (thingDef.graphicData.graphicClass == typeof(Graphic_Random))
        {
            texture2D = ((Graphic_Random)thingDef.graphicData.Graphic).FirstSubgraphic().MatSingle.mainTexture;
        }

        if (thingDef.graphicData.graphicClass == typeof(Graphic_Multi))
        {
            texture2D = ((Graphic_Multi)thingDef.graphicData.Graphic).MatNorth.mainTexture;
        }

        if (texture2D.width != texture2D.height)
        {
            var ratio = (float)texture2D.width / texture2D.height;

            if (ratio < 1)
            {
                rect.x += (rect.width - (rect.width * ratio)) / 2;
                rect.width *= ratio;
            }
            else
            {
                rect.y += (rect.height - (rect.height / ratio)) / 2;
                rect.height /= ratio;
            }
        }

        GUI.DrawTexture(rect, texture2D);
    }

    private void drawOptions(Rect rect)
    {
        var optionsOuterContainer = rect.ContractedBy(10);
        optionsOuterContainer.x += leftSideWidth + ColumnSpacer;
        optionsOuterContainer.width -= leftSideWidth + ColumnSpacer;
        Widgets.DrawBoxSolid(optionsOuterContainer, Color.grey);
        var optionsInnerContainer = optionsOuterContainer.ContractedBy(1);
        Widgets.DrawBoxSolid(optionsInnerContainer, new ColorInt(42, 43, 44).ToColor);
        var frameRect = optionsInnerContainer.ContractedBy(10);
        frameRect.x = leftSideWidth + ColumnSpacer + 20;
        frameRect.y += 15;
        frameRect.height -= 15;
        var contentRect = frameRect;
        contentRect.x = 0;
        contentRect.y = 0;

        switch (SelectedDef)
        {
            case null:
                return;
            case "Settings":
            {
                listingStandard.Begin(frameRect);
                Text.Font = GameFont.Medium;
                listingStandard.Label("IAS.settings".Translate());
                Text.Font = GameFont.Small;
                listingStandard.Gap();

                if (Main.HaveAnySavedSettings())
                {
                    var labelPoint = listingStandard.Label("IAS.resetall.label".Translate(), -1F,
                        "IAS.resetall.tooltip".Translate());
                    drawButton(() =>
                        {
                            Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(
                                "IAS.resetall.confirm".Translate(),
                                Main.ResetToVanilla));
                        }, "IAS.resetall.button".Translate(),
                        new Vector2(labelPoint.position.x + ButtonSpacer, labelPoint.position.y));
                }
                else
                {
                    listingStandard.Gap(buttonSize.y);
                }

                listingStandard.CheckboxLabeled("IAS.logging.label".Translate(), ref Settings.VerboseLogging,
                    "IAS.logging.tooltip".Translate());
                if (currentVersion != null)
                {
                    listingStandard.Gap();
                    GUI.contentColor = Color.gray;
                    listingStandard.Label("IAS.version.label".Translate(currentVersion));
                    GUI.contentColor = Color.white;
                }

                break;
            }

            default:
            {
                var currentDef = DefDatabase<ThingDef>.GetNamedSilentFail(SelectedDef);
                listingStandard.Begin(frameRect);
                if (currentDef == null)
                {
                    listingStandard.Label("IAS.error.thing".Translate(SelectedDef));
                    break;
                }

                Text.Font = GameFont.Medium;
                var labelPoint = listingStandard.Label((TaggedString)currentDef.label.CapitalizeFirst(), -1F,
                    currentDef.defName);
                Text.Font = GameFont.Small;
                var modName = currentDef.modContentPack?.Name;
                var modId = currentDef.modContentPack?.PackageId;
                if (currentDef.modContentPack != null)
                {
                    listingStandard.Label((TaggedString)$"{modName}", -1F, modId);
                }
                else
                {
                    listingStandard.Gap();
                }

                var description = currentDef.description;
                if (!string.IsNullOrEmpty(description))
                {
                    if (description.Length > 400)
                    {
                        description = $"{description[..400]}...";
                    }

                    Widgets.Label(new Rect(labelPoint.x, labelPoint.y + 50, 320, 150), description);
                }

                listingStandard.Gap(150);

                var iconRect = new Rect(labelPoint.x + 325, labelPoint.y + 5, imageSize.x, imageSize.y);

                drawIcon(currentDef, iconRect);

                listingStandard.GapLine();

                if (!Instance.Settings.BuildingInSameRoom.TryGetValue(currentDef.defName, out var currentSameRoomValue))
                {
                    currentSameRoomValue = Main.VanillaBuildingInSameRoom[currentDef.defName];
                }

                listingStandard.CheckboxLabeled("IAS.sameroom".Translate(), ref currentSameRoomValue,
                    "IAS.sameroom.tooltip".Translate());
                if (currentSameRoomValue != Main.VanillaBuildingInSameRoom[currentDef.defName])
                {
                    Instance.Settings.BuildingInSameRoom[currentDef.defName] = currentSameRoomValue;
                }
                else
                {
                    Instance.Settings.BuildingInSameRoom.Remove(currentDef.defName);
                }

                listingStandard.Gap();

                if (!Instance.Settings.BuildingRectWidth.TryGetValue(currentDef.defName, out var currentWidth))
                {
                    currentWidth = Main.VanillaBuildingRectWidth[currentDef.defName];
                }

                currentWidth = (int)listingStandard.SliderLabeled("IAS.rectwidth".Translate(currentWidth), currentWidth,
                    1f, 40f,
                    tooltip: "IAS.rectwidth.tooltip".Translate());

                if (currentWidth != Main.VanillaBuildingRectWidth[currentDef.defName])
                {
                    Instance.Settings.BuildingRectWidth[currentDef.defName] = currentWidth;
                }
                else
                {
                    Instance.Settings.BuildingRectWidth.Remove(currentDef.defName);
                }

                listingStandard.Gap();

                if (!Instance.Settings.BuildingDistanceRange.TryGetValue(currentDef.defName,
                        out var currentDistanceRange))
                {
                    currentDistanceRange = Main.VanillaBuildingDistanceRange[currentDef.defName];
                }

                listingStandard.Label("IAS.distancerange".Translate(),
                    tooltip: "IAS.distancerange.tooltip".Translate());
                listingStandard.IntRange(ref currentDistanceRange, 0, 40);

                if (currentDistanceRange != Main.VanillaBuildingDistanceRange[currentDef.defName])
                {
                    Instance.Settings.BuildingDistanceRange[currentDef.defName] = currentDistanceRange;
                }
                else
                {
                    Instance.Settings.BuildingDistanceRange.Remove(currentDef.defName);
                }

                listingStandard.Gap();

                if (Main.HaveAnySavedSettings(currentDef.defName) &&
                    listingStandard.ButtonText("IAS.reset.button".Translate()))
                {
                    Main.ResetToVanilla(currentDef.defName);
                }

                break;
            }
        }

        listingStandard.End();
    }

    private static void drawTabsList(Rect rect)
    {
        var scrollContainer = rect.ContractedBy(10);
        scrollContainer.width = leftSideWidth;
        Widgets.DrawBoxSolid(scrollContainer, Color.grey);
        var innerContainer = scrollContainer.ContractedBy(1);
        Widgets.DrawBoxSolid(innerContainer, new ColorInt(42, 43, 44).ToColor);
        var tabFrameRect = innerContainer.ContractedBy(5);
        tabFrameRect.y += 15;
        tabFrameRect.height -= 15;

        searchText =
            Widgets.TextField(
                new Rect(
                    scrollContainer.position + new Vector2(5, 46),
                    searchSize),
                searchText);
        TooltipHandler.TipRegion(new Rect(
            scrollContainer.position + new Vector2(5, 46),
            searchSize), "IAS.search".Translate());
        GUI.DrawTexture(new Rect(scrollContainer.position + new Vector2(5 + searchSize.x, 46), iconSize), Main.Search);
        var tabContentRect = tabFrameRect;
        tabContentRect.x = 0;
        tabContentRect.y = 0;
        tabContentRect.width -= 20;
        var allFacilities = Main.AllBuildings.OrderBy(def => def.label).ToList();
        if (!string.IsNullOrEmpty(searchText))
        {
            allFacilities = allFacilities.Where(def =>
                def.label.ToLower().Contains(searchText.ToLower()) ||
                def.modContentPack?.Name.ToLower().Contains(searchText.ToLower()) == true).ToList();
        }

        const int listAddition = 50;

        tabContentRect.height = (allFacilities.Count * 25f) + listAddition;
        Widgets.BeginScrollView(tabFrameRect, ref tabsScrollPosition, tabContentRect);
        listingStandard.Begin(tabContentRect);
        if (listingStandard.ListItemSelectable("IAS.settings".Translate(), Color.yellow,
                out _, SelectedDef == "Settings"))
        {
            SelectedDef = SelectedDef == "Settings" ? null : "Settings";
        }


        listingStandard.ListItemSelectable(null, Color.yellow, out _);
        foreach (var thingDef in allFacilities)
        {
            if (Main.HaveAnySavedSettings(thingDef.defName))
            {
                GUI.color = Color.green;
            }

            if (listingStandard.ListItemSelectable(thingDef.label.CapitalizeFirst(), Color.yellow,
                    out var position,
                    SelectedDef == thingDef.defName))
            {
                SelectedDef = SelectedDef == thingDef.defName ? null : thingDef.defName;
            }

            GUI.color = Color.white;
            position.x = position.x + tabContentRect.width - iconSize.x;
            drawIcon(thingDef, new Rect(position, iconSize));
        }

        listingStandard.End();
        Widgets.EndScrollView();
    }
}