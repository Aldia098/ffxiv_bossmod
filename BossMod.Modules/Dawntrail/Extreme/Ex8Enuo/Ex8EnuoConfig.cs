namespace BossMod.Dawntrail.Extreme.Ex8Enuo;

[ConfigDisplay(Parent = typeof(DawntrailConfig))]
public class Ex8EnuoConfig : ConfigNode
{
    [PropertyDisplay("虚空凝视踩圈分配（从坦克球顺时针）")]
    [GroupDetails(["Tank A", "Tank B", "2A", "2B", "3A", "3B", "4A", "4B"])]
    [GroupPreset("THMR (Hector)", [0, 1, 2, 3, 4, 5, 6, 7])]
    public GroupAssignmentUnique VoidGaze = new() { Assignments = [0, 1, 2, 3, 4, 5, 6, 7] };

    [PropertyDisplay("中间阶段踩塔/诱导分配（从北顺时针）")]
    [GroupDetails(["1", "2", "3", "4", "5", "6", "7", "8"])]
    [GroupPreset("G1 W, G2 E", [6, 0, 4, 2, 5, 3, 7, 1])]
    public GroupAssignmentUnique IntermissionTower = new() { Assignments = [6, 0, 4, 2, 5, 3, 7, 1] };
}
