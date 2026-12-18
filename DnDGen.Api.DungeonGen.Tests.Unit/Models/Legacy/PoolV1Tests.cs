using DnDGen.Api.DungeonGen.Models.Legacy;
using DnDGen.DungeonGen.Models;
using DnDGen.EncounterGen.Models;

namespace DnDGen.Api.DungeonGen.Tests.Unit.Models.Legacy
{
    public class PoolV1Tests
    {
        [Test]
        public void From_PoolWithEncounter_MapsTheEncounter()
        {
            var pool = new Pool
            {
                Treasure = new DungeonTreasure { Container = "chest" },
                Encounter = new Encounter
                {
                    Description = "Lurking",
                    Creatures = [new EncounterCreature { Name = "Crocodile", Quantity = 1, ChallengeRating = ChallengeRatingConstants.Two }],
                },
                MagicPower = "Talking pool",
            };

            var v1 = PoolV1.From(pool);
            Assert.That(v1.Treasure, Is.SameAs(pool.Treasure));
            Assert.That(v1.MagicPower, Is.EqualTo("Talking pool"));
            Assert.That(v1.Encounter, Is.Not.Null);
            Assert.That(v1.Encounter!.Description, Is.EqualTo("Lurking"));

            var creature = v1.Encounter.Creatures.Single();
            Assert.That(creature.Creature.Name, Is.EqualTo("Crocodile"));
            Assert.That(creature.Quantity, Is.EqualTo(1));
            Assert.That(creature.ChallengeRating, Is.EqualTo(ChallengeRatingConstants.Two));
        }

        [Test]
        public void From_PoolWithoutEncounter_HasNoEncounter()
        {
            var pool = new Pool { MagicPower = "Talking pool" };

            var v1 = PoolV1.From(pool);
            Assert.That(v1.Encounter, Is.Null);
            Assert.That(v1.MagicPower, Is.EqualTo("Talking pool"));
        }
    }
}
