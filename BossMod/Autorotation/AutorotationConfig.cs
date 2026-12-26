namespace BossMod.Autorotation;

[ConfigDisplay(Name = "自动循环", Order = 5, Group = "自动循环")]
public sealed class AutorotationConfig : ConfigNode
{
    [PropertyDisplay("显示游戏内界面")]
    public bool ShowUI = false;

    [PropertyDisplay("隐藏内置预设", tooltip: "若你已创建自己的预设且不再需要内置默认预设，此选项会阻止它们出现在自动循环窗口与预设编辑器中。", since: "0.0.0.253")]
    public bool HideDefaultPreset = false;

    public bool SuggestHealerAI = true;

    [PropertyDisplay("在场景中显示身位提示", tooltip: "为身位技能显示提示，指示移动到目标侧面或背面")]
    public bool ShowPositionals = false;

    [PropertyDisplay("死亡时自动关闭自动循环", since: "0.4.4.1")]
    public bool ClearPresetOnDeath = true;

    [PropertyDisplay("脱离战斗时自动关闭自动循环")]
    public bool ClearPresetOnCombatEnd = false;

    [PropertyDisplay("触发诱敌陷阱时自动关闭自动循环", tooltip: "仅适用于深层迷宫", since: "0.4.4.1")]
    public bool ClearPresetOnLuring = false;

    [PropertyDisplay("脱离战斗时自动重新启用被强制关闭的自动循环")]
    public bool ClearForceDisableOnCombatEnd = true;

    [PropertyDisplay("提前开怪阈值", tooltip: "若有人在倒数剩余时间大于此值时与首领进入战斗，则视为抢开，并强制关闭自动循环")]
    [PropertySlider(0, 30)]
    public float EarlyPullThreshold = 1.5f;

    [PropertyDisplay("若首领在没有倒数的情况下被开怪则关闭自动循环", tooltip: "仅在启用了冷却规划时生效。", since: "7.5.1.28")]
    public bool PlannedPullSafety = true;

    // defined here for DtrConfig migration
    public bool ShowStatsDTR;

    // defined here for DtrConfig migration
    public DtrConfig.DtrStatus ShowDTR = DtrConfig.DtrStatus.None;
}
