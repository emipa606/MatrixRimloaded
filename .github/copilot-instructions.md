# GitHub Copilot Instructions for Matrix Rimloaded (Continued)

## Mod Overview and Purpose

Matrix Rimloaded (Continued) is a RimWorld mod that brings the Matrix movie experience to the game. The mod adds the Matrix psycast path called "Anomaly" and 8 new abilities inspired by the Matrix series, such as dodge bullets, jump across the map, take flight, and fist fight with superhuman speed. The mod aims to provide a balanced and vanilla-style experience while offering exciting new abilities.

## Key Features and Systems

- **Psycast Path**: The "Anomaly" psycast path introduces new abilities and skill teaching methods.
- **Abilities**: The mod includes 8 polished abilities, with 2 or 3 more planned.
- **Skill Hack**: Allows colonists to learn skills indefinitely with reduced experience points and an eight-day cooldown.
- **Bullet Dodge**: Enables colonists to dodge all incoming projectiles, including missiles and mortar shells.
- **Near-Invulnerability**: Reduces the caster's speed but increases their durability.
- **Resurrection**: Adds a new method to resurrect colonists.

## Coding Patterns and Conventions

- **Mod Structure**: The mod is structured with C# source files and XML definition files.
- **Harmony Patching**: The mod uses Harmony for patching existing RimWorld code to integrate new features.
- **Naming Conventions**: Use descriptive and consistent naming for classes, methods, and variables.
- **Comments**: Provide detailed comments in C# files to explain complex logic and XML files to describe definitions.

## XML Integration

The mod uses XML files to define new game elements such as abilities, hediffs, and sound effects. Here's an example of an XML definition file:

xml
<!-- AbilityDefs/AnomalyAbilities.xml -->
<Defs>
  <VEF.AbilityDef>
    <defName>Anomaly_BulletDodge</defName>
    <label>Dodge Bullets</label>
    <description>Allows the colonist to dodge all incoming projectiles.</description>
    <duration>3600</duration>
    <effecterDef>Effecter_BulletDodge</effecterDef>
  </VEF.AbilityDef>
</Defs>


## Harmony Patching

Harmony is used to patch existing RimWorld code to integrate new features. Here's an example of a Harmony patch in C#:

csharp
// Ability_Implode.cs
public class Ability_Implode : Ability
{
    public override void Cast()
    {
        // Custom logic for the implode ability
        base.Cast();
    }
}


## Suggestions for Copilot

- **C# Examples**: Provide examples of C# code for defining abilities, patching methods, and handling game events.
- **XML Examples**: Provide examples of XML files for defining new abilities, hediffs, and other game elements.
- **Harmony Patches**: Provide examples of Harmony patches to modify existing RimWorld code.
- **Modding Best Practices**: Provide guidelines on modding best practices, such as maintaining compatibility with other mods and ensuring balanced gameplay.

Feel free to ask Copilot for assistance with any specific coding tasks or questions related to modding RimWorld.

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

