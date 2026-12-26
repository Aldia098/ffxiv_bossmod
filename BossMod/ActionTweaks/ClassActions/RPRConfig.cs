namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig), Group = "职业专属")]
class RPRConfig : ConfigNode
{
    [PropertyDisplay("使地狱出境/入境与镜头方向对齐")]
    public bool AlignDashToCamera = false;
}
