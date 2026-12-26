namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig), Group = "职业专属")]
class DRGConfig : ConfigNode
{
    // TODO: generalize to common utility
    public enum ElusiveJumpBehavior : uint
    {
        [PropertyDisplay("游戏默认（相对角色，向后）")]
        Default = 0,

        [PropertyDisplay("相对角色，向前")]
        CharacterForward = 1,

        [PropertyDisplay("相对镜头，向后")]
        CameraBackward = 2,

        [PropertyDisplay("相对镜头，向前")]
        CameraForward = 3,
    }

    [PropertyDisplay("后跳方向")]
    public ElusiveJumpBehavior ElusiveJump = ElusiveJumpBehavior.Default;
}
