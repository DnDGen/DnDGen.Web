using DnDGen.DungeonGen.Models;

namespace DnDGen.Api.DungeonGen.Models.Legacy
{
    public class PoolV1
    {
        public DungeonTreasure? Treasure { get; set; }
        public EncounterV1? Encounter { get; set; }
        public string MagicPower { get; set; } = string.Empty;

        public static PoolV1 From(Pool pool)
        {
            var encounter = pool.Encounter is null ? null : EncounterV1.From(pool.Encounter);

            return new PoolV1
            {
                Treasure = pool.Treasure,
                Encounter = encounter,
                MagicPower = pool.MagicPower,
            };
        }
    }
}
