namespace KingdomLastStand.Gameplay.Buffs
{
    public class ShockBuff : BaseBuff
    {
        public override BuffType Type =>
            BuffType.Shock;

        public ShockBuff(float duration)
            : base(duration)
        {
        }
    }
}