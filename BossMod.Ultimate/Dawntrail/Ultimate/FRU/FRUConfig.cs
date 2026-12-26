namespace BossMod.Dawntrail.Ultimate.FRU;

[ConfigDisplay(Order = 0x200, Parent = typeof(DawntrailConfig))]
public class FRUConfig() : ConfigNode()
{
    // TODO: fixed tethers option
    [PropertyDisplay("P1 信仰束缚（小队连线）：小队分配与让位优先级（编号较小者让位）")]
    [GroupDetails(["北 优先1", "北 优先2", "北 优先3", "北 优先4", "南 优先1", "南 优先2", "南 优先3", "南 优先4"])]
    [GroupPreset("辅助北，输出南", [0, 1, 2, 3, 4, 5, 6, 7])]
    [GroupPreset("G1 北，G2 南，TMRH", [0, 4, 3, 7, 1, 5, 2, 6])]
    public GroupAssignmentUnique P1BoundOfFaithAssignment = GroupAssignmentUnique.DefaultRoles();

    [PropertyDisplay("P1 信仰坠落（扇形连线）：一字排开优先级（两名无连线且优先级较低者加入奇数队）")]
    [GroupDetails(["1", "2", "3", "4", "5", "6", "7", "8"])]
    [GroupPreset("HHTTMMRR", [2, 3, 0, 1, 4, 5, 6, 7])]
    [GroupPreset("HRMTTMRH", [3, 4, 0, 7, 2, 5, 1, 6])]
    public GroupAssignmentUnique P1FallOfFaithAssignment = new() { Assignments = [2, 3, 0, 1, 4, 5, 6, 7] };

    [PropertyDisplay("P1 信仰坠落（扇形连线）：奇数队去西（而非北）")]
    public bool P1FallOfFaithEW = false;

    [PropertyDisplay("P1 爆炸：踩塔优先级（编号较小者去北）")]
    [GroupDetails(["坦克 北", "坦克 南", "固定 北", "固定 中央", "固定 南", "让位 1", "让位 2", "让位 3"])]
    [GroupPreset("H1-R2-H2 fixed, M1-M2-R1 flex", [0, 1, 2, 4, 5, 6, 7, 3])]
    public GroupAssignmentUnique P1ExplosionsAssignment = new() { Assignments = [0, 1, 2, 4, 5, 6, 7, 3] };

    [PropertyDisplay("P1 爆炸：让位职能仅在其天然塔为 1 时踩 3/4（而非一字排开）")]
    public bool P1ExplosionsPriorityFill;

    [PropertyDisplay("P1 爆炸：坦克在死刑处分摊（有减伤可存活，便于输出）")]
    public bool P1ExplosionsTankbusterCheese;

    [PropertyDisplay("P2 钻石星尘：方位分配")]
    [GroupDetails(["辅助 北", "辅助 东", "辅助 南", "辅助 西", "输出 北", "输出 东", "输出 南", "输出 西"])]
    [GroupPreset("默认", [0, 2, 3, 1, 7, 6, 4, 5])]
    public GroupAssignmentUnique P2DiamondDustCardinals = new() { Assignments = [0, 2, 3, 1, 7, 6, 4, 5] };

    [PropertyDisplay("P2 钻石星尘：辅助去逆时针斜方位")]
    public bool P2DiamondDustSupportsCCW;

    [PropertyDisplay("P2 钻石星尘：输出去逆时针斜方位")]
    public bool P2DiamondDustDDCCW;

    [PropertyDisplay("P2 钻石星尘：击退分组")]
    [GroupDetails(["G1（从北逆时针）", "G2（从东北顺时针）"])]
    public GroupAssignmentLightParties P2DiamondDustKnockbacks = GroupAssignmentLightParties.DefaultLightParties();

    [PropertyDisplay("P2 光之暴走：一字排开站位（编号较小者靠西，假定顺时针旋转）")]
    [GroupDetails(["N1", "N2", "N3", "N4", "S1", "S2", "S3", "S4"])]
    [GroupPreset("HHTT/RRMM", [2, 3, 0, 1, 6, 7, 4, 5])]
    public GroupAssignmentUnique P2LightRampantAssignment = GroupAssignmentUnique.DefaultRoles();

    [PropertyDisplay("P3 究极相对：站位分配（编号较小者去西北/西南）")]
    [GroupDetails(["1", "2", "3", "4"])]
    [GroupPreset("HTTH/RMMR", [1, 2, 0, 3, 1, 2, 0, 3])]
    public GroupAssignmentDDSupportPairs P3UltimateRelativityAssignment = GroupAssignmentDDSupportPairs.DefaultMeleeTogether();

