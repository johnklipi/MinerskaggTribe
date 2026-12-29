# Minerskägg

A [PolyMod](https://github.com/PolyModdingTeam/PolyMod) mod for The Battle of Polytopia that adds the Minerskägg tribe and its Minerskurk skin.

## Layout

- `Main.cs` – the mod's code.
- `Minerskagg/` – everything else that goes in the mod: `manifest.json`, `patch.json`, prefabs, sprites and localization.

## Building and testing in the game

Copy `local.props.example` to `local.props` (git ignores it) and set your `Mods` folder there, then run `dotnet build`. The mod is copied to `<ModsDir>/<ModName>` after each build, and the old copy there is deleted first. Without `local.props`, the build only compiles.

Close the game before you build.

## Releases

GitHub Actions builds every push and pull request and uploads the `.polymod` file as an artifact. Run the workflow by hand (Actions → CI/CD → Run workflow) to make a GitHub release named after the `version` in `Minerskagg/manifest.json`.
