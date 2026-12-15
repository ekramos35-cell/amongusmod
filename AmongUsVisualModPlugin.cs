
using BepInEx;
using BepInEx.Unity.IL2CPP;

namespace AmongUsVisualMod
{
    [BepInPlugin(
        "com.ekramos35.amongusvisualmod",
        "Among Us Visual Mod",
        "0.1.0"
    )]
    [BepInProcess("Among Us.exe")]
    public class AmongUsVisualModPlugin : BasePlugin
    {
        public override void Load()
        {
            Log.LogInfo("Among Us Visual Mod carregado!");

            Log.LogInfo("Contador de tarefas: aguardando implementação.");
            Log.LogInfo("Preset de sala: aguardando implementação.");
        }
    }
}
