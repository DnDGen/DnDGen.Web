using DnDGen.Api.DungeonGen.Dependencies;
using DnDGen.DungeonGen.Generators;
using DnDGen.EncounterGen.Generators;
using DnDGen.DungeonGen.Models;
using DnDGen.EncounterGen.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace DnDGen.Api.DungeonGen.Tests.Integration
{
    public class StartupTests : IoCTests
    {
        [Test]
        public void DependencyFactoryIsInjected()
        {
            var factory = InjectServiceAndAssertDuration<IDependencyFactory>();
            Assert.That(factory, Is.Not.Null.And.InstanceOf<NinjectDependencyFactory>());
        }

        [Test]
        public void EXTERNAL_DungeonGeneratorInjected()
        {
            var generator = InjectDependencyAndAssertDuration<IDungeonGenerator>();
            Assert.That(generator, Is.Not.Null);
        }

        [Test]
        public void EXTERNAL_EncounterValidatorInjected()
        {
            var validator = InjectDependencyAndAssertDuration<IEncounterValidator>();
            Assert.That(validator, Is.Not.Null);
        }

        [Test]
        public void Serializer_WritesEncounterCreaturesInTheV1Shape()
        {
            var area = new Area();
            area.Contents.Encounters = [new Encounter { Creatures = [new EncounterCreature { Name = "Goblin", Description = "Warband", Quantity = 4, ChallengeRating = "1/3" }] }];
            area.Contents.Pool = new Pool { Encounter = new Encounter { Creatures = [new EncounterCreature { Name = "Crocodile", Quantity = 1, ChallengeRating = "2" }] } };

            var serializer = GetService<IOptions<WorkerOptions>>()!.Value.Serializer!;
            var json = JArray.Parse(serializer.Serialize(new[] { area }).ToString());

            var expectedRoom = JArray.Parse("[{\"creature\":{\"name\":\"Goblin\",\"description\":\"Warband\"},\"quantity\":4,\"challengeRating\":\"1/3\"}]");
            var expectedPool = JArray.Parse("[{\"creature\":{\"name\":\"Crocodile\",\"description\":\"\"},\"quantity\":1,\"challengeRating\":\"2\"}]");
            Assert.That(JToken.DeepEquals(json[0]!["contents"]!["encounters"]![0]!["creatures"], expectedRoom), Is.True, json.ToString());
            Assert.That(JToken.DeepEquals(json[0]!["contents"]!["pool"]!["encounter"]!["creatures"], expectedPool), Is.True, json.ToString());
        }
    }
}
