namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig), Group = "职业专属")]
class WARConfig : ConfigNode
{
    [PropertyDisplay("优先对自己使用死斗；需要启用智能选目标（并允许通过鼠标悬停覆盖目标）")]
    public bool HolmgangSelf = true;
}
