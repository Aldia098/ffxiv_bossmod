namespace BossMod.Dawntrail.Extreme.Ex3Sphene;

[ConfigDisplay(Order = 0x030, Parent = typeof(DawntrailConfig))]
class Ex3SpheneConfig() : ConfigNode()
{
    [PropertyDisplay("绝对权威：忽略核爆，集合分摊")]
    public bool AbsoluteAuthorityIgnoreFlares = true;
}
