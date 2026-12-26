using BossMod.Autorotation;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;

namespace BossMod.Dawntrail.Savage.RM12S2TheLindwurm;

[ConfigDisplay(Parent = typeof(DawntrailConfig), Order = -1)]
public class RM12S2TheLindwurmConfig : ConfigNode
{
    public Replication2Tethers Rep2Assignments = new()
    {
        RelativeNorth = Replication2Tethers.DN.RelativeNorth,
        RolesOrdered = [.. Replication2Tethers.DN.RolesOrdered]
    };
    public Replication3Tethers Rep3Assignments = new() { RolesOrdered = [.. Replication3Tethers.DN.RolesOrdered] };

    public override void DrawCustom(string? page, UITree tree, WorldState ws, RotationDatabase? db)
    {
        Rep2Assignments.DrawCustom(tree, Modified);
        Rep3Assignments.DrawCustom(tree, Modified);
    }
}

public enum Clockspot
{
    [PropertyDisplay("北")]
    N,
    [PropertyDisplay("东北")]
    NE,
    [PropertyDisplay("东")]
    E,
    [PropertyDisplay("东南")]
    SE,
    [PropertyDisplay("南")]
    S,
    [PropertyDisplay("西南")]
    SW,
    [PropertyDisplay("西")]
    W,
    [PropertyDisplay("西北")]
    NW
}

public enum Replication2Role
{
    [PropertyDisplay("首领")]
    Boss,
    [PropertyDisplay("无")]
    None,
    [PropertyDisplay("扇形（顺时针）")]
    Cone1,
    [PropertyDisplay("扇形（逆时针）")]
    Cone2,
    [PropertyDisplay("分摊（顺时针）")]
    Stack1,
    [PropertyDisplay("分摊（逆时针）")]
    Stack2,
    [PropertyDisplay("分散（顺时针）")]
    Defam1,
    [PropertyDisplay("分散（逆时针）")]
    Defam2,
}

public enum Cardinal
{
    N,
    S
}

public record struct ReplicatedCloneOrder(Cardinal Group, int Order)
{
    public override readonly string ToString() => $"{Group}{Order + 1}";
}

public class Replication2Tethers
{
    public Replication2Role[] RolesOrdered = new Replication2Role[8];
    public Clockspot RelativeNorth = Clockspot.N;

    public Replication2Role this[int index] => IsValid() ? RolesOrdered[index] : Replication2Role.None;
    public Replication2Role this[Clockspot index] => this[(int)index];

    public bool IsValid() => RolesOrdered.Distinct().Count() == 8;

    public void DrawCustom(UITree tree, Event modified)
    {
        ConfigUI.DrawGroupPresetIndicator("rep2clone", "", () => DrawContextMenu(modified));
        foreach (var _ in tree.Node("Replication 2: clone assignments"))
        {
            if (UICombo.Enum("Relative north (for tether priority)", ref RelativeNorth))
                modified.Fire();

            using (var table = ImRaii.Table("tab2", 10, ImGuiTableFlags.SizingFixedFit))
            {
                if (table)
                {
                    foreach (var r in typeof(Clockspot).GetEnumValues())
                        ImGui.TableSetupColumn(r.ToString(), ImGuiTableColumnFlags.None, 25);
                    ImGui.TableSetupColumn("Role");
                    ImGui.TableHeadersRow();

                    foreach (var r in typeof(Replication2Role).GetEnumValues().Cast<Replication2Role>())
                    {
                        ImGui.TableNextRow();
                        for (var i = 0; i < RolesOrdered.Length; i++)
                        {
                            ImGui.TableNextColumn();
                            if (ImGui.RadioButton($"###r{r}_i{i}", RolesOrdered[i] == r))
                            {
                                RolesOrdered[i] = r;
                                modified.Fire();
                            }
                        }
                        ImGui.TableNextColumn();
                        ImGui.TextUnformatted(UICombo.EnumString(r));
                    }
                }
            }

            if (IsValid())
            {
                using (ImRaii.PushColor(ImGuiCol.Text, 0xFF00FF00))
                    ImGui.TextUnformatted("All good!");
            }
            else
            {
                using (ImRaii.PushColor(ImGuiCol.Text, 0xFF00FFFF))
                    ImGui.TextUnformatted("Invalid assignments: roles must be unique");
            }
        }
    }

    void DrawContextMenu(Event modified)
    {
        if (ImGui.MenuItem("DN: true North; stack paired with stack"))
        {
            ReplaceWith(DN);
            modified.Fire();
        }
        if (ImGui.MenuItem("Banana Codex: West-relative; stack paired with defam"))
        {
            ReplaceWith(BC);
            modified.Fire();
        }
    }

    void ReplaceWith(Replication2Tethers preset)
    {
        Array.Copy(preset.RolesOrdered, RolesOrdered, 8);
        RelativeNorth = preset.RelativeNorth;
    }

    public static readonly Replication2Tethers DN = new()
    {
        RolesOrdered = [Replication2Role.Boss, Replication2Role.Cone1, Replication2Role.Stack1, Replication2Role.Defam1, Replication2Role.None, Replication2Role.Defam2, Replication2Role.Stack2, Replication2Role.Cone2],
        RelativeNorth = Clockspot.N
    };

