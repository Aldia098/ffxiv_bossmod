namespace BossMod.Shadowbringers.Ultimate.TEA;

public class GroupAssignmentFourUnique : GroupAssignment
{
    public static GroupAssignmentFourUnique Default()
    {
        var r = new GroupAssignmentFourUnique();
        r[PartyRolesConfig.Assignment.M1] = 3;
        r[PartyRolesConfig.Assignment.M2] = 2;
        r[PartyRolesConfig.Assignment.R1] = 1;
        r[PartyRolesConfig.Assignment.R2] = 0;
        r[PartyRolesConfig.Assignment.MT] = r[PartyRolesConfig.Assignment.OT] = r[PartyRolesConfig.Assignment.H1] = r[PartyRolesConfig.Assignment.H2] = 4;
        return r;
    }

    public override bool Validate()
    {
        var assigned = new int[5];

        for (var i = 0; i < (int)PartyRolesConfig.Assignment.Unassigned; i++)
        {
            if (Assignments[i] >= 0)
                assigned[Assignments[i]]++;
        }

        // TODO: implement doll skip, i don't know what people do with dolls there
        //if (assigned.Sum() == 0)
        //    return true;

        return assigned[0] == 1 && assigned[1] == 1 && assigned[2] == 1 && assigned[3] == 1;
    }
}

[ConfigDisplay(Order = 0x200, Parent = typeof(ShadowbringersConfig))]
public class TEAConfig() : ConfigNode()
{
    [PropertyDisplay("P1：人偶分配（中间龙卷 = 相对南方）")]
    [GroupDetails(["NW", "NE", "SE", "SW", "忽略"])]
    [GroupPreset("NA standard", [4, 4, 4, 4, 3, 2, 1, 0])]
    //[GroupPreset("Ignore dolls", [4, 4, 4, 4, 4, 4, 4, 4])]
    public GroupAssignmentFourUnique P1DollAssignments = GroupAssignmentFourUnique.Default();

    [PropertyDisplay("P1：将其他玩家的人偶标为禁止目标", tooltip: "需要有效的「人偶分配」配置（文字不能为黄色）。\n\nVBM 自动循环不会对禁止目标使用技能；若在技能调整中启用了「对手动按下的技能使用自定义队列」，也会阻止你手动这样做。\n\n必要时可快速连按两次技能，对禁止目标使用。")]
    public bool P1DollPullSafety = true;

    public enum P2Intermission
    {
        [PropertyDisplay("不显示任何提示")]
        None,

        [PropertyDisplay("始终显示 西->东北 提示")]
        AlwaysFirst,

        [PropertyDisplay("1/2/5/6 为 西->东北，3/4/7/8 为 东->西南")]
        FirstForOddPairs,
    }

    [PropertyDisplay("中间阶段：安全点提示")]
    public P2Intermission P2IntermissionHints = P2Intermission.FirstForOddPairs;

    [PropertyDisplay("P2：死刑宣告配对分配")]
    [GroupDetails(["配对 1", "配对 2", "配对 3", "配对 4"])]
    [GroupPreset("近战一起", [0, 1, 2, 3, 0, 1, 2, 3])]
    [GroupPreset("DD CCW", [0, 2, 1, 3, 1, 0, 2, 3])]
    public GroupAssignmentDDSupportPairs P2NisiPairs = GroupAssignmentDDSupportPairs.DefaultMeleeTogether();
}
