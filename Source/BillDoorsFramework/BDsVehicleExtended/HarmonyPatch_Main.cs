using HarmonyLib;
using System.Reflection;
using Verse;

namespace BillDoorsFramework
{
    [StaticConstructorOnStartup]
    public class PatchMain
    {
        static PatchMain()
        {
            var instance = new Harmony("BD_HarmonyPatchesVF");
            instance.PatchAll(Assembly.GetExecutingAssembly());
        }
    }
}
