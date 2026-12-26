namespace BossMod;

[ConfigDisplay(Name = "通用求解器设置", Order = 8, Group = "雷达与模块")]
public sealed class AIHintsConfig : ConfigNode
{
    public enum DonutFallbackBehavior
    {
        [PropertyDisplay("假定范围伤害为圆形，内部没有安全点")]
        AssumeCircle,
        [PropertyDisplay("完全忽略")]
        Ignore
    }

    [PropertyDisplay("未知环形范围伤害的处理方式", since: "0.3.0.0", tooltip: "此设置仅在没有激活模块时生效。")]
    public DonutFallbackBehavior DonutFallback = DonutFallbackBehavior.AssumeCircle;

    [PropertyDisplay("未知扇形范围伤害的推测角度", since: "0.3.0.0", tooltip: "此设置仅在没有激活模块时生效。")]
    [PropertySlider(1, 180)]
    public float ConeFallbackAngle = 180;

    public enum OmenBehavior
    {
        [PropertyDisplay("尽力推测；忽略通常为全体伤害的大型无预兆圆形")]
        Automatic,
        [PropertyDisplay("尽力推测；提示所有技能")]
        AutomaticConservative,
        [PropertyDisplay("完全忽略")]
        OmenOnly
    }

    [PropertyDisplay("没有范围伤害指示的技能处理方式", since: "0.3.0.0", tooltip: "此设置仅在没有激活模块时生效。")]
    public OmenBehavior OmenSetting = OmenBehavior.Automatic;

    [PropertyDisplay("启用射线检测", tooltip: "防止 VBM 尝试攻击看不见的怪物。关闭可提升性能，但 AI 模式将无法达到最佳表现。")]
    public bool EnableRaycasts = true;

    [PropertyDisplay("启用优先级追踪", tooltip: "仅用于调试。会略微降低性能。")]
    public bool PriorityTracing = false;
}
