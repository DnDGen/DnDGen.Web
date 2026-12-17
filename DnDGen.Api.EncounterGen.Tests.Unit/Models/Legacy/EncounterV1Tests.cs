using DnDGen.Api.EncounterGen.Models.Legacy;
using DnDGen.CharacterGen.Characters;
using DnDGen.EncounterGen.Models;
using DnDGen.TreasureGen;

namespace DnDGen.Api.EncounterGen.Tests.Unit.Models.Legacy
{
    public class EncounterV1Tests
    {
        [Test]
        public void From_Encounter_CopiesTheEncounter()
        {
            var encounter = new Encounter
            {
                Description = "My encounter description",
                Characters = [new Character(), new Character()],
                Treasures = [new Treasure()],
                TargetEncounterLevel = 9,
                AverageEncounterLevel = 2,
                ActualEncounterLevel = 6,
            };

            var v1 = EncounterV1.From(encounter);
            Assert.That(v1.Description, Is.EqualTo("My encounter description"));
            Assert.That(v1.Characters, Is.EqualTo(encounter.Characters));
            Assert.That(v1.Treasures, Is.EqualTo(encounter.Treasures));
            Assert.That(v1.TargetEncounterLevel, Is.EqualTo(9));
            Assert.That(v1.AverageEncounterLevel, Is.EqualTo(2));
            Assert.That(v1.ActualEncounterLevel, Is.EqualTo(6));
            Assert.That(v1.AverageDifficulty, Is.EqualTo(encounter.AverageDifficulty).And.Not.Empty);
            Assert.That(v1.ActualDifficulty, Is.EqualTo(encounter.ActualDifficulty).And.Not.Empty);
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        public void From_Creatures_MapsEachCreature(int count)
        {
            var creatures = Enumerable.Range(1, count)
                .Select(i => new EncounterCreature { Name = $"Creature {i}", Description = $"Description {i}", Quantity = i, ChallengeRating = $"{i * 2}" })
                .ToArray();
            var encounter = new Encounter { Creatures = creatures };

            var v1 = EncounterV1.From(encounter);
            var names = v1.Creatures.Select(c => c.Creature.Name);
            var descriptions = v1.Creatures.Select(c => c.Creature.Description);
            var quantities = v1.Creatures.Select(c => c.Quantity);
            var challengeRatings = v1.Creatures.Select(c => c.ChallengeRating);
            Assert.That(names, Is.EqualTo(creatures.Select(c => c.Name)));
            Assert.That(descriptions, Is.EqualTo(creatures.Select(c => c.Description)));
            Assert.That(quantities, Is.EqualTo(creatures.Select(c => c.Quantity)));
            Assert.That(challengeRatings, Is.EqualTo(creatures.Select(c => c.ChallengeRating)));
        }
    }
}
