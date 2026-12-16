
using System;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;

namespace AmongUsVisualMod
{
    [BepInPlugin(
        "com.ekramos35.amongusvisualmod",
        "Among Us Visual Mod",
        "0.3.0"
    )]
    [BepInProcess("Among Us.exe")]
    public class AmongUsVisualModPlugin : BasePlugin
    {
        public override void Load()
        {
            Log.LogInfo("Among Us Visual Mod carregado.");
            Log.LogInfo("Diagnóstico específico dos componentes da interface.");

            string[] targets =
            {
                "TaskPanelBehaviour",
                "ProgressTracker",
                "HudManager",
                "MapTaskOverlay",
                "ProgressBar"
            };

            int found = 0;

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
                catch
                {
                    continue;
                }

                if (types == null)
                    continue;

                foreach (Type type in types)
                {
                    if (type == null)
                        continue;

                    bool match = false;

                    foreach (string target in targets)
                    {
                        if (type.Name == target)
                        {
                            match = true;
                            break;
                        }
                    }

                    if (!match)
                        continue;

                    found++;

                    Log.LogInfo("========== COMPONENTE: " + type.FullName + " ==========");

                    try
                    {
                        foreach (FieldInfo field in type.GetFields(
                            BindingFlags.Public |
                            BindingFlags.NonPublic |
                            BindingFlags.Instance |
                            BindingFlags.Static |
                            BindingFlags.DeclaredOnly))
                        {
                            Log.LogInfo("[FIELD] " + field.FieldType.Name +
                                " " + field.Name);
                        }

                        foreach (PropertyInfo property in type.GetProperties(
                            BindingFlags.Public |
                            BindingFlags.NonPublic |
                            BindingFlags.Instance |
                            BindingFlags.Static |
                            BindingFlags.DeclaredOnly))
                        {
                            Log.LogInfo("[PROPERTY] " + property.PropertyType.Name +
                                " " + property.Name);
                        }

                        foreach (MethodInfo method in type.GetMethods(
                            BindingFlags.Public |
                            BindingFlags.NonPublic |
                            BindingFlags.Instance |
                            BindingFlags.Static |
                            BindingFlags.DeclaredOnly))
                        {
                            Log.LogInfo("[METHOD] " + method.Name);
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.LogWarning("Erro ao ler componente: " + ex.Message);
                    }
                }
            }

            Log.LogInfo("Diagnóstico concluído. Componentes encontrados: " + found);
        }
    }
}
