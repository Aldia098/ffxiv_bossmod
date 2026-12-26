namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig), Group = "职业专属")]
class WHMConfig : ConfigNode
{
    [PropertyDisplay("使神速魔与镜头方向对齐")]
    public bool AlignDashToCamera = false;
}
