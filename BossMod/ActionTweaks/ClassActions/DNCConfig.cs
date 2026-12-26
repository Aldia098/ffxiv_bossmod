namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig), Group = "职业专属")]
class DNCConfig : ConfigNode
{
    [PropertyDisplay("使前冲步与镜头方向对齐")]
    public bool AlignDashToCamera = false;
}
