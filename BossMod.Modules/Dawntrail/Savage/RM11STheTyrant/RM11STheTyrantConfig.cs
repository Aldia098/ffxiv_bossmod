namespace BossMod.Dawntrail.Savage.RM11STheTyrant;

[ConfigDisplay(Parent = typeof(DawntrailConfig), Order = -2)]
public class RM11STheTyrantConfig : ConfigNode
{
    [PropertyDisplay("战利品武器：在小地图上显示站位提示", tooltip: "同时启用场景内移动提示（见 设置 -> 首领模块与雷达 -> 在游戏场景中显示移动提示）")]
    public bool WeaponHints = true;

    [PropertyDisplay("战利品武器：八方分散诱导位置（相对首领朝向）", depends: nameof(WeaponHints))]
    [GroupDetails(["N", "NE", "E", "SE", "S", "SW", "W", "NW"])]
    [GroupPreset("PF standard clock spots", [0, 4, 6, 2, 5, 3, 7, 1])]
    public GroupAssignmentUnique WeaponHintsScythe = new() { Assignments = [0, 4, 6, 2, 5, 3, 7, 1] };

    public enum HintSword
    {
        [PropertyDisplay("无提示")]
        None,
        [PropertyDisplay("面向首领时，小队1在左、小队2在右")]
        Standard,
        [PropertyDisplay("面向首领时，小队1在右、小队2在左")]
        Flipped
    }

    [PropertyDisplay("战利品武器：剑诱导位置")]
    public HintSword WeaponHintsSword = HintSword.Standard;

    public enum HintForegoneFatality
    {
        [PropertyDisplay("无")]
        None,
        [PropertyDisplay("MT 北陨石，OT 南陨石")]
        StandardNS
    }

    [PropertyDisplay("流星雨：陨石连线分配")]
    public HintForegoneFatality ForegoneFatalityAssignments = HintForegoneFatality.StandardNS;

    [PropertyDisplay("黄道践踏：踩塔优先级，从北顺时针")]
    [GroupDetails(["Tank 1", "Tank 2", "1", "2", "3", "4", "5", "6"])]
    [GroupPreset("One melee per tower; flex order H -> R", [0, 1, 3, 4, 2, 7, 5, 6])]
    [GroupPreset("One melee per tower; flex order R -> H", [0, 1, 5, 6, 2, 7, 3, 4])]
    public GroupAssignmentUnique StampedeTowersAssignment = new() { Assignments = [0, 1, 2, 3, 6, 7, 4, 5] };
}
