namespace Code.Gameplay.Features.CharecterStats.Indexing
{
    public struct StatKey
    {
        public readonly int TargetId;
        public readonly Stats Stat;

        public StatKey(int targetId, Stats stat)
        {
            TargetId = targetId;
            Stat = stat;
        }
    }
}