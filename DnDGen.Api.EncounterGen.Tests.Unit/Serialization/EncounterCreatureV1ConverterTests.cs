using DnDGen.Api.EncounterGen.Serialization;
using DnDGen.EncounterGen.Models;
using Newtonsoft.Json;

namespace DnDGen.Api.EncounterGen.Tests.Unit.Serialization
{
    public class EncounterCreatureV1ConverterTests
    {
        [Test]
        public void WriteJson_EncounterCreature_WritesTheV1Shape()
        {
            var creature = new EncounterCreature
            {
                Name = "Aboleth",
                Description = "Brood",
                Quantity = 3,
                ChallengeRating = "7",
            };

            var json = JsonConvert.SerializeObject(creature, new EncounterCreatureV1Converter());
            Assert.That(json, Is.EqualTo("{\"creature\":{\"name\":\"Aboleth\",\"description\":\"Brood\"},\"quantity\":3,\"challengeRating\":\"7\"}"));
        }

        [Test]
        public void WriteJson_SeveralEncounterCreatures_WritesEachInTheV1Shape()
        {
            var encounter = new Encounter
            {
                Creatures =
                [
                    new EncounterCreature { Name = "Goblin", Description = string.Empty, Quantity = 4, ChallengeRating = "1/3" },
                    new EncounterCreature { Name = "Worg", Description = "Mount", Quantity = 1, ChallengeRating = "2" },
                ]
            };

            var json = JsonConvert.SerializeObject(encounter.Creatures, new EncounterCreatureV1Converter());
            Assert.That(json, Is.EqualTo("["
                + "{\"creature\":{\"name\":\"Goblin\",\"description\":\"\"},\"quantity\":4,\"challengeRating\":\"1/3\"},"
                + "{\"creature\":{\"name\":\"Worg\",\"description\":\"Mount\"},\"quantity\":1,\"challengeRating\":\"2\"}"
                + "]"));
        }
    }
}
