namespace BossMod;

[ConfigDisplay(Name = "整场任务自动化", Order = 7, Group = "AI 与自动化")]
public sealed class ZoneModuleConfig : ConfigNode
{
    [PropertyDisplay("启用任务战斗 / 单人任务的自动执行")]
    public bool EnableQuestBattles = false;

    [PropertyDisplay("在游戏场景中绘制路径点")]
    public bool ShowWaypoints = false;

    [PropertyDisplay("使用冲刺技能进行导航（以太变移、后跳等）")]
    public bool UseDash = true;
}
