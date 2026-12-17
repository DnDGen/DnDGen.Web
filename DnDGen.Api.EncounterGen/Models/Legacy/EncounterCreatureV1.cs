using DnDGen.EncounterGen.Models;

namespace DnDGen.Api.EncounterGen.Models.Legacy
{
    public class EncounterCreatureV1
    {
        public CreatureV1 Creature { get; set; } = new();
        public int Quantity { get; set; }
        public string ChallengeRating { get; set; } = string.Empty;

        public static EncounterCreatureV1 From(EncounterCreature encounterCreature)
        {
            var creature = new CreatureV1
            {
                Name = encounterCreature.Name,
                Description = encounterCreature.Description,
            };

            return new EncounterCreatureV1
            {
                Creature = creature,
                Quantity = encounterCreature.Quantity,
                ChallengeRating = encounterCreature.ChallengeRating,
            };
        }
    }
}
