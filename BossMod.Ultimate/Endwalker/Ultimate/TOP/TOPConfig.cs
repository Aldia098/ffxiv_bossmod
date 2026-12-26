namespace BossMod.Endwalker.Ultimate.TOP;

[ConfigDisplay(Order = 0x210, Parent = typeof(EndwalkerConfig))]
public class TOPConfig() : ConfigNode()
{
    [PropertyDisplay("P1 程序循环：分配（默认 G1 从西北顺时针，G2 逆时针；冲突时编号较小者让位）")]
    [GroupDetails(["G1 优先1", "G1 优先2", "G1 优先3", "G1 优先4", "G2 优先1", "G2 优先2", "G2 优先3", "G2 优先4"])]
    [GroupPreset("LPDU (global): M1>M2>MT>OT>R1>R2>H1>H2", [5, 4, 1, 0, 7, 6, 3, 2])]
    [GroupPreset("NA (snake prio): TMRH, group 2 north", [4, 0, 7, 3, 5, 1, 6, 2])]
    public GroupAssignmentUnique P1ProgramLoopAssignments = new() { Assignments = [5, 4, 1, 0, 7, 6, 3, 2] };

    [PropertyDisplay("P1 程序循环：改用全局优先级 - 将 G1 视为编号小于 G2（因此 G1 更可能让位）")]
    public bool P1ProgramLoopGlobalPriority = true;

    [PropertyDisplay("P1 全能者：分配（G1 北，G2 南，默认顺时针调整；冲突时编号较小者让位）")]
    [GroupDetails(["G1 优先1", "G1 优先2", "G1 优先3", "G1 优先4", "G2 优先1", "G2 优先2", "G2 优先3", "G2 优先4"])]
    [GroupPreset("LPDU (light parties): flex T>M>R", [0, 4, 3, 7, 1, 5, 2, 6])]
    [GroupPreset("NA (snake prio): TMRH, group 2 north", [4, 0, 7, 3, 5, 1, 6, 2])]
    public GroupAssignmentUnique P1PantokratorAssignments = new() { Assignments = [0, 4, 3, 7, 1, 5, 2, 6] };

    [PropertyDisplay("P1 全能者：小队位置")]
    [PropertyCombo("North/South", "NE/SW")]
    public bool P1PantokratorNESW = false;

    [PropertyDisplay("P1 全能者：改用全局优先级 - 将 G1 视为编号小于 G2（因此 G1 更可能让位）")]
    public bool P1PantokratorGlobalPriority = false;

    [PropertyDisplay("P2 小队协同：分配（面向眼睛时 G1 左、G2 右；冲突时编号较小者让位）")]
    [GroupDetails(["G1 优先1", "G1 优先2", "G1 优先3", "G1 优先4", "G2 优先1", "G2 优先2", "G2 优先3", "G2 优先4"])]
    [GroupPreset("LPDU (light parties): flex R>M>H", [3, 7, 2, 6, 1, 5, 0, 4])]
    [GroupPreset("NA (HRMT conga)", [0, 4, 3, 7, 1, 5, 2, 6])]
    public GroupAssignmentUnique P2PartySynergyAssignments = new() { Assignments = [3, 7, 2, 6, 1, 5, 0, 4] };

    [PropertyDisplay("P2 小队协同：改用全局优先级 - 将 G1 视为编号小于 G2（因此 G1 更可能让位）")]
    public bool P2PartySynergyGlobalPriority = false;

    [PropertyDisplay("P2 小队协同：远程故障（远连线）的 G2 顺序")]
    [PropertyCombo("GPOB (only B and G swap) (NA)", "GOPB (reverse order) (LPDU)")]
    public bool P2PartySynergyG2ReverseAll = true;

    [PropertyDisplay("P2 小队协同：若两个分摊在同一组则交换优先级")]
    [PropertyCombo("Northernmost pair (NA)", "Southernmost pair (LPDU)")]
    public bool P2PartySynergyStackSwapSouth = true;

    [PropertyDisplay("P3 中间阶段：分散/分摊站位分配，从西到东")]
    [GroupDetails(["1", "2", "3", "4", "5", "6", "7", "8"])]
    [GroupPreset("LPDU (RMTH HTMR)", [2, 5, 3, 4, 1, 6, 0, 7])]
    [GroupPreset("NA (HRMT conga)", [3, 4, 0, 7, 2, 5, 1, 6])]
    public GroupAssignmentUnique P3IntermissionAssignments = new() { Assignments = [2, 5, 3, 4, 1, 6, 0, 7] };

    [PropertyDisplay("P3 中间阶段：分散/分摊位置")]
    [PropertyCombo("Stacks S, spreads N", "Stacks N, spreads S")]
    public bool P3IntermissionStacksNorth = true;

    [PropertyDisplay("P3 监视器：优先级，从北到南")]
    [GroupDetails(["1", "2", "3", "4", "5", "6", "7", "8"])]
    [GroupPreset("LPDU (HTMR)", [2, 3, 0, 1, 4, 5, 6, 7])]
    [GroupPreset("NA (HRMT conga)", [3, 4, 0, 7, 2, 5, 1, 6])]
    public GroupAssignmentUnique P3MonitorsAssignments = new() { Assignments = [2, 3, 0, 1, 4, 5, 6, 7] };

    [PropertyDisplay("P3 监视器：安全侧监视器位置")]
    [PropertyCombo("North (LPDU)", "South (Aether)")]
    public bool P3LastMonitorSouth = false;

    [PropertyDisplay("P3 监视器：机制结算前自动面向正确方向", tooltip: "此功能需要启用 设置 -> 技能调整 -> 智能角色朝向。")]
    public bool P3MonitorForbiddenDirections = true;

    [PropertyDisplay("P4 波动炮：优先级，从北到南（假定南方让位）")]
    [GroupDetails(["W1", "E1", "W2", "E2", "W3", "E3", "W4", "E4"])]
    [GroupPreset("LPDU (TRHM)", [0, 1, 4, 5, 6, 7, 2, 3])]
    public GroupAssignmentUnique P4WaveCannonAssignments = new() { Assignments = [0, 1, 4, 5, 6, 7, 2, 3] };
}
