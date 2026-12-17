using DnDGen.Api.EncounterGen.Models.Legacy;
using DnDGen.EncounterGen.Models;

namespace DnDGen.Api.EncounterGen.Tests.Unit.Models.Legacy
{
    public class EncounterCreatureV1Tests
    {
        [Test]
        public void From_EncounterCreature_NestsNameAndDescriptionInCreature()
        {
            var encounterCreature = new EncounterCreature
            {
                Name = "Goblin",
                Description = "Chieftain",
                Quantity = 4,
                ChallengeRating = ChallengeRatingConstants.OneThird,
            };

            var v1 = EncounterCreatureV1.From(encounterCreature);
            Assert.That(v1.Creature.Name, Is.EqualTo("Goblin"));
            Assert.That(v1.Creature.Description, Is.EqualTo("Chieftain"));
            Assert.That(v1.Creature.SubCreature, Is.Null);
            Assert.That(v1.Quantity, Is.EqualTo(4));
            Assert.That(v1.ChallengeRating, Is.EqualTo(ChallengeRatingConstants.OneThird));
        }
    }
}
