namespace BossMod.Endwalker.Savage.P4S2Hesperos;

[ConfigDisplay(Order = 0x142, Parent = typeof(EndwalkerConfig))]
public class P4S2Config() : ConfigNode()
{
    [PropertyDisplay("第四幕：暗减益逆时针走 1/8 去踩塔")]
    public bool Act4DarkSoakCCW = false;

    [PropertyDisplay("第四幕：逆时针走 3/8 断开水连线")]
    public bool Act4WaterBreakCCW = false;

    [PropertyDisplay("谢幕：输出先解除减益")]
    public bool CurtainCallDDFirst = false;
}
