namespace BossMod.Dawntrail.Ultimate.UMAD;

[ConfigDisplay(Parent = typeof(DawntrailConfig))]
public class UMADConfig : ConfigNode
{
    [PropertyDisplay("P1 雕刻 1：波动炮一字排开顺序（西 -> 东）")]
    [GroupDetails(["1", "2", "3", "4", "5", "6", "7", "8"])]
    [GroupPreset("HHTTMMRR", [3, 2, 1, 0, 4, 5, 6, 7])]
    public GroupAssignmentUnique P1WaveCannonConga = new() { Assignments = [3, 2, 1, 0, 4, 5, 6, 7] };

    public enum P1ArrowShape
    {
        None,
        [PropertyDisplay("大方框（顺时针）")]
        BigBox,
        [PropertyDisplay("大方框（顺时针），输出箭头在东北/西南")]
        BigBoxUptime
    }

    [PropertyDisplay("P1 传送预兆：箭头放置提示")]
    public P1ArrowShape P1Arrows = P1ArrowShape.BigBox;

    public enum P2ForsakenStrategyType
    {
        None,
        [PropertyDisplay("Kroxy/Rinon：AAABBBBA，职能配对")]
        KroxyRinon
    }

    [PropertyDisplay("P2 被遗弃者策略")]
    public P2ForsakenStrategyType P2ForsakenStrategy = P2ForsakenStrategyType.None;

    [PropertyDisplay("P2 被遗弃者：配对分配")]
    [GroupDetails(["1", "2", "3", "4"])]
    [GroupPreset("HTMR, role pairs", [0, 1, 0, 1, 2, 3, 2, 3])]
    public GroupAssignmentRolePairs P2ForsakenPairs = GroupAssignmentRolePairs.MeleeRanged();

    [PropertyDisplay("P2 被遗弃者：踩塔优先级", tooltip: "面向首领从左到右排序；1 = 始终在左塔，8 = 始终在右塔")]
    [GroupDetails(["1", "2", "3", "4", "5", "6", "7", "8"])]
    [GroupPreset("HHTTMMRR", [3, 2, 1, 0, 4, 5, 6, 7])]
    public GroupAssignmentUnique P2ForsakenTiebreaker = new() { Assignments = [3, 2, 1, 0, 4, 5, 6, 7] };

    public enum P3BlackholeStrategyType
    {
        None,
        [PropertyDisplay("输出 -> 辅助 -> 附着")]
        DSA,
        [PropertyDisplay("辅助 -> 输出 -> 附着")]
        SDA,
        [PropertyDisplay("DSA 双连线")]
        DoubleTether
    }

    [PropertyDisplay("P3 黑洞连线分配")]
    public P3BlackholeStrategyType P3BlackholeStrategy = P3BlackholeStrategyType.None;

    [PropertyDisplay("P3 拍打狂欢：显示移动提示")]
    public bool P3SlapHappyHints = true;

    [PropertyDisplay("P5 狂乱交响曲：将混沌神圣视为分散", tooltip: "获得惊喜神圣减益的坦克会被混沌神圣点名，这是本应与小队分摊的小型分摊。可用无敌单吃，从而简化机制。")]
    public bool P5MaddeningSpreadAll = true;

    public enum P5CelestriadAssignment
    {
        [PropertyDisplay("无；仅禁止与减益匹配的塔")]
        None,
        [PropertyDisplay("有减益的玩家踩第一个可用的顺时针塔")]
        CW,
        [PropertyDisplay("有减益的玩家踩第一个可用的逆时针塔")]
        CCW
    }

    [PropertyDisplay("P5 天星三联：踩塔分配")]
    public P5CelestriadAssignment P5CelestriadStrategy = P5CelestriadAssignment.CW;

    [SectionStart("AI-only settings")]
    [PropertyDisplay("P1 重力：水坑放置策略")]
    public P1GravityPuddlePlacement P1GravityPuddleStrategy = P1GravityPuddlePlacement.None;

