using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using System.Diagnostics;
using System.IO;

namespace BossMod;

public sealed class AboutTab(DirectoryInfo? replayDir)
{
    private readonly Color DiscordColor = Color.FromComponents(88, 101, 242);

    private string _lastErrorMessage = "";

    public void Draw()
    {
        using var wrap = ImRaii.TextWrapPos(0);

        ImGui.TextUnformatted("Boss Mod（vbm）提供首领战雷达、自动循环、技能冷却规划与 AI。所有模块均可单独开关。本标签页底部提供了 Discord 支持入口。");

        if (ImGui.Button("显示更新日志"))
            Service.Mediator.Publish(new OpenWindow(typeof(ConfigChangelogWindow)));
        ImGui.SameLine();
        ImGui.AlignTextToFramePadding();
        ImGui.TextDisabled($"版本 {typeof(AboutTab).Assembly.GetName().Version}");

        ImGui.Spacing();
        DrawSection("雷达",
        [
            "在屏幕上显示区域小地图，标出玩家位置、首领位置、即将到来的范围伤害及其他机制。",
            "无需记住技能名称的含义。",
            "可以直观看到自己是否会被即将到来的范围伤害擦到。",
            "对已支持的首领启用，可在「支持的首领」标签页查看。",
        ]);
        ImGui.Spacing();
        DrawSection("自动循环",
        [
            "尽可能执行完整且最优的循环。",
            "前往「自动循环预设」标签页创建预设。",
            "每个循环模块的成熟度会显示在提示中。",
            "使用说明可在项目的 GitHub Wiki 中查看。",
        ]);
        ImGui.Spacing();
        DrawSection("冷却规划",
        [
            "为已支持的首领创建冷却规划。",
            "在特定战斗中替代自动循环。",
            "可在指定时间自动释放指定技能。",
            "使用说明可在项目的 GitHub Wiki 中查看。",
        ]);
        ImGui.Spacing();
        DrawSection("AI",
        [
            "在首领战中自动走位。",
            "根据首领模块判定的安全区域自动移动角色，这些区域也会显示在雷达上。",
            "请勿在任何小队内容中使用。",
            "可被其他插件调用，用于自动化整场任务。",
        ]);
        ImGui.Spacing();
        DrawSection("回放",
        [
            "便于编写首领模块、分析问题以及制作冷却规划。",
            "寻求帮助时请务必提供回放！请注意，回放中会包含你的角色名！",
            "可在 设置 > 常规 > 回放 > 显示回放管理界面 中启用（或开启自动录制）。",
            $"文件位于 '{HideUserFolder(replayDir)}'。",
        ]);
        ImGui.Spacing();
        ImGui.Spacing();

        using (ImRaii.PushColor(ImGuiCol.Button, DiscordColor.ABGR))
            if (ImGui.Button("Puni.sh Discord"))
                _lastErrorMessage = OpenLink("https://discord.gg/Zzrcc8kmvy");
        UIMisc.SameLineOrWrap(UIMisc.ButtonWidth("Boss Mod 仓库"));
        if (ImGui.Button("Boss Mod 仓库"))
            _lastErrorMessage = OpenLink("https://github.com/Aldia098/ffxiv_bossmod");
        UIMisc.SameLineOrWrap(UIMisc.ButtonWidth("Boss Mod Wiki 教程"));
        if (ImGui.Button("Boss Mod Wiki 教程"))
            _lastErrorMessage = OpenLink("https://github.com/awgil/ffxiv_bossmod/wiki");
        UIMisc.SameLineOrWrap(UIMisc.ButtonWidth("打开回放文件夹"));
        if (ImGui.Button("打开回放文件夹") && replayDir != null)
            _lastErrorMessage = OpenDirectory(replayDir);

        if (_lastErrorMessage.Length > 0)
            UIMisc.Banner(FontAwesomeIcon.ExclamationTriangle, _lastErrorMessage, UIMisc.ColorDanger);
    }

    private static void DrawSection(string title, string[] bulletPoints)
    {
        UIMisc.SectionHeader(title);
        foreach (var point in bulletPoints)
        {
            ImGui.Bullet();
            ImGui.SameLine();
            ImGui.TextUnformatted(point);
        }
    }

    private static string HideUserFolder(DirectoryInfo? dir)
    {
        var path = dir?.FullName ?? "";
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        return appData.Length > 0 && path.StartsWith(appData, StringComparison.OrdinalIgnoreCase) ? "%APPDATA%" + path[appData.Length..] : path;
    }

    private string OpenLink(string link)
    {
        try
        {
            Process.Start(new ProcessStartInfo(link) { UseShellExecute = true });
            return "";
        }
        catch (Exception e)
        {
            Service.Log($"Error opening link {link}: {e}");
            return $"无法打开链接 '{link}'，请在浏览器中手动打开。";
        }
    }

    private string OpenDirectory(DirectoryInfo dir)
    {
        if (!dir.Exists)
            return $"未找到目录 '{dir}'。";

        try
        {
            Process.Start(new ProcessStartInfo(dir.FullName) { UseShellExecute = true });
            return "";
        }
        catch (Exception e)
        {
            Service.Log($"Error opening directory {dir}: {e}");
            return $"无法打开文件夹 '{dir}'，请手动打开。";
        }
    }
}
