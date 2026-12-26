namespace BossMod;

[ConfigDisplay(Name = "配色方案", Order = -5, Group = "常规")]
public sealed class ColorConfig : ConfigNode
{
    [PageStart("场地")]
    [PropertyDisplay("场地：背景")]
    public Color ArenaBackground = new(0xc00f0f0f);

    [PropertyDisplay("场地：边界")]
    public Color ArenaBorder = new(0xffffffff);

    [PropertyDisplay("场地：北方高亮")]
    public Color ArenaHighlightN = new(0xff00ffff);

    [PropertyDisplay("场地：典型危险区域（范围伤害）")]
    public Color ArenaAOE = new(0x80008080);

    [PropertyDisplay("场地：典型安全区域")]
    public Color ArenaSafeFromAOE = new(0x80008000);

    // TODO: imminent aoes and dangerous players should use separate color
    [PropertyDisplay("场地：典型危险前景元素（连线等）")]
    public Color ArenaDanger = new(0xff00ffff);

    [PropertyDisplay("场地：典型安全前景元素（连线等）")]
    public Color ArenaSafe = new(0xff00ff00);

    [PropertyDisplay("场地：敌人")]
    public Color ArenaEnemy = new(0xff0000ff);

    [PropertyDisplay("场地：非敌人的重要物体（不可选中的连线起点、可交互物体等）")]
    public Color ArenaObject = new(0xff0080ff);

    [PropertyDisplay("场地：玩家角色")]
    public Color ArenaPC = new(0xff00ff00);

    [PropertyDisplay("场地：机制相关的重要玩家")]
    public Color ArenaPlayerInteresting = new(0xffc0c0c0);

    [PropertyDisplay("场地：需要特别关注的脆弱玩家")]
    public Color ArenaPlayerVulnerable = new(0xffff00ff);

    [PropertyDisplay("场地：普通/无关玩家（视设置可被职能配色覆盖）")]
    public Color ArenaPlayerGeneric = new(0xff808080);

    [PropertyDisplay("场地：不在当前小队/团队中的玩家（通常不绘制）")]
    public Color ArenaPlayerReallyGeneric = new(0x80808080);

    [PropertyDisplay("场地：普通/无关坦克")]
    public Color ArenaPlayerGenericTank = Color.FromComponents(30, 50, 110);

    [PropertyDisplay("场地：普通/无关治疗")]
    public Color ArenaPlayerGenericHealer = Color.FromComponents(30, 110, 50);

    [PropertyDisplay("场地：普通/无关近战")]
    public Color ArenaPlayerGenericMelee = Color.FromComponents(110, 30, 30);

    [PropertyDisplay("场地：普通/无关法系")]
    public Color ArenaPlayerGenericCaster = Color.FromComponents(70, 30, 110);

    [PropertyDisplay("场地：普通/无关远程物理")]
    public Color ArenaPlayerGenericPhysRanged = Color.FromComponents(110, 90, 30);

    [PropertyDisplay("场地：普通/无关焦点目标")]
    public Color ArenaPlayerGenericFocus = Color.FromComponents(0, 255, 255);

    [PropertyDisplay("场地：近战距离指示")]
    public Color ArenaMeleeRing = Color.FromComponents(255, 255, 255, 128);

    [PageStart("规划器")]
    [PropertyDisplay("规划器：背景")]
    public Color PlannerBackground = new(0x80362b00); // solarized base03; old: 0x40404040

    [PropertyDisplay("规划器：背景高亮")]
    public Color PlannerBackgroundHighlight = new(0x80423607); // solarized base02; old: n/a

    [PropertyDisplay("规划器：冷却")]
    public Color PlannerCooldown = new(0x80756e58); // solarized base01; old: 0x80808080

    [PropertyDisplay("规划器：选项的默认颜色")]
    public Color PlannerFallback = new(0x80969483); // solarized base0; old: ???

    [PropertyDisplay("规划器：效果")]
    public Color PlannerEffect = new(0x8000ff00); // TODO: solarized base1 (0x80a1a193) ???

    [PropertyDisplay("规划器：窗口")]
    public Color[] PlannerWindow = [new(0x800089b5), new(0x80164bcb), new(0x802f32dc), new(0x808236d3), new(0x80c4716c), new(0x80d28b26), new(0x8098a12a), new(0x80009985)]; // solarized accents
}
