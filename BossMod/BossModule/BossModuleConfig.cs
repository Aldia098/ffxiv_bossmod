using Dalamud.Interface.Utility;

namespace BossMod;

[ConfigDisplay(Name = "首领模块与雷达", Order = 1, Group = "雷达与模块")]
public class BossModuleConfig : ConfigNode
{
    public enum RadarCloseBehavior
    {
        [PropertyDisplay("打开设置对话框")]
        Prompt,
        [PropertyDisplay("隐藏雷达")]
        DisableRadar,
        [PropertyDisplay("禁用当前模块（并隐藏雷达）")]
        DisableActiveModule,
        [PropertyDisplay("禁用当前模块及同一分类下的全部模块")]
        DisableActiveModuleCategory
    }

    // boss module settings
    [PropertyDisplay("允许模块自动使用技能")]
    public bool AllowAutomaticActions = true;

    [PropertyDisplay("允许模块自动与物体交互", since: "0.3.5.6")]
    public bool AllowAutomaticInteract = true;

    [PropertyDisplay("显示测试用雷达与提示窗口", tooltip: "便于在未进入首领战时配置雷达与提示窗口")]
    public bool ShowDemo = false;

    [PropertyDisplay("允许未完成（WIP）模块", since: "7.5.0.10", tooltip: "WIP 模块尚未完成，可能存在严重问题。请自行承担风险后启用。")]
    public bool AllowIncompleteModules = false;

    [PropertyDisplay("在探索者模式迷宫中启用木人模块", since: "7.5.0.10")]
    public bool EnableDummyModule = false;

    // radar window settings
    [PageStart("雷达窗口")]
    [PropertyDisplay("启用雷达")]
    public bool Enable = true;

    [PropertyDisplay("关闭按钮行为")]
    public RadarCloseBehavior CloseBehavior = RadarCloseBehavior.Prompt;

    [PropertyDisplay("锁定雷达与提示窗口的移动及鼠标交互")]
    public bool Lock = false;

    [PropertyDisplay("雷达窗口背景透明", tooltip: "去掉雷达周围的黑色窗口；若将雷达移到另一块显示器则无效")]
    public bool TrishaMode = false;

    [PropertyDisplay("为雷达中的场地添加不透明背景")]
    public bool OpaqueArenaBackground = false;

    [PropertyDisplay("为雷达上的各类标记显示描边与阴影")]
    public bool ShowOutlinesAndShadows = false;

    [PropertyDisplay("雷达场地缩放", tooltip: "雷达窗口内场地的缩放比例")]
    [PropertySlider(0.1f, 10, Logarithmic = true)]
    public float ArenaScale = 1;

    public float EffectiveArenaScale => ImGuiHelpers.GlobalScale * ArenaScale;

    [PropertyDisplay("雷达元素粗细缩放", tooltip: "全局缩放雷达元素的描边粗细")]
    [PropertySlider(0.1f, 10, Logarithmic = true)]
    public float ThicknessScale = 1;

    [PropertyDisplay("角色指示大小随场地大小缩放", tooltip: "关闭后，表示玩家与敌人的三角指示将始终以相同大小绘制，不受场地大小影响。\r\n指示大小始终受全局场地缩放影响。", since: "7.5.5.4")]
    public bool ActorDynamicScale = true;

    [PropertyDisplay("角色指示缩放", since: "7.5.5.4")]
    [PropertySlider(0.1f, 10, Logarithmic = true)]
    public float ActorScale = 1;

    [PropertyDisplay("雷达随镜头朝向旋转")]
    public bool RotateArena = true;

    [PropertyDisplay("为雷达旋转预留额外空间", tooltip: "启用上一项时，会在雷达两侧预留额外空间，避免战斗中转动镜头时边缘被裁切")]
    public bool AddSlackForRotations = true;

    [PageStart("雷达内容")]
    [PropertyDisplay("在雷达上显示场地边界")]
    public bool ShowBorder = true;

    [PropertyDisplay("玩家处于危险时改变场地边界颜色", tooltip: "当你站在很可能被机制命中的位置时，将白色边界改为红色")]
    public bool ShowBorderRisk = true;

