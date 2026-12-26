namespace BossMod.Endwalker.Ultimate.DSW2;

[ConfigDisplay(Order = 0x201, Parent = typeof(EndwalkerConfig))]
public class DSW2Config() : ConfigNode()
{
    [PropertyDisplay("P2 圣徒结界（冲锋）：小队分配")]
    [GroupDetails(["西/对面", "东/身后"])]
    [GroupPreset("默认小队", [0, 1, 0, 1, 0, 1, 0, 1])]
    [GroupPreset("对调小队", [1, 0, 1, 0, 1, 0, 1, 0])]
    public GroupAssignmentLightParties P2SanctityGroups = GroupAssignmentLightParties.DefaultLightParties();

    [PropertyDisplay("P2 圣徒结界（冲锋）：相对暗黑骑士（对面/身后），而非绝对方位（西/东）")]
    public bool P2SanctityRelative = false;

    [PropertyDisplay("P2 圣徒结界（冲锋）：负责平衡小队的职能（未设置时与职能搭档交换）")]
    public Role P2SanctitySwapRole;

    [PropertyDisplay("P2 圣徒结界（陨石）：必要时自动使用防击退")]
    public bool P2Sanctity2AutomaticAntiKB = true;

    [PropertyDisplay("P2 圣徒结界（陨石）：配对分配")]
    [GroupDetails(["北", "东", "南", "西"])]
    [GroupPreset("MT/R1 N, OT/R2 S, H1/M1 E, H2/M2 W", [0, 2, 1, 3, 1, 3, 0, 2])]
    [GroupPreset("MT/R1 N, OT/R2 S, H1/M1 W, H2/M2 E", [0, 2, 3, 1, 3, 1, 0, 2])]
    public GroupAssignmentDDSupportPairs P2Sanctity2Pairs = GroupAssignmentDDSupportPairs.DefaultOneMeleePerPair();

    public enum P2PreyCardinals
    {
        [PropertyDisplay("始终北/南")]
        AlwaysNS,

        [PropertyDisplay("始终东/西")]
        AlwaysEW,

        [PropertyDisplay("北/南，除非两个猎物都从东和西开始")]
        PreferNS,

        [PropertyDisplay("东/西，除非两个猎物都从北和南开始")]
        PreferEW,
    }

    [PropertyDisplay("P2 圣徒结界（陨石）：猎物目标的偏好方位")]
    public P2PreyCardinals P2Sanctity2PreyCardinals;

    [PropertyDisplay("P2 圣徒结界（陨石）：即使是 120 度图案也强制偏好方位（交换更简单，但移动更难）")]
    public bool P2Sanctity2ForcePreferredPrey = true;

    public enum P2PreySwapDirection
    {
        [PropertyDisplay("所有猎物职能顺时针旋转")]
        RotateCW,

        [PropertyDisplay("所有猎物职能逆时针旋转")]
        RotateCCW,

        [PropertyDisplay("成对：北 <-> 东，南 <-> 西")]
        PairsNE,

        [PropertyDisplay("成对：北 <-> 西，南 <-> 东")]
        PairsNW,
    }

    [PropertyDisplay("P2 圣徒结界（陨石）：若两个猎物目标都在错误方位则交换方向")]
    public P2PreySwapDirection P2Sanctity2SwapDirection;

    [PropertyDisplay("P2 圣徒结界（陨石）：猎物职能的偏好外塔")]
    [PropertyCombo("CCW (leftmost, if facing outside)", "CW (rightmost, if facing outside)")]
    public bool P2Sanctity2PreferCWTowerAsPrey = true;

    public enum P2OuterTowers
    {
        [PropertyDisplay("不尝试分配外塔")]
        None,

        [PropertyDisplay("始终使用偏好方向")]
        AlwaysPreferred,

        [PropertyDisplay("若能获得更好角度，两个猎物目标都使用共同的相反方向；没有猎物目标的象限玩家仍使用偏好方向")]
        SynchronizedTargets,

        [PropertyDisplay("若能获得更好角度，两个猎物目标都使用共同的相反方向；所有象限玩家使用相同方向")]
        SynchronizedRole,

        [PropertyDisplay("猎物目标使用能获得最佳角度的方向；没有猎物目标的象限玩家仍使用偏好方向")]
        Individual
    }

    [PropertyDisplay("P2 圣徒结界（陨石）：外塔分配策略")]
    public P2OuterTowers P2Sanctity2OuterTowers = P2OuterTowers.Individual;

    public enum P2InnerTowers
    {
        [PropertyDisplay("不尝试分配内塔")]
        None,

        [PropertyDisplay("分配最近且明确的内塔")]
        Closest,

        [PropertyDisplay("分配第一个尚未分给更近玩家的顺时针塔")]
        CW,
    }

    [PropertyDisplay("P2 圣徒结界（陨石）：内塔分配策略")]
    public P2InnerTowers P2Sanctity2InnerTowers = P2InnerTowers.CW;

    [PropertyDisplay("P2 圣徒结界（陨石）：非猎物职能第二塔的斜方位")]
    [PropertyCombo("CCW", "CW")]
    public bool P2Sanctity2NonPreyTowerCW = false;

    [PropertyDisplay("P3 恩典俯冲：看西侧箭头而非东侧（因此向前箭头去东位，向后箭头去西位）")]
    public bool P3DiveFromGraceLookWest = false;

    [PropertyDisplay("P3 计数塔：分配")]
    [GroupDetails(["西北让位", "东北让位", "东南让位", "西南让位", "西北停留", "东北停留", "东南停留", "西南停留"])]
    [GroupPreset("LPDU", [1, 3, 6, 0, 2, 4, 5, 7])]
    [GroupPreset("LPDU but CCW", [0, 2, 5, 7, 1, 3, 4, 6])]
    [GroupPreset("NA", [1, 3, 4, 6, 0, 2, 5, 7])]
    public GroupAssignmentUnique P3DarkdragonDiveCounterGroups = GroupAssignmentUnique.Default();

    [PropertyDisplay("P3 计数塔：优先让位到逆时针塔（而非顺时针）")]
    public bool P3DarkdragonDiveCounterPreferCCWFlex = false;

    public enum P6MortalVow
    {
        [PropertyDisplay("不假定任何顺序")]
        None,

        [PropertyDisplay("LPDU：MT->OT->M1（M2 作为后备）->R1")]
        TanksMeleeR1,

        [PropertyDisplay("LPDU：MT->OT->M1（M2 作为后备）->R2")]
        TanksMeleeR2,
    }

    [PropertyDisplay("P6 死亡宣告传递顺序")]
    public P6MortalVow P6MortalVowOrder = P6MortalVow.None;
}
