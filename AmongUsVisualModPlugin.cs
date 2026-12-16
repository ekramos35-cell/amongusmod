using System;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;

namespace AmongUsVisualMod
{
    [BepInPlugin(
        "com.ekramos35.amongusvisualmod",
        "Among Us Visual Mod",
        "0.2.0"
    )]
    [BepInProcess("Among Us.exe")]
    public class AmongUsVisualModPlugin : BasePlugin
    {
        public override void Load()
        {
            Log.LogInfo("Among Us Visual Mod carregado.");
            Log.LogInfo("Modo de diagnóstico: procurando componentes da barra de tarefas.");

            int matches = 0;

            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type[] types;

                try
                {
                    types = assembly.GetTypes();
                }
                catch (ReflectionTypeLoadException ex)
                {
                    types = ex.Types;
                }
                catch (Exception ex)
                {
                    Log.LogDebug("Não foi possível ler assembly " + assembly.GetName().Name + ": " + ex.Message);
                    continue;
                }

                if (types == null)
                    continue;

                foreach (Type type in types)
                {
                    if (type == null || string.IsNullOrEmpty(type.FullName))
                        continue;

                    string typeName = type.FullName;
                    bool taskRelated =
                        typeName.IndexOf("Task", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        typeName.IndexOf("Progress", StringComparison.OrdinalIgnoreCase) >= 0;

                    if (!taskRelated)
                        continue;

                    string memberNames = "";

                    try
                    {
                        foreach (MethodInfo method in type.GetMethods(
                            BindingFlags.Public |
                            BindingFlags.NonPublic |
                            BindingFlags.Instance |
                            BindingFlags.Static |
                            BindingFlags.DeclaredOnly))
                        {
                            string methodName = method.Name;

                            if (methodName.IndexOf("Task", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                methodName.IndexOf("Progress", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                methodName.IndexOf("Bar", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                memberNames += methodName + "; ";
                            }
                        }
                    }
                    catch
                    {
                        // Alguns tipos IL2CPP não permitem reflexão completa.
                    }

                    Log.LogInfo("[TASK-CANDIDATE] " + typeName +
                        (memberNames.Length > 0 ? " | Métodos: " + memberNames : ""));

                    matches++;
                }
            }

            Log.LogInfo("Diagnóstico concluído. Tipos candidatos encontrados: " + matches);
            Log.LogInfo("Envie o arquivo BepInEx/LogOutput.log para identificar o componente correto.");
        }
    }
}
