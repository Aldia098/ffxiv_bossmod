namespace BossMod.Endwalker.Savage.P8S2;

[ConfigDisplay(Order = 0x182, Parent = typeof(EndwalkerConfig))]
public class P8S2Config() : ConfigNode()
{
    [PropertyDisplay("无限荒芜：坦克/治疗走右侧")]
    public bool LimitlessDesolationTHRight = false;

    [PropertyDisplay("高概念 1：长减益踩南塔")]
    public bool HC1LongGoS = true;
}
