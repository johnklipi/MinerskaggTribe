using BepInEx.Logging;

namespace PolytopiaMinerskaggTribe;

public static class Main
{
    internal static ManualLogSource? modLogger;

    public static void Load(ManualLogSource logger)
    {
        modLogger = logger;
    }

    // [HarmonyPostfix]
    // [HarmonyPatch(typeof(MapGenerator), nameof(MapGenerator.GenerateInternal))]
    // private static void MapGenerator_GenerateInternal(ref MapData __result, MapGenerator __instance, int seed, GameState gameState, MapGeneratorSettings settings)
    // {
    // }
}