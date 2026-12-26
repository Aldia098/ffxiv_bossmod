namespace BossMod.Dawntrail.Savage.RM08SHowlingBlade;

[ConfigDisplay(Order = -5, Parent = typeof(DawntrailConfig))]
public class RM08SHowlingBladeConfig : ConfigNode
{
    public enum ReignStrategy
    {
        [PropertyDisplay("显示当前职能的两个安全点")]
        Any,
        [PropertyDisplay("从场地中央面向首领时，假定 G1 在左、G2 在右")]
        Standard,
        [PropertyDisplay("从场地中央面向首领时，假定 G1 在右、G2 在左")]
        Inverse,
        [PropertyDisplay("无")]
        Disabled
    }

    [PropertyDisplay("革命统治站位提示")]
    public ReignStrategy ReignHints = ReignStrategy.Standard;

    public enum TerrestrialRageStrategy
    {
        [PropertyDisplay("无提示")]
        None,
        [PropertyDisplay("时钟站位 - 分摊标记去北/东北安全点，分散随之调整")]
        Clock,
        // Toxic, DN TODO
    }

    [PropertyDisplay("大地之怒")]
    public TerrestrialRageStrategy TRHints = TerrestrialRageStrategy.None;

    [PropertyDisplay("招月：在小地图上高亮第一与第三安全象限（俗称四象限月光）")]
    public bool QuadMoonlightHints = false;

    public enum LamentTowerStrategy
    {
        [PropertyDisplay("无踩塔提示")]
        None,
        [PropertyDisplay("Rinon - 治疗南，长坦西南，长坦搭档东南，长奶搭档北，短坦及其搭档北")]
        Rinon,
    }

    [PropertyDisplay("孤狼悲歌")]
    public LamentTowerStrategy TowerHints = LamentTowerStrategy.Rinon;

    [PropertyDisplay("风牙/石牙时钟站位", tooltip: "仅供 AI 使用")]
    [GroupDetails(["N", "NE", "E", "SE", "S", "SW", "W", "NW"])]
    [GroupPreset("默认", [0, 4, 6, 2, 5, 3, 7, 1])]
    public GroupAssignmentUnique WindfangStonefangSpots = new() { Assignments = [0, 4, 6, 2, 5, 3, 7, 1] };
}