    public enum P1GravityPuddlePlacement
    {
        None,
        [PropertyDisplay("全队在 A/C 标记处分摊")]
        StackAll
    }

    [PropertyDisplay("P1 重力：分散目的地")]
    [GroupDetails(["G1（左）", "G2（右）"])]
    public GroupAssignmentLightParties P1GravityPuddleSpread = GroupAssignmentLightParties.DefaultLightParties();

    public enum P1ArrowsStacks
    {
        None,
        [PropertyDisplay("辅助西北，输出东南")]
        SuppNDamageS
    }

    [PropertyDisplay("P1 传送预兆：彩纸位置")]
    public P1ArrowsStacks P1ArrowsConfettiStrategy = P1ArrowsStacks.None;

    public enum P1ArrowsSpots
    {
        None,
        [PropertyDisplay("近战内、远程外；G1 北/南，G2 东/西")]
        KefkabinStatic
    }

    [PropertyDisplay("P1 传送预兆：彩纸后位置")]
    public P1ArrowsSpots P1ArrowsSpreadStrategy = P1ArrowsSpots.None;
}

public class GroupAssignmentRolePairs : GroupAssignment
{
    public static GroupAssignmentRolePairs MeleeRanged()
    {
        var t = new GroupAssignmentRolePairs();
        t[PartyRolesConfig.Assignment.MT] = t[PartyRolesConfig.Assignment.H1] = 0;
        t[PartyRolesConfig.Assignment.OT] = t[PartyRolesConfig.Assignment.H2] = 1;
        t[PartyRolesConfig.Assignment.M1] = t[PartyRolesConfig.Assignment.R1] = 2;
        t[PartyRolesConfig.Assignment.M2] = t[PartyRolesConfig.Assignment.R2] = 3;
        return t;
    }

    public override bool Validate()
    {
        var counts = new int[4];
        for (var i = 0; i < Assignments.Length; i++)
            if (Assignments[i] is >= 0 and < 4)
                counts[Assignments[i]]++;
        return counts.All(c => c == 2);
    }
}

public static class BlackholeOrder
{
    public static readonly (char Role, int Order)[][] DSA = [
        [('D', 1)],
        [('D', 1), ('S', 1)],

        [('D', 1), ('S', 1), ('A', 1)],
        [('D', 2), ('S', 1), ('A', 1)],
        [('D', 2), ('S', 2), ('A', 1)],

        [('D', 2), ('S', 2), ('A', 2)],
        [('D', 3), ('S', 2), ('A', 2)],
        [('D', 3), ('S', 3), ('A', 2)],

        [('D', 3), ('S', 3)],
        [('S', 3)],
    ];

    public static readonly (char Role, int Order)[][] SDA = [
        [('S', 1)],
        [('S', 1), ('D', 1)],

        [('S', 1), ('D', 1), ('A', 1)],
        [('S', 2), ('D', 1), ('A', 1)],
        [('S', 2), ('D', 2), ('A', 1)],

        [('S', 2), ('D', 2), ('A', 2)],
        [('S', 3), ('D', 2), ('A', 2)],
        [('S', 3), ('D', 3), ('A', 2)],

        [('S', 3), ('D', 3)],
        [('D', 3)],
    ];

    public static readonly (char Role, int Order)[][] DoubleTether = [
        [('S', 1)],
        [('D', 1), ('D', 1)],

        [('D', 1), ('S', 1), ('A', 1)],
        [('D', 2), ('S', 1), ('A', 1)],
        [('D', 2), ('S', 2), ('A', 1)],

        [('D', 2), ('S', 2), ('A', 2)],
        [('D', 3), ('S', 2), ('A', 2)],
        [('D', 3), ('S', 3), ('A', 2)],

        [('S', 3), ('S', 3)],
        [('D', 3)]
    ];
}
