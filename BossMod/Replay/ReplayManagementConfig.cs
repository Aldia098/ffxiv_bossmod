namespace BossMod;

[ConfigDisplay(Name = "回放", Order = 0, Group = "常规")]
public class ReplayManagementConfig : ConfigNode
{
    [PropertyDisplay("显示回放管理界面")]
    public bool ShowUI = false;

    [PropertyDisplay("在任务开始/结束或野外模块开始/结束时自动录制回放")]
    public bool AutoRecord = true;

    [PropertyDisplay("在任务记录回放中自动录制", depends: nameof(AutoRecord))]
    public bool AutoARR = true;

    [PropertyDisplay("匿名化回放", tooltip: "关闭此选项后，回放将包含你的角色名以及你遇到的其他玩家名称，同时也会包含你与小队成员的内容 ID。", since: "7.5.5.4")]
    public bool Anonymize = true;

    [PropertyDisplay("保留的最大回放数量（超出后删除）")]
    [PropertySlider(0, 1000)]
    public int MaxReplays = 20;

    [PropertyDisplay("在回放中记录并保存服务器数据包")]
    public bool RecordServerPackets = false;

    [PropertyDisplay("将服务器数据包写入 dalamud.log")]
    public bool DumpServerPackets = false;

    [PropertyDisplay("写入 dalamud.log 时忽略其他玩家的数据包")]
    public bool DumpServerPacketsPlayerOnly = false;

    [PropertyDisplay("将客户端数据包写入 dalamud.log")]
    public bool DumpClientPackets = false;

    [PropertyDisplay("录制日志格式")]
    public ReplayLogFormat WorldLogFormat = ReplayLogFormat.BinaryCompressed;

    [PropertyDisplay("按区域或任务文件夹整理回放", tooltip: "启用后，「保留的最大回放数量」会分别应用于每个文件夹，而不是全部回放的总数。")]
    public bool ZoneSubfolders = false;

    [PropertyDisplay("自动上传匿名回放", since: "7.5.8.15")]
    public bool Upload = false;
}