    [PropertyDisplay("P3 启示录：分配（G1 从北逆时针，G2 从东北顺时针；冲突时编号较小者让位）")]
    [GroupDetails(["G1 优先1", "G1 优先2", "G1 优先3", "G1 优先4", "G2 优先1", "G2 优先2", "G2 优先3", "G2 优先4"])]
    [GroupPreset("TTHH/MMRR", [0, 1, 2, 3, 4, 5, 6, 7])]
    [GroupPreset("TMRH/TMRH", [0, 4, 3, 7, 1, 5, 2, 6])]
    public GroupAssignmentUnique P3ApocalypseAssignments = GroupAssignmentUnique.DefaultRoles();

    [PropertyDisplay("P3 启示录：输出交换（仅考虑优先级 1/2 与 3/4 内部交换，假定分别为近战与远程）")]
    public bool P3ApocalypseUptime;

    [PropertyDisplay("P3 启示录：忽略交换，分散使用初始固定位置")]
    public bool P3ApocalypseStaticSpreads;

    [PropertyDisplay("P4 暗光龙诗：分配（优先级较低者更靠顺时针，优先级最低的辅助踩北塔）")]
    [GroupDetails(["辅助 优先1", "辅助 优先2", "辅助 优先3", "辅助 优先4", "输出 优先1", "输出 优先2", "输出 优先3", "输出 优先4"])]
    [GroupPreset("默认（治疗北）", [2, 3, 0, 1, 4, 5, 6, 7])]
    public GroupAssignmentUnique P4DarklitDragonsongAssignments = new() { Assignments = [2, 3, 0, 1, 4, 5, 6, 7] };

    [PropertyDisplay("P4 时间结晶：爪分配（优先级较低者去西）")]
    [GroupDetails(["优先 1", "优先 2", "优先 3", "优先 4", "优先 5", "优先 6", "优先 7", "优先 8"])]
    [GroupPreset("默认 HTMR", [3, 2, 1, 0, 4, 5, 6, 7])]
    public GroupAssignmentUnique P4CrystallizeTimeAssignments = new() { Assignments = [3, 2, 1, 0, 4, 5, 6, 7] };

    // ai-only settings
    [SectionStart]
    [PropertyDisplay("P1 气旋破坏（八方）：诱导时钟站位（辅助应靠近输出以便处理配对）", tooltip: "仅供 AI 使用")]
    [GroupDetails(["N", "NE", "E", "SE", "S", "SW", "W", "NW"])]
    [GroupPreset("默认", [0, 4, 6, 2, 5, 3, 7, 1])]
    public GroupAssignmentUnique P1CyclonicBreakSpots = new() { Assignments = [0, 4, 6, 2, 5, 3, 7, 1] };

    [PropertyDisplay("P1 气旋破坏（八方）：配对躲避方向", tooltip: "仅供 AI 使用")]
    [PropertyCombo("Supports CW, DD CCW", "Supports CCW, DD CW")]
    public bool P1CyclonicBreakStackSupportsCCW = true;

    [PropertyDisplay("P1 气旋破坏（八方）：辅助分散躲避方向", tooltip: "仅供 AI 使用")]
    [PropertyCombo("CW", "CCW")]
    public bool P1CyclonicBreakSpreadSupportsCCW;

    [PropertyDisplay("P1 气旋破坏（八方）：输出分散躲避方向", tooltip: "仅供 AI 使用")]
    [PropertyCombo("CW", "CCW")]
    public bool P1CyclonicBreakSpreadDDCCW;

    [PropertyDisplay("P1 理想乡之空：初始时钟站位（MT 应靠近 OT 以便处理死刑）", tooltip: "仅供 AI 使用")]
    [GroupDetails(["N", "NE", "E", "SE", "S", "SW", "W", "NW"])]
    [GroupPreset("默认", [0, 1, 6, 2, 5, 3, 7, 4])]
    public GroupAssignmentUnique P1UtopianSkyInitialSpots = new() { Assignments = [0, 1, 6, 2, 5, 3, 7, 4] };

    [PropertyDisplay("P1 理想乡之空：分散站位（G1 从北逆时针，G2 从东北顺时针）", tooltip: "仅供 AI 使用")]
    [GroupDetails(["G1 近", "G1 远 中央", "G1 远 左", "G1 远 右", "G2 近", "G2 远 中央", "G2 远 左", "G2 远 右"])]
    [GroupPreset("默认", [1, 5, 0, 4, 2, 6, 3, 7])]
    public GroupAssignmentUnique P1UtopianSkySpreadSpots = new() { Assignments = [1, 5, 0, 4, 2, 6, 3, 7] };