    public static readonly Replication2Tethers BC = new()
    {
        RolesOrdered = [Replication2Role.Boss, Replication2Role.Stack1, Replication2Role.Cone1, Replication2Role.Defam1, Replication2Role.None, Replication2Role.Defam2, Replication2Role.Cone2, Replication2Role.Stack2],
        RelativeNorth = Clockspot.W
    };
}

public enum Replication3Role
{
    [PropertyDisplay("分摊 北1")]
    Stack1,
    [PropertyDisplay("分摊 北2")]
    Stack2,
    [PropertyDisplay("分摊 南1")]
    Stack3,
    [PropertyDisplay("分摊 南2")]
    Stack4,
    [PropertyDisplay("分散 北1")]
    Defam1,
    [PropertyDisplay("分散 北2")]
    Defam2,
    [PropertyDisplay("分散 南1")]
    Defam3,
    [PropertyDisplay("分散 南2")]
    Defam4,
}

public class Replication3Tethers
{
    public Replication3Role[] RolesOrdered = new Replication3Role[8];

    public Replication3Role this[int index] => IsValid() ? RolesOrdered[index] : Replication3Role.Stack1;
    public Replication3Role this[Clockspot index] => this[(int)index];

    public bool IsValid() => RolesOrdered.Distinct().Count() == 8;

    public void DrawCustom(UITree tree, Event modified)
    {
        ConfigUI.DrawGroupPresetIndicator("dreamclone", "", () => DrawContextMenu(modified));
        foreach (var _ in tree.Node("Idyllic Dream: clone assignments"))
        {
            using (var table = ImRaii.Table("tab2", 10, ImGuiTableFlags.SizingFixedFit))
            {
                if (table)
                {
                    foreach (var r in typeof(Clockspot).GetEnumValues())
                        ImGui.TableSetupColumn(r.ToString(), ImGuiTableColumnFlags.None, 25);
                    ImGui.TableSetupColumn("Role");
                    ImGui.TableHeadersRow();

                    foreach (var r in typeof(Replication3Role).GetEnumValues().Cast<Replication3Role>())
                    {
                        ImGui.TableNextRow();
                        for (var i = 0; i < RolesOrdered.Length; i++)
                        {
                            ImGui.TableNextColumn();
                            if (ImGui.RadioButton($"###r{r}_i{i}", RolesOrdered[i] == r))
                            {
                                RolesOrdered[i] = r;
                                modified.Fire();
                            }
                        }
                        ImGui.TableNextColumn();
                        ImGui.TextUnformatted(UICombo.EnumString(r));
                    }
                }
            }

            if (IsValid())
            {
                using (ImRaii.PushColor(ImGuiCol.Text, 0xFF00FF00))
                    ImGui.TextUnformatted("All good!");
            }
            else
            {
                using (ImRaii.PushColor(ImGuiCol.Text, 0xFF00FFFF))
                    ImGui.TextUnformatted("Invalid assignments: roles must be unique");
            }
        }
    }

    public static readonly Replication3Tethers DN = new()
    {
        RolesOrdered = [Replication3Role.Stack1, Replication3Role.Stack2, Replication3Role.Stack3, Replication3Role.Stack4, Replication3Role.Defam1, Replication3Role.Defam2, Replication3Role.Defam3, Replication3Role.Defam4]
    };

    public static readonly Replication3Tethers Caro = new()
    {
        RolesOrdered = [Replication3Role.Defam1, Replication3Role.Stack1, Replication3Role.Stack2, Replication3Role.Defam2, Replication3Role.Defam3, Replication3Role.Stack3, Replication3Role.Stack4, Replication3Role.Defam4]
    };

    void DrawContextMenu(Event modified)
    {
        if (ImGui.MenuItem("DN (NA): N group stacks, S group defams"))
        {
            Array.Copy(DN.RolesOrdered, RolesOrdered, 8);
            modified.Fire();
        }
        if (ImGui.MenuItem("Caro/wQc (EU): stack/defam alternate"))
        {
            Array.Copy(Caro.RolesOrdered, RolesOrdered, 8);
            modified.Fire();
        }
    }
}

public enum Element
{
    Wind,
    Dark,
    Earth,
    Fire
}

// false positive
#pragma warning disable CA1708 // Identifiers should differ by more than case
public static class WurmExtensions
{
    extension(Clockspot c)
    {
        public Angle Angle => AngleExtensions.Degrees(180 - (int)c * 45);

        public static Clockspot GetClosest(Angle input) => typeof(Clockspot).GetEnumValues().Cast<Clockspot>().MinBy(c => MathF.Abs(c.Angle.Rad - input.Rad));
    }

    extension(Replication2Role r)
    {
        public bool IsDefam => r is Replication2Role.Defam1 or Replication2Role.Defam2;
        public bool IsStack => r is Replication2Role.Stack1 or Replication2Role.Stack2;
        public bool IsCone => r is Replication2Role.Cone1 or Replication2Role.Cone2;
    }
}
