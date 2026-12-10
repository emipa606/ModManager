# GitHub Copilot Instructions for Mod Manager (Continued) Mod

## Mod Overview and Purpose

Mod Manager (Continued) is a mod for RimWorld that aims to provide a cleaner and better mod management screen. It allows users to manage their mods more efficiently by providing separate lists for available and active mods, the ability to create and delete local copies of Steam mods, and the ability to create and load mod list backups. The mod also includes features such as a dialog to set a custom changenote when publishing an update, selectable background color, and undo/redo buttons.

## Key Features and Systems

### Mod Management
- **Separate Lists for Available and Active Mods:** Users can easily see which mods are available to install and which are currently active.
- **Local Copies of Steam Mods:** Users can create a local copy of any Steam mod to ensure that updates to the Steam version won't break their game in progress.
- **Mod List Backups:** Users can create and load mod lists, making it easier to switch between different configurations.
- **Mass Subscribe to Steam Mods:** Users can quickly install missing mods from their mod lists.
- **Search Filtering:** Users can filter mods by name, description, or other attributes.
- **Drag and Drop Activation and Reordering:** Users can easily activate or deactivate mods and change their load order.
- **Sorting:** About.xml `forceLoadBefore` and `forceLoadAfter` rules take precedence over conflicting ordinary load-order rules. Contradictory mandatory rules are reported as a cycle. Resetting the mod list sorts the default mods.
- **Keyboard Navigation:** Users can navigate through the mod lists using keyboard shortcuts.
- **Mod and Mod List Colouring:** Users can assign colors to individual mods or mod lists for better organization.
- **Mod Promotions:** When a Steam Workshop mod is selected, the mod manager will automatically look for other mods by the same author and show promotions for any mods the user doesn't already have.

### Mod Author Features
- **Manifest.xml File:** Modders can create a Manifest.xml file to enable features such as version checking, dependency checking, incompatibility checking, and load order hints.

### Publishing Features
- **Skip Countdown when Publishing:** Users can skip the countdown when publishing their mods.
- **Mods Can Be Tagged as Translations:** When publishing, users can tag their mods as translations.
- **Translation Checkbox Pre-Filled:** Mods already tagged as translations will have the translation-checkbox pre-filled.
- **Custom Changenote Dialog:** Users can set a custom changenote when publishing an update of a mod.
- **Selectable Background Color:** Users can select a background color for their mod.
- **Undo/Redo Buttons:** Users can undo or redo their changes when publishing their mods.

## Coding Patterns and Conventions

- **Code Structure:** The mod is organized into multiple folders, each containing related functionality. For example, the `ColourPicker` folder contains code for the color picker dialog, while the `FluffyUI` folder contains UI-related code.
- **Naming Conventions:** Variables, methods, and classes are named using camelCase. For example, `Dialog_ColourPicker`, `DoWindowContents`, and `DrawAlphaPicker`.
- **Comments:** The code is well-documented with comments explaining the purpose and functionality of each method and class.
- **Error Handling:** The mod includes error handling to ensure that any issues are logged and reported to the user.

## XML Integration

- **Manifest.xml:** The mod uses a Manifest.xml file to store information about the mod, such as its version, dependencies, and load order hints. The file is located in the `Source` folder of the mod.
- **About.xml:** The mod uses an About.xml file to provide information about the mod, such as its name, author, and dependencies. The file is located in the `Source` folder of the mod.
- **News Files:** The mod uses XML files to store news and update information. These files are located in the `Source/News` folder of the mod.

## Harmony Patching

- **Harmony:** The mod uses Harmony, a popular modding framework for RimWorld, to patch vanilla game code and add new functionality.
- **Patching Process:** The mod includes a Harmony patching process in the `Source` folder of the mod. The patching process is responsible for applying the necessary patches to the vanilla game code.

## Suggestions for Copilot

1. **C# Coding:** Use Copilot to generate C# code for new features or to help with refactoring existing code. Copilot can be used to generate methods, classes, and other code structures.
2. **XML Integration:** Use Copilot to generate XML code for new features or to help with editing existing XML files. Copilot can be used to generate XML tags, attributes, and other code structures.
3. **Harmony Patching:** Use Copilot to generate Harmony patches for new features or to help with refactoring existing patches. Copilot can be used to generate patch methods, patch targets, and other code structures.

By following these guidelines, you can help ensure that your mod is well-organized, well-documented, and easy to maintain.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

