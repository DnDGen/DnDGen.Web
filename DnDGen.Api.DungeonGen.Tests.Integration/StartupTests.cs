using DnDGen.Api.DungeonGen.Dependencies;
using DnDGen.DungeonGen.Generators;
using DnDGen.EncounterGen.Generators;
using DnDGen.DungeonGen.Models;
using DnDGen.EncounterGen.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DnDGen.Api.DungeonGen.Tests.Integration
{
    public class StartupTests : IoCTests
    {
        [Test]
        public void DependencyFactory_Resolves_AsNinjectDependencyFactory()
        {
            var factory = InjectServiceAndAssertDuration<IDependencyFactory>();
            Assert.That(factory, Is.Not.Null.And.InstanceOf<NinjectDependencyFactory>());
        }

        [Test]
        public void EXTERNAL_DungeonGenerator_Resolves_AnInstance()
        {
            var generator = InjectDependencyAndAssertDuration<IDungeonGenerator>();
            Assert.That(generator, Is.Not.Null);
        }

        [Test]
        public void EXTERNAL_EncounterValidator_Resolves_AnInstance()
        {
            var validator = InjectDependencyAndAssertDuration<IEncounterValidator>();
            Assert.That(validator, Is.Not.Null);
        }

        [Test]
        public void Serializer_EncounterCreature_WritesTheV1Shape()
        {
            var area = new Area();
            area.Contents.Encounters = [new Encounter { Creatures = [new EncounterCreature { Name = "Goblin", Description = "Warband", Quantity = 4, ChallengeRating = "1/3" }] }];
            area.Contents.Pool = new Pool { Encounter = new Encounter { Creatures = [new EncounterCreature { Name = "Crocodile", Quantity = 1, ChallengeRating = "2" }] } };

            var serializer = GetService<IOptions<WorkerOptions>>()!.Value.Serializer!;
            var serialized = serializer.Serialize(new[] { area });
            var json = JArray.Parse(serialized.ToString());

            var roomCreatures = json[0]!["contents"]!["encounters"]![0]!["creatures"]!.ToString(Formatting.None);
            var poolCreatures = json[0]!["contents"]!["pool"]!["encounter"]!["creatures"]!.ToString(Formatting.None);
            Assert.That(roomCreatures, Is.EqualTo("[{\"creature\":{\"name\":\"Goblin\",\"description\":\"Warband\"},\"quantity\":4,\"challengeRating\":\"1/3\"}]"));
            Assert.That(poolCreatures, Is.EqualTo("[{\"creature\":{\"name\":\"Crocodile\",\"description\":\"\"},\"quantity\":1,\"challengeRating\":\"2\"}]"));
        }
    }
}
