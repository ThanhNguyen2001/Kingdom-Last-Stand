namespace KingdomLastStand.Gameplay.Buffs
{
    public interface IBuff
    {
        BuffType Type { get; }

        bool IsFinished { get; }

        void Apply();

        void Tick(float deltaTime);

        void Remove();
    }
}