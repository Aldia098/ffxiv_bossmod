namespace BossMod.AI;

[ConfigDisplay(Name = "AI 配置", Order = 9, Group = "AI 与自动化")]
public sealed class AIConfig : ConfigNode
{
    [PropertyDisplay("启用")]
    public bool Enabled = false;

    // ui settings
    [PropertyDisplay("显示配置窗口")]
    public bool DrawUI = true;

    [PropertyDisplay("将队长设为焦点目标")]
    public bool FocusTargetMaster = false;

    [PropertyDisplay("与队长的距离")]
    [PropertySlider(3, 25)]
    public float DistanceToMaster = 25f;

    [PropertyDisplay("即使首领模块已激活也跟随队长")]
    public bool FollowDuringBoss = false;

    [PropertyDisplay("禁用移动")]
    public bool ForbidMovement = false;

    [PropertyDisplay("禁用自动选目标")]
    public bool ForbidActions = false;

    [PropertyDisplay("向当前目标移动", since: "7.5.1.21")]
    public bool GoalZoneFallback = true;

    [PropertyDisplay("在聊天中提示 AI 状态变化", since: "7.5.1.36")]
    public bool ChatConfirmation = false;

    // defined here for DtrConfig migration
    public bool ShowDTR = true;
}
