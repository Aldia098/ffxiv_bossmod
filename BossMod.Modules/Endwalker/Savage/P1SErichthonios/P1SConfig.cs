namespace BossMod.Endwalker.Savage.P1SErichthonios;

[ConfigDisplay(Order = 0x110, Parent = typeof(EndwalkerConfig))]
public class P1SConfig() : ConfigNode()
{
    public enum Corner { NW, NE, SE, SW }

    [PropertyDisplay("节制：非对称图案中与北方交换的角落")]
    public Corner IntemperanceAsymmetricalSwapCorner = Corner.NW;
}
