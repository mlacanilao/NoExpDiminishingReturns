using System.IO;
using System.Reflection;
using BepInEx;
using EvilMask.Elin.ModOptions;
using EvilMask.Elin.ModOptions.UI;
using UnityEngine;

namespace NoExpDiminishingReturns
{
    public class UIController
    {
        public static void RegisterUI()
        {
            foreach (var obj in ModManager.ListPluginObject)
            {
                if (obj is BaseUnityPlugin plugin && plugin.Info.Metadata.GUID == ModInfo.ModOptionsGuid)
                {
                    var controller = ModOptionController.Register(guid: ModInfo.Guid, tooptipId: "mod.tooltip");
                    
                    var assemblyLocation = Path.GetDirectoryName(path: Assembly.GetExecutingAssembly().Location);
                    var xmlPath = Path.Combine(path1: assemblyLocation, path2: "NoExpDiminishingReturnsConfig.xml");
                    NoExpDiminishingReturnsConfig.InitializeXmlPath(xmlPath: xmlPath);
            
                    var xlsxPath = Path.Combine(path1: assemblyLocation, path2: "translations.xlsx");
                    NoExpDiminishingReturnsConfig.InitializeTranslationXlsxPath(xlsxPath: xlsxPath);
                    
                    if (File.Exists(path: NoExpDiminishingReturnsConfig.XmlPath))
                    {
                        using (StreamReader sr = new StreamReader(path: NoExpDiminishingReturnsConfig.XmlPath))
                            controller.SetPreBuildWithXml(xml: sr.ReadToEnd());
                    }
                    
                    if (File.Exists(path: NoExpDiminishingReturnsConfig.TranslationXlsxPath))
                    {
                        controller.SetTranslationsFromXslx(path: NoExpDiminishingReturnsConfig.TranslationXlsxPath);
                    }
                    
                    RegisterEvents(controller: controller);
                }
            }
        }

        private static void RegisterEvents(ModOptionController controller)
        {
            controller.OnBuildUI += builder =>
            {
                var text01 = builder.GetPreBuild<OptLabel>(id: "text01");
                text01.Align = TextAnchor.MiddleLeft;
                
                var slider = builder.GetPreBuild<OptSlider>(id: "slider01");
                slider.Title = NoExpDiminishingReturnsConfig.SimulatedSkillLevelForDiminishingReturns.Value.ToString();
                slider.Value = NoExpDiminishingReturnsConfig.SimulatedSkillLevelForDiminishingReturns.Value;
                slider.Step = 1;
                slider.OnValueChanged += v =>
                {
                    slider.Title = v.ToString();
                    NoExpDiminishingReturnsConfig.SimulatedSkillLevelForDiminishingReturns.Value = (int)v;
                };
                
                var dropdown = builder.GetPreBuild<OptDropdown>(id: "dropdown01");
                dropdown.OnValueChanged += d =>
                {
                    slider.Step = Mathf.Pow(f: 10, p: d);
                };
            };
        }
    }
}