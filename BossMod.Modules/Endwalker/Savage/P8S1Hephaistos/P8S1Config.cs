namespace BossMod.Endwalker.Savage.P8S1Hephaistos;

[ConfigDisplay(Order = 0x181, Parent = typeof(EndwalkerConfig))]
public class P8S1Config() : ConfigNode()
{
    [PropertyDisplay("蛇 1：分配")]
    [GroupDetails(["优先1（始终从北顺时针）", "优先2（从北顺时针让位）", "优先3（从西北逆时针让位）", "优先4（始终从西北逆时针）"])]
    [GroupPreset("PF", [0, 1, 2, 3, 0, 1, 2, 3])]
    [GroupPreset("Hector", [2, 1, 3, 0, 2, 1, 3, 0])]
    public GroupAssignmentDDSupportPairs Snake1Assignments = GroupAssignmentDDSupportPairs.DefaultMeleeTogether();

    [PropertyDisplay("蛇 2：分配")]
    [GroupDetails(["G1 (NW/CCW) flex", "G2 (SE/CW) flex", "G1 (NW/CCW) fixed", "G2 (SE/CW) fixed"])]
    [GroupPreset("PF/Hector", [0, 1, 2, 3, 0, 1, 2, 3])]
    public GroupAssignmentDDSupportPairs Snake2Assignments = GroupAssignmentDDSupportPairs.DefaultMeleeTogether();

    [PropertyDisplay("蛇 2：使用方位优先级（G1 北/西，野队打法），而非顺序（G1 从西北逆时针第一个安全点，Hector 打法）")]
    public bool Snake2CardinalPriorities = true;
}
