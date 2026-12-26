namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig), Group = "职业专属")]
class PCTConfig : ConfigNode
{
    [PropertyDisplay("使以太变移与镜头方向对齐")]
    public bool AlignDashToCamera = false;
}
