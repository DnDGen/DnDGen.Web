using DnDGen.Api.DungeonGen.Models.Legacy;
using DnDGen.DungeonGen.Models;
using DnDGen.EncounterGen.Models;

namespace DnDGen.Api.DungeonGen.Tests.Unit.Models.Legacy
{
    public class AreaV1Tests
    {
        [Test]
        public void From_Area_CopiesTheArea()
        {
            var area = new Area
            {
                Descriptions = ["Damp", "Dark"],
                Length = 30,
                Width = 20,
                Type = AreaTypeConstants.Room,
            };
            area.Contents.Encounters = [new Encounter { Creatures = [new EncounterCreature { Name = "Goblin", Quantity = 4, ChallengeRating = ChallengeRatingConstants.OneThird }] }];

            var v1 = AreaV1.From(area);
            Assert.That(v1.Descriptions, Is.EqualTo(area.Descriptions));
            Assert.That(v1.Length, Is.EqualTo(30));
            Assert.That(v1.Width, Is.EqualTo(20));
            Assert.That(v1.Type, Is.EqualTo(AreaTypeConstants.Room));

            var creature = v1.Contents.Encounters.Single().Creatures.Single();
            Assert.That(creature.Creature.Name, Is.EqualTo("Goblin"));
        }
    }
}
