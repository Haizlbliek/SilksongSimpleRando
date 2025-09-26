using BepInEx;
using HarmonyLib;

namespace SimpleRando;

[BepInPlugin("haizlbliek.simple_rando", "Test Mod", "1.0.0")]
public class Plugin : BaseUnityPlugin {
	private void Awake() {
		Logger.LogInfo("Plugin ready");

		Harmony.CreateAndPatchAll(typeof(Plugin), null);
	}

	[HarmonyPostfix]
	[HarmonyPatch(typeof(PlayerData), "SetupNewPlayerData")]
	private static void SetupNewPlayerDataPostFix(PlayerData __instance, bool addEditorOverrides) {
		ToolCrest toolCrest = ToolItemManager.GetAllCrests().GetRandomElement();
		if (toolCrest != null) {
			__instance.CurrentCrestID = toolCrest.name;
		}
		else {
			__instance.CurrentCrestID = "Hunter";
		}
		__instance.PreviousCrestID = __instance.CurrentCrestID;
		__instance.ToolEquips.SetData("Hunter", new ToolCrestsData.Data {
			IsUnlocked = false
		});
		__instance.ToolEquips.SetData(__instance.CurrentCrestID, new ToolCrestsData.Data {
			IsUnlocked = false
		});
	}
}
