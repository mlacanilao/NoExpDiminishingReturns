using System.IO;
using BepInEx.Configuration;

namespace NoExpDiminishingReturns
{
    internal static class NoExpDiminishingReturnsConfig
    {
        internal static ConfigEntry<int> SimulatedSkillLevelForDiminishingReturns;
        public static string XmlPath { get; private set; }
        public static string TranslationXlsxPath { get; private set; }

        internal static void LoadConfig(ConfigFile config)
        {
            SimulatedSkillLevelForDiminishingReturns = config.Bind(
                section: ModInfo.Name,
                key: "Simulated Skill Level for Diminishing Returns",
                defaultValue: 1,
                description:
                "Always calculate experience gain as if the skill level is this value, regardless of the actual skill level.\n" +
                "Higher values result in stronger diminishing returns and lower experience gain.\n" +
                "For example, setting this to 100 means experience will always be reduced as if the skill were level 100.\n" +
                "**Restart the game for changes to take effect.**\n\n" +

                "実際のスキルレベルに関係なく、スキルレベルが常にこの値であるかのように経験値の獲得量を計算します。\n" +
                "値が大きいほど経験値の減衰が強くなり、獲得経験値が少なくなります。\n" +
                "例えば100に設定すると、常にスキルレベル100として減衰が適用されます。\n" +
                "変更を適用するにはゲームを再起動してください。\n\n" +

                "无论实际技能等级如何，总是以此技能等级来计算经验值的获得。\n" +
                "值越大，经验值递减越严重，获得的经验越少。\n" +
                "例如设置为100时，即使技能等级较低，也会按100级的经验递减计算。\n" +
                "请重启游戏以应用更改。"
            );
        }
        
        public static void InitializeXmlPath(string xmlPath)
        {
            if (File.Exists(path: xmlPath))
            {
                XmlPath = xmlPath;
            }
            else
            {
                XmlPath = string.Empty;
            }
        }
        
        public static void InitializeTranslationXlsxPath(string xlsxPath)
        {
            if (File.Exists(path: xlsxPath))
            {
                TranslationXlsxPath = xlsxPath;
            }
            else
            {
                TranslationXlsxPath = string.Empty;
            }
        }
    }
}
