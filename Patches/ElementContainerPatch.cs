using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

namespace NoExpDiminishingReturns
{
    internal static class ElementContainerPatch
    {
        internal static IEnumerable<CodeInstruction> ModExpTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            var codeMatcher = new CodeMatcher(instructions: instructions);
            
            codeMatcher.MatchStartForward(matches: new[]
            {
                new CodeMatch(opcode: OpCodes.Ldc_I4_0), // Push 0
                new CodeMatch(opcode: OpCodes.Ldloc_0),  // Load element
                new CodeMatch(opcode: OpCodes.Callvirt, operand: typeof(Element).GetMethod(name: "get_ValueWithoutLink")),
                new CodeMatch(opcode: OpCodes.Call, operand: typeof(Mathf).GetMethod(name: "Max", types: new[] { typeof(int), typeof(int) }))
            });

            if (codeMatcher.IsValid)
            {
                codeMatcher.RemoveInstructions(count: 4);
                
                codeMatcher.Insert(instructions: new CodeInstruction(opcode: OpCodes.Callvirt,
                    operand: typeof(ConfigEntry<int>).GetProperty(name: "Value")?.GetGetMethod()));
                
                codeMatcher.Insert(instructions: new CodeInstruction(opcode: OpCodes.Ldsfld,
                    operand: typeof(NoExpDiminishingReturnsConfig).GetField(
                        name: nameof(NoExpDiminishingReturnsConfig.SimulatedSkillLevelForDiminishingReturns),
                        bindingAttr: BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)));
            }
            
            return codeMatcher.Instructions();
        }
    }
}