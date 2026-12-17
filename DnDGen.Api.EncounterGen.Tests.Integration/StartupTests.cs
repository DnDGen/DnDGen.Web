using DnDGen.Api.EncounterGen.Dependencies;
using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace DnDGen.Api.EncounterGen.Tests.Integration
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
        public void EXTERNAL_EncounterGeneratorInjected()
        {
            var generator = InjectDependencyAndAssertDuration<IEncounterGenerator>();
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
            var encounter = new Encounter
            {
                Creatures = [new EncounterCreature { Name = "Goblin", Description = "Warband", Quantity = 4, ChallengeRating = "1/3" }]
            };

            var serializer = GetService<IOptions<WorkerOptions>>()!.Value.Serializer!;
            var json = JObject.Parse(serializer.Serialize(encounter).ToString());

            var expected = JArray.Parse("[{\"creature\":{\"name\":\"Goblin\",\"description\":\"Warband\"},\"quantity\":4,\"challengeRating\":\"1/3\"}]");
            Assert.That(JToken.DeepEquals(json["creatures"], expected), Is.True, json.ToString());
        }
    }
}