    [PropertyDisplay("在雷达上显示方位名称")]
    public bool ShowCardinals = false;

    [PropertyDisplay("用不同颜色绘制北方", depends: nameof(ShowCardinals), since: "7.5.1.6")]
    public bool HighlightN = false;

    [PropertyDisplay("方位文字大小")]
    [PropertySlider(0.1f, 100)]
    public float CardinalsFontSize = 17;

    [PropertyDisplay("在雷达上显示场地标点")]
    public bool ShowWaymarks = false;

    [PropertyDisplay("在雷达上显示标点形状", since: "7.5.1.15", depends: nameof(ShowWaymarks))]
    public bool StrokeWaymarks = false;

    [PropertyDisplay("在雷达上显示目标标记（攻击、止步、无视及形状标记）", since: "0.4.10.0")]
    public bool ShowSigns = false;

    [PropertyDisplay("在雷达上显示近战距离指示", since: "7.5.1.2")]
    public bool ShowMeleeRange = false;

    [PropertyDisplay("始终显示所有存活的小队成员")]
    public bool ShowIrrelevantPlayers = false;

    [PropertyDisplay("允许在雷达上绘制非小队玩家", tooltip: "此选项仅影响部分内容类型，例如特殊场景探索。", depends: nameof(ShowIrrelevantPlayers))]
    public bool ShowAllPlayers = true;

    [PropertyDisplay("在雷达上绘制宠物")]
    public bool ShowPet = false;

    [PropertyDisplay("对雷达上原本无颜色的玩家使用职能配色")]
    public bool ColorPlayersBasedOnRole = false;

    [PropertyDisplay("始终显示被焦点目标选中的小队成员")]
    public bool ShowFocusTargetPlayer = false;

    [PropertyDisplay("显示预测的怪物移动（基于仇恨与开怪距离）")]
    public bool ShowPullDebug = false;

    // hint window settings
    [PageStart("文字提示")]
    [PropertyDisplay("在独立窗口中显示文字提示", tooltip: "将雷达窗口与提示窗口分开，便于单独调整提示窗口位置")]
    public bool HintsInSeparateWindow = false;

    [PropertyDisplay("文字提示窗口背景透明", since: "7.5.1.32", depends: nameof(HintsInSeparateWindow))]
    public bool HintsFloating = false;

    [PropertyDisplay("文字描边颜色", since: "7.5.1.32", depends: nameof(HintsInSeparateWindow))]
    public Color HintShadowColor = new(0xFF000000);

    [PropertyDisplay("显示机制顺序与计时提示")]
    public bool ShowMechanicTimers = true;

    [PropertyDisplay("将即将到来的机制换行显示", tooltip: "关闭时，即将到来的机制显示在同一行。\r\n若无法全部显示，始终显示下一个机制，并优先隐藏普通机制，再隐藏死刑、全体伤害与击退。\r\n换行时，行数仍受下方预留文本行数限制。", depends: nameof(ShowMechanicTimers), since: "7.5.7.4")]
    public bool WrapMechanicSequence = false;

    [PropertyDisplay("最多显示的即将到来机制数量", depends: nameof(ShowMechanicTimers), since: "7.5.7.4")]
    [PropertySlider(1, 10)]
    public int MaxUpcomingMechanics = 5;

    [PropertyDisplay("雷达上方预留的文本行数", tooltip: "文字提示会占用雷达上方这么多行，使雷达位置保持不变。\r\n空间不足时会先缩短机制顺序，以保证玩家提示与全体伤害提示可见。\r\n设为 0 则允许文本增长并把雷达往下推。文字提示位于独立窗口时无效。", since: "7.5.7.4")]
    [PropertySlider(0, 20)]
    public int TextHintLines = 4;

    [PropertyDisplay("显示全体伤害提示")]
    public bool ShowGlobalHints = true;

    [PropertyDisplay("显示玩家提示与警告")]
    public bool ShowPlayerHints = true;

    // misc. settings
    [PageStart("场景内提示")]
    [PropertyDisplay("在游戏场景中显示移动提示")]
    public bool ShowWorldArrows = false;

    public List<string> DisabledModules = [];
    public List<BossModuleInfo.Category> DisabledCategories = [];
}
