using DnDGen.CharacterGen.Characters;
using DnDGen.EncounterGen.Models;
using DnDGen.TreasureGen;

namespace DnDGen.Api.EncounterGen.Models.Legacy
{
    public class EncounterV1
    {
        public string Description { get; set; } = string.Empty;
        public IEnumerable<EncounterCreatureV1> Creatures { get; set; } = [];
        public IEnumerable<Character> Characters { get; set; } = [];
        public IEnumerable<Treasure> Treasures { get; set; } = [];
        public int TargetEncounterLevel { get; set; }
        public int AverageEncounterLevel { get; set; }
        public int ActualEncounterLevel { get; set; }
        public string AverageDifficulty { get; set; } = string.Empty;
        public string ActualDifficulty { get; set; } = string.Empty;

        public static EncounterV1 From(Encounter encounter)
        {
            var creatures = encounter.Creatures.Select(EncounterCreatureV1.From).ToArray();

            return new EncounterV1
            {
                Description = encounter.Description,
                Creatures = creatures,
                Characters = encounter.Characters,
                Treasures = encounter.Treasures,
                TargetEncounterLevel = encounter.TargetEncounterLevel,
                AverageEncounterLevel = encounter.AverageEncounterLevel,
                ActualEncounterLevel = encounter.ActualEncounterLevel,
                AverageDifficulty = encounter.AverageDifficulty,
                ActualDifficulty = encounter.ActualDifficulty,
            };
        }
    }
}
