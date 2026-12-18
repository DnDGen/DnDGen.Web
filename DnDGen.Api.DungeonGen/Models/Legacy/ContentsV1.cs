using DnDGen.DungeonGen.Models;

namespace DnDGen.Api.DungeonGen.Models.Legacy
{
    public class ContentsV1
    {
        public PoolV1? Pool { get; set; }
        public bool IsEmpty { get; set; }
        public IEnumerable<DungeonTreasure> Treasures { get; set; } = [];
        public IEnumerable<Trap> Traps { get; set; } = [];
        public IEnumerable<EncounterV1> Encounters { get; set; } = [];
        public IEnumerable<string> Miscellaneous { get; set; } = [];

        public static ContentsV1 From(Contents contents)
        {
            var pool = contents.Pool is null ? null : PoolV1.From(contents.Pool);
            var encounters = contents.Encounters.Select(EncounterV1.From).ToArray();

            return new ContentsV1
            {
                Pool = pool,
                IsEmpty = contents.IsEmpty,
                Treasures = contents.Treasures,
                Traps = contents.Traps,
                Encounters = encounters,
                Miscellaneous = contents.Miscellaneous,
            };
        }
    }
}
