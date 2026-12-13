namespace KingdomLastStand.Gameplay.Buffs
{
    public class FreezeBuff : BaseBuff
    {
        public override BuffType Type =>
            BuffType.Freeze;

        public FreezeBuff(float duration)
            : base(duration)
        {
        }
    }
}