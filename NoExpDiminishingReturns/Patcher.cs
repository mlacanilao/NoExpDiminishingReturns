using System.Collections.Generic;
using HarmonyLib;

namespace NoExpDiminishingReturns
{
    internal class Patcher
    {
        [HarmonyTranspiler]
        [HarmonyPatch(declaringType: typeof(ElementContainer), methodName: nameof(ElementContainer.ModExp))]
        internal static IEnumerable<CodeInstruction> ElementContainerModExpTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            return ElementContainerPatch.ModExpTranspiler(instructions: instructions);
        }
    }
}