using BossMod.Autorotation;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Lumina.Excel.Sheets;

namespace BossMod.Global.DeepDungeon;

[ConfigDisplay(Name = "自动深层迷宫（实验性）", Parent = typeof(ModuleConfig))]
public class AutoDDConfig : ConfigNode
{
    public enum ClearBehavior
    {
        [PropertyDisplay("不自动选目标")]
        None,
        [PropertyDisplay("通道开启时停止")]
        Passage,
        [PropertyDisplay("未满级时攻击所有目标，否则在通道开启时停止")]
        Leveling,
        [PropertyDisplay("攻击所有目标")]
        All,
    }

    [PropertyDisplay("启用模块", tooltip: "此功能为实验性，请自行承担风险。有时需要你协助 AI 导航。")]
    public bool Enable = true;
    [PropertyDisplay("启用小地图")]
    public bool EnableMinimap = true;
    [PropertyDisplay("小地图缩放")]
    [PropertySlider(0.2f, 3)]
    public float MinimapScale = 1.0f;
    [PropertyDisplay("尽量避开陷阱", tooltip: "避开来自 Palantir 数据的已知陷阱位置。（视界魔石揭示的陷阱始终会被避开。）")]
    public bool TrapHints = true;
    [PropertyDisplay("在游戏场景中绘制可能的陷阱位置")]
    public bool DrawTraps = false;

    [PropertyDisplay("打开宝箱")]
    public bool OpenTreasure = true;

    [PropertyDisplay("自动选怪行为")]
    public ClearBehavior AutoClear = ClearBehavior.Leveling;

    [PropertyDisplay("在非首领层禁用持续伤害（仅影响 VBM 自动循环）")]
    public bool ForbidDOTs = false;

    [PropertyDisplay("暂停导航前最多拉怪数量（0 = 战斗中不导航）")]
    [PropertySlider(0, 15)]
    public int MaxPull = 0;
    [PropertyDisplay("尽量利用地形卡视野", tooltip: "此功能为实验性。某些情况下可能找不到安全区，请留意角色。")]
    public bool AutoLOS = false;

    [PropertyDisplay("进入下一层前先探索全部房间")]
    public bool FullClear = false;

    public BitMask AutoPoms;
    public BitMask AutoMagicite;
    public BitMask AutoDemiclone;

    public override void DrawCustom(string? page, UITree tree, WorldState ws, RotationDatabase? db)
    {
        UIMisc.SectionHeader("自动魔石");

        using var _ = ImRaii.PushIndent(ImGui.GetFrameHeight());

        ImGui.Spacing();

        ImGui.TextWrapped("当金宝箱中出现你无法携带的魔石时，会使用已选中的魔石。组队时禁用。");

        ImGui.Spacing();

        for (var i = 1; i < (int)PomanderID.Count; i++)
            using (ImRaii.PushId($"pom{i}"))
            {
                var row = Service.LuminaRow<DeepDungeonItem>((uint)i)!.Value;
                var wrap = Service.Texture.GetFromGameIcon(row.Icon).GetWrapOrEmpty();
                var scale = new Vector2(32 * ImGuiHelpers.GlobalScale);
                ImGui.Image(wrap.Handle, scale, new Vector2(0), tintCol: new Vector4(1) with { W = AutoPoms[i] ? 1 : 0.4f });
                if (ImGui.IsItemClicked())
                {
                    AutoPoms.Toggle(i);
                    Modified.Fire();
                }
                if (ImGui.IsItemHovered())
                {
                    ImGui.SetTooltip(row.Name.ToString());
                    ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
                }
                if (i % 8 > 0)
                    ImGui.SameLine();
            }

        ImGui.Text(""); // undo last sameline

        ImGui.Spacing();
    }
}
