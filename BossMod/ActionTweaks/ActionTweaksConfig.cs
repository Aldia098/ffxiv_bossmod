namespace BossMod;

[ConfigDisplay(Name = "技能调整", Order = 4, Group = "自动循环")]
public sealed class ActionTweaksConfig : ConfigNode
{
    // TODO: consider exposing max-delay to config; 0 would mean 'remove all delay', max-value would mean 'disable'
    [PageStart("动画锁定")]
    [PropertyDisplay("移除瞬发技能因延迟产生的额外动画锁定（请阅读提示！）", tooltip: "请勿与 XivAlexander 或 NoClippy 同时使用——检测到它们时应会自动关闭，但仍请先确认！")]
    public bool RemoveAnimationLockDelay = false;

    [PropertyDisplay("动画锁定最大模拟延迟（请阅读提示！）", tooltip: "配置使用动画锁定移除时的最大模拟延迟（毫秒）——此项必需，且不能降为零。设为 20ms 可在自动循环时启用三插。消除三插的最低设置为 26ms。最低 20ms 已被 FFLogs 接受，通常不会影响日志。")]
    [PropertySlider(20, 50)]
    public int AnimationLockDelayMax = 26;

    [PropertyDisplay("移除帧率导致的额外冷却延迟", tooltip: "动态调整冷却与动画锁定，确保无论帧率如何，队列中的技能都能立即结算")]
    public bool RemoveCooldownDelay = false;

    [PageStart("移动与咏唱")]
    [PropertyDisplay("咏唱时禁止移动", tags: ["slidecast"])]
    public bool PreventMovingWhileCasting = false;

    public enum ModifierKey
    {
        [PropertyDisplay("无")]
        None,
        [PropertyDisplay("CTRL")]
        Ctrl,
        [PropertyDisplay("ALT")]
        Alt,
        [PropertyDisplay("SHIFT")]
        Shift,
        [PropertyDisplay("左键 + 右键")]
        M12
    }

    [PropertyDisplay("按住以临时关闭", depends: nameof(PreventMovingWhileCasting), tags: ["slidecast"])]
    public ModifierKey MoveEscapeHatch = ModifierKey.None;

    [PropertyDisplay("目标死亡时自动取消咏唱")]
    public bool CancelCastOnDeadTarget = false;

    [PropertyDisplay("在热病/静止机制期间禁止移动与技能")]
    public bool AutoPyretic = true;

    [PropertyDisplay("提前判定窗口（秒）", depends: nameof(AutoPyretic))]
    [PropertySlider(0, 10)]
    public float PyreticThreshold = 1.0f;

    [PropertyDisplay("在临时方向错乱期间防止误移动")]
    public bool AutoMisdirection = false;

    [PropertyDisplay("最大朝向偏差（度）", depends: nameof(AutoMisdirection))]
    [PropertySlider(0, 180)]
    public float MisdirectionThreshold = 180;

    [PageStart("目标与队列")]
    [PropertyDisplay("对鼠标悬停目标使用技能")]
    public bool PreferMouseover = false;

    [PropertyDisplay("对手动按下的技能使用自定义队列", tooltip: "此设置可更好地与自动循环配合，避免在自动循环进行时按下治疗技能导致三插或 GCD 漂移")]
    public bool UseManualQueue = false;

    [PropertyDisplay("智能技能选目标", tooltip: "若常规目标（鼠标悬停/主目标）对该技能无效，则自动选择下一个最佳目标（例如退避给副坦）", depends: nameof(UseManualQueue))]
    public bool SmartTargets = true;

    [PropertyDisplay("倒数期间延迟技能", tooltip: "启用后，手动按下的技能会在倒数期间延迟，确保在 0 秒时命中。", depends: nameof(UseManualQueue), since: "7.5.7.0")]
    public bool CountdownHold = false;

    [PropertyDisplay("尽量避免冲进范围伤害", tooltip: "若自动使用的指向冲刺（如战士猛攻）会把你带入危险区域，则阻止其使用。在没有模块的副本中可能无法按预期工作。\n\n若启用了「对手动按下的技能使用自定义队列」，此选项也会作用于手动按下的冲刺。", since: "0.0.0.290")]
    public bool DashSafety = true;

    [PropertyDisplay("应用于所有冲刺，而不只是接近技能", tooltip: "包括后跳（如武士夜天）、传送（如忍者缩地）以及固定距离冲刺（如龙骑士后跳）", depends: nameof(DashSafety))]
    public bool DashSafetyExtra = true;

    [PropertyDisplay("自动管理自动攻击", tooltip: "此设置会阻止在倒数期间过早开始自动攻击，并在开怪、切换目标以及使用不会明确取消自动攻击的技能时自动开始。")]
    public bool AutoAutos2 = true;

    [PropertyDisplay("执行技能时自动下坐骑")]
    public bool AutoDismount = true;

    public enum GroundTargetingMode
    {
        [PropertyDisplay("通过额外点击手动选择位置（游戏默认行为）")]
        Manual,

        [PropertyDisplay("在当前鼠标位置释放")]
        AtCursor,

        [PropertyDisplay("在所选目标位置释放")]
        AtTarget
    }
    [PropertyDisplay("地面指向技能的自动选点：")]
    public GroundTargetingMode GTMode = GroundTargetingMode.Manual;

    [PropertyDisplay("热键栏连发", tooltip: "按住热键栏快捷键会持续使用该栏位", since: "7.5.8.20")]
    public bool TurboHotbars = false;

    [PropertyDisplay("重复间隔（毫秒）", depends: nameof(TurboHotbars))]
    [PropertySlider(0, 1000)]
    public int TurboHotbarInterval = 400;
}
