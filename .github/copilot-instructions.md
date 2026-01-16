# GitHub Copilot Instructions for Interaction Area Settings Mod

## Mod Overview and Purpose

**Mod Name**: Interaction Area Settings

The Interaction Area Settings mod is designed to enhance building interaction areas within RimWorld. It allows players to customize the interaction zones for certain buildings, specifically focusing on joy-focused structures like Televisions and Horseshoe pins. The modification empowers players with the flexibility to control interaction area size, placement relative to the structure, and whether pawns must be in the same room to interact with these objects.

This project was inspired by an idea from FluffyXai and aims to enrich gameplay by providing tailored building interaction settings. The mod is purely a hobby project, and while donations are not necessary, they are appreciated.

## Key Features and Systems

- **Customizable Interaction Areas**: Adjust the size of interaction zones, allowing greater or lesser distances for pawns to use certain joy objects.
- **Flexible Placement**: Define how far away pawns can stand while interacting with objects like Televisions or Horseshoe pins.
- **Room Requirements**: Determine if pawns need to be in the same room as the interaction object, adding a layer of depth to spatial planning and room design.

## Coding Patterns and Conventions

- **Language**: C#
- **Framework**: .NET Framework 4.7.2
- **Coding Conventions**: Ensure all class names begin with an uppercase letter and methods follow CamelCase. Internal classes are used for mod and settings configurations to encapsulate functionality within the mod-specific domain.
  
The following files and their purposes within the project:
- **InteractionAreaSettings.cs**: Defines the main static class that handles the overarching logic for the mod's interaction settings.
- **InteractionAreaSettingsMod.cs**: Contains the `InteractionAreaSettingsMod` class which extends the `Mod` class, integrating the custom settings into the RimWorld game environment.
- **InteractionAreaSettingsSettings.cs**: Manages the `InteractionAreaSettingsSettings` class, which extends `ModSettings` and handles persisting and retrieving mod configuration settings.

## XML Integration

This mod does not rely heavily on XML but it ties settings into RimWorld’s game options menu, where interactions and configurations are handled programmatically. When working with XML in RimWorld mods, ensure that elements and attributes follow the RimWorld XML schema guidelines for compatibility.

## Harmony Patching

**Introduction to Harmony Usage**:
- **Harmony** is a crucial library for RimWorld modding, allowing modifications of core game methods without direct changes to the game's assemblies.
- For this mod, if needed, Harmony patches could alter methods related to calculating interaction area checks, enabling the custom settings to be dynamically integrated into the game’s logic.

Place Harmony patches using a static constructor and apply them to the appropriate classes or methods. Ensure each patch is well-documented and tested to avoid conflicts with other mods.

## Suggestions for GitHub Copilot

- **Class Implementation**: Request class stubs for handling specific features, such as defining new interaction logic or UI components.
- **Method Signatures**: Use Copilot to auto-generate method signatures based on descriptive comments for efficient development.
- **Harmony Patch Examples**: Ask Copilot for examples on setting up simple Harmony patches to fix or change specific interaction mechanics.
- **XML Import**: For potential XML extension, leverage Copilot to create schema-consistent XML snippets with guidelines for integration within RimWorld's XML framework.
- **Edge Case Handling**: Use suggestions to identify and handle game-specific edge cases such as uncommon pawn behaviors or rare object interaction scenarios.

These instructions can help effectively integrate GitHub Copilot into the development process for the Interaction Area Settings mod, ensuring a smooth coding experience and the successful implementation of your ideas.
