using DnDGen.Api.DungeonGen.Models.Legacy;
using DnDGen.DungeonGen.Models;
using DnDGen.EncounterGen.Models;

namespace DnDGen.Api.DungeonGen.Tests.Unit.Models.Legacy
{
    public class ContentsV1Tests
    {
        [Test]
        public void From_Contents_CopiesTheContents()
        {
            var contents = new Contents
            {
                Pool = new Pool { MagicPower = "Talking pool" },
                Treasures = [new DungeonTreasure { Container = "chest" }],
                Traps = [new Trap { Name = "Pit" }],
                Encounters =
                [
                    new Encounter { Creatures = [new EncounterCreature { Name = "Goblin", Description = "Chieftain", Quantity = 4, ChallengeRating = ChallengeRatingConstants.OneThird }] },
                    new Encounter { Creatures = [new EncounterCreature { Name = "Orc", Quantity = 2, ChallengeRating = ChallengeRatingConstants.OneHalf }] },
                ],
                Miscellaneous = ["Stream bisects the passage"],
            };

            var v1 = ContentsV1.From(contents);
            Assert.That(v1.Pool, Is.Not.Null);
            Assert.That(v1.Pool!.MagicPower, Is.EqualTo("Talking pool"));
            Assert.That(v1.IsEmpty, Is.False);
            Assert.That(v1.Treasures, Is.EqualTo(contents.Treasures));
            Assert.That(v1.Traps, Is.EqualTo(contents.Traps));
            Assert.That(v1.Miscellaneous, Is.EqualTo(contents.Miscellaneous));

            var names = v1.Encounters.SelectMany(e => e.Creatures).Select(c => c.Creature.Name);
            Assert.That(names, Is.EqualTo(new[] { "Goblin", "Orc" }));
        }

        [Test]
        public void From_ContentsWithoutPool_HasNoPool()
        {
            var contents = new Contents { Miscellaneous = ["Stream bisects the passage"] };

            var v1 = ContentsV1.From(contents);
            Assert.That(v1.Pool, Is.Null);
            Assert.That(v1.IsEmpty, Is.False);
        }

        [Test]
        public void From_EmptyContents_IsEmpty()
        {
            var contents = new Contents();

            var v1 = ContentsV1.From(contents);
            Assert.That(v1.IsEmpty, Is.True);
            Assert.That(v1.Encounters, Is.Empty);
        }
    }
}
