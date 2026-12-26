using BossMod.Autorotation;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;

namespace BossMod.ActionTweaks.CustomCombos;

public sealed class SlotCombo
{
    public uint Job; // saved hotbar index (0 for shared hotbars, class/job id otherwise, pvp hotbars have their own)
    public uint Bar; // 0-9 normal hotbars, 10-17 cross hotbars
    public uint Slot;
    public bool Enabled = true;
    public string Preset = ""; // autorotation preset name
    public List<uint> Actions = []; // allowed base actions; empty = any
}

[ConfigDisplay(Name = "自定义连击", Parent = typeof(ActionTweaksConfig), Order = -5)]
public sealed class CustomComboConfig : ConfigNode
{
    [PropertyDisplay("启用自定义连击", since: "7.5.8.20")]
    public bool Enabled = false;

    public List<SlotCombo> Slots = [];
    public ComboHotbarsConfig Hotbars = new();

    public SlotCombo? Find(uint job, uint bar, uint slot) => Slots.Find(s => s.Job == job && s.Bar == bar && s.Slot == slot);

    public override void DrawCustom(string? page, UITree tree, WorldState ws, RotationDatabase? db)
    {
        UIMisc.SectionHeader("连击热键栏");
        if (ImGui.Checkbox("启用连击热键栏", ref Hotbars.Enabled))
            Modified.Fire();
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("在 vbm 加载期间，将热键栏布局保存在普通热键栏之上。");
        using (ImRaii.Disabled(!Hotbars.Enabled))
        using (ImRaii.PushIndent())
        {
            if (ImGui.Checkbox("显示原始布局", ref Hotbars.ShowVanilla))
                Modified.Fire();
            if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
                ImGui.SetTooltip("隐藏连击布局。用于编辑原始热键栏。");
        }
    }
}