    [PropertyDisplay("P2 镜中镜：第一次八方分散站位（从首领看向蓝镜）", tooltip: "仅供 AI 使用")]
    [GroupDetails(["首领对面右侧", "首领对面左侧", "首领侧面右侧", "首领侧面左侧", "镜子对角右侧", "镜子对角左侧", "镜子墙右侧", "镜子墙左侧"])]
    [GroupPreset("默认", [0, 1, 4, 5, 2, 3, 6, 7])]
    public GroupAssignmentUnique P2MirrorMirror1SpreadSpots = new() { Assignments = [0, 1, 4, 5, 2, 3, 6, 7] };

    [PropertyDisplay("P2 镜中镜：第二次八方分散站位（看向红镜；若两面红镜对称则假定顺时针旋转）", tooltip: "仅供 AI 使用")]
    [GroupDetails(["首领墙对面另一侧", "首领墙面向另一侧", "首领中央", "首领对角", "镜子墙右侧", "镜子墙左侧", "镜子中央右侧", "镜子中央左侧"])]
    [GroupPreset("默认", [1, 0, 6, 7, 2, 3, 4, 5])]
    public GroupAssignmentUnique P2MirrorMirror2SpreadSpots = new() { Assignments = [1, 0, 6, 7, 2, 3, 4, 5] };

    [PropertyDisplay("P2 光之暴走后放逐：分散时钟站位（辅助应靠近输出以便处理配对）", tooltip: "仅供 AI 使用")]
    [GroupDetails(["N", "NE", "E", "SE", "S", "SW", "W", "NW"])]
    [GroupPreset("默认", [0, 4, 6, 2, 5, 3, 7, 1])]
    public GroupAssignmentUnique P2Banish2SpreadSpots = new() { Assignments = [0, 4, 6, 2, 5, 3, 7, 1] };

    [PropertyDisplay("P2 光之暴走后放逐：从默认分散点移动以处理配对的职能", tooltip: "仅供 AI 使用")]
    [PropertyCombo("DD", "Supports")]
    public bool P2Banish2SupportsMoveToStack = true;

    [PropertyDisplay("P2 光之暴走后放逐：处理配对时的移动方向", tooltip: "仅供 AI 使用")]
    [PropertyCombo("CW", "CCW")]
    public bool P2Banish2MoveCCWToStack = true;

    [PropertyDisplay("P2 中间阶段：时钟站位（正方位优先处理水晶，斜方位诱导）", tooltip: "仅供 AI 使用")]
    [GroupDetails(["N", "NE", "E", "SE", "S", "SW", "W", "NW"])]
    [GroupPreset("默认", [0, 2, 5, 3, 4, 6, 7, 1])]
    public GroupAssignmentUnique P2IntermissionClockSpots = new() { Assignments = [0, 2, 5, 3, 4, 6, 7, 1] };

    [PropertyDisplay("P3 启示录：1 队暗水 1 方向（2 队相反）", tooltip: "仅供 AI 使用")]
    [PropertySlider(-180, 180)]
    public float P3ApocalypseDarkWater1ReferenceDirection = -90;

    [PropertyDisplay("P3 至暗之舞：诱导者", tooltip: "仅供 AI 使用")]
    [PropertyCombo("MT", "OT")]
    public bool P3DarkestDanceOTBait;

    [PropertyDisplay("P4 忧郁之舞：诱导者", tooltip: "仅供 AI 使用")]
    [PropertyCombo("MT", "OT")]
    public bool P4SomberDanceOTBait = true;

    [PropertyDisplay("P5 死亡轮回：左右分配", tooltip: "仅供 AI 使用")]
    [GroupDetails(["左（面向首领）", "右（面向首领）"])]
    public GroupAssignmentLightParties P5AkhMornAssignments = GroupAssignmentLightParties.DefaultLightParties();

    [PropertyDisplay("P5 极化打击：诱导顺序", tooltip: "仅供 AI 使用")]
    [GroupDetails(["左 1", "左 2", "左 3", "左 4", "右 1", "右 2", "右 3", "右 4"])]
    [GroupPreset("TMRH", [0, 4, 3, 7, 1, 5, 2, 6])]
    public GroupAssignmentUnique P5PolarizingStrikesAssignments = new() { Assignments = [0, 4, 3, 7, 1, 5, 2, 6] };
}
