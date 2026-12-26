namespace BossMod;

[ConfigDisplay(Name = "开发者设置", Order = 99, Group = "常规")]
public sealed class DeveloperConfig : ConfigNode
{
    [PropertyDisplay("障碍地图：源路径", tooltip: "应为 <仓库根目录>/BossMod/Pathfinding/ObstacleMaps")]
    public string MapSourcePath = "";

    [PropertyDisplay("障碍地图自动生成")]
    public bool AutoBitmaps = true;

    public bool DebugWindowOpen;
}
