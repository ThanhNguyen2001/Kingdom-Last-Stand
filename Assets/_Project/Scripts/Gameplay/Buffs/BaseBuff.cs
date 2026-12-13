namespace KingdomLastStand.Gameplay.Buffs
{
    public abstract class BaseBuff : IBuff
    {
        protected float duration;
        protected float remainingTime;

        public abstract BuffType Type
        {
            get;
        }

        public bool IsFinished =>
            remainingTime <= 0f;

        protected BaseBuff(float duration)
        {
            this.duration = duration;
            remainingTime = duration;
        }

        public virtual void Apply()
        {
        }

        public virtual void Tick(float deltaTime)
        {
            remainingTime -= deltaTime;
        }

        public virtual void Remove()
        {
        }
    }
}