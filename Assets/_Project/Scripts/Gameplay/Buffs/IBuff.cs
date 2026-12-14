namespace KingdomLastStand.Gameplay.Buffs
{
    public interface IBuff
    {
        BuffType Type { get; }

        bool IsFinished { get; }

        float SpeedMultiplier { get; }

        void Apply();

        void Tick(float deltaTime);

        void Remove();
    }
}