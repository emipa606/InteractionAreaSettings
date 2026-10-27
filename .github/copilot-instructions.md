# GitHub Copilot Instructions for RimWorld Interaction-Area Settings Mod

## Mod Overview and Purpose
The **Interaction-Area Settings** mod for RimWorld allows players to customize the interaction area of joy-objects like Televisions and Horseshoe-pins. The mod provides settings to modify the size of the interaction area, the distance of the interaction area from the object, and whether pawns need to be in the same room to interact. The idea behind this mod is inspired by the **Linkable Settings** mod.

## Key Features and Systems
### Interaction Area Customization
- **Area Size**: Players can adjust the size of the interaction area to suit their gameplay preferences.
- **Placement Distance**: The mod allows players to set the distance of the interaction area from the object.
- **Same Room Requirement**: Players can configure whether pawns need to be in the same room to interact with the object.

### Mod Settings Interface
- **Settings Window**: A user-friendly settings window that allows players to easily adjust the interaction area settings.
- **Save and Reset Options**: Players can save their custom settings and reset them to vanilla values.

## Coding Patterns and Conventions
### C# Best Practices
- **Namespaces**: Use meaningful namespaces to organize code logically. For example, `Mlie.InteractionAreaSettings`.
- **Class Naming**: Use PascalCase for class names, such as `InteractionAreaSettingsMod`.
- **Method Naming**: Use camelCase for method names, such as `DoSettingsWindowContents`.
- **Code Comments**: Use XML comments for public members to provide clear documentation.

### XML Integration
The mod does not currently include XML files. However, if XML integration is required in the future, it should follow RimWorld's XML conventions, such as:
- Using XML attributes to define properties.
- Ensuring XML files are well-structured and validated against RimWorld's XML schema.

## Harmony Patching
The mod uses Harmony to patch the game's existing behavior. Key patches include:
- **Interaction Area Calculation**: Patching the method responsible for calculating the interaction area to apply custom settings.
- **Settings Save/Load**: Patching the save/load methods to handle custom interaction area settings.

### Harmony Patching Best Practices
- **Patch IDs**: Use unique and descriptive patch IDs to avoid conflicts.
- **Patch Methods**: Ensure patch methods are efficient and do not introduce performance bottlenecks.
- **Versioning**: Use versioning in patch IDs to manage changes over time.

## Suggestions for Copilot
1. **Generate Code Snippets**: Provide code snippets for common tasks, such as creating a new settings category or exposing data.
2. **Provide XML Templates**: Offer XML templates for new XML definitions, following RimWorld's conventions.
3. **Generate Harmony Patches**: Assist in generating Harmony patches for modifying existing game behavior.
4. **Suggest Best Practices**: Offer suggestions for coding patterns and conventions to ensure code quality and maintainability.
5. **Provide Documentation**: Generate XML comments for public members to improve code documentation.

## Example C# Code Snippets
### Creating a New Settings Category
csharp
public class InteractionAreaSettingsMod : Mod
{
    public InteractionAreaSettingsModModSettings settings;

    public InteractionAreaSettingsMod(ModContentPack content) : base(content)
    {
        settings = GetSettings<InteractionAreaSettingsModSettings>();
    }

    public override void DoSettingsWindowContents(Listing_Standard list)
    {
        list.Label("Interaction Area Settings");
        settings.AreaSize = list.SliderLabeled("Area Size", settings.AreaSize, 1f, 10f);
        settings.PlacementDistance = list.SliderLabeled("Placement Distance", settings.PlacementDistance, 1f, 10f);
        settings.SameRoomRequired = list.CheckboxLabeled("Same Room Required", settings.SameRoomRequired);
    }
}


### Exposing Data
csharp
public class InteractionAreaSettingsModSettings : ModSettings
{
    public float AreaSize = 5f;
    public float PlacementDistance = 2f;
    public bool SameRoomRequired = true;

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref AreaSize, "areaSize");
        Scribe_Values.Look(ref PlacementDistance, "placementDistance");
        Scribe_Values.Look(ref SameRoomRequired, "sameRoomRequired");
    }
}


### Generating Harmony Patches
csharp
[HarmonyPatch(typeof(Building_JoySource), "GetRadius")]
public static class InteractionAreaSettings_GetRadius_Patch
{
    [HarmonyPostfix]
    public static void Postfix(Building_joySource __instance, ref float __result)
    {
        var settings = LoadedModManager.GetMod<InteractionAreaSettingsMod>().GetSettings<InteractionAreaSettingsModSettings>();
        __result = settings.AreaSize;
    }
}


By following these guidelines and suggestions, you can effectively use GitHub Copilot to enhance your RimWorld modding experience.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

