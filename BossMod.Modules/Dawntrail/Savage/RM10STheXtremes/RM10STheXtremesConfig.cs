namespace BossMod.Dawntrail.Savage.RM10STheXtremes;

[ConfigDisplay(Parent = typeof(DawntrailConfig), Order = -3)]
public class RM10STheXtremesConfig : ConfigNode
{
    public enum CleanseOrder
    {
        [PropertyDisplay("不假定任何顺序")]
        None,
        [PropertyDisplay("治疗 -> 近战 -> 远程")]
        HMR
    }

    [PropertyDisplay("疯狂气流 2：净化顺序")]
    public CleanseOrder IA2CleanseOrder = CleanseOrder.HMR;
}
