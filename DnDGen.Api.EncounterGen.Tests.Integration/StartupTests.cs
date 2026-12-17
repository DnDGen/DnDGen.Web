using DnDGen.Api.EncounterGen.Dependencies;
using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DnDGen.Api.EncounterGen.Tests.Integration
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
        public void EXTERNAL_EncounterGenerator_Resolves_AnInstance()
        {
            var generator = InjectDependencyAndAssertDuration<IEncounterGenerator>();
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
            var encounter = new Encounter
            {
                Creatures = [new EncounterCreature { Name = "Goblin", Description = "Warband", Quantity = 4, ChallengeRating = "1/3" }]
            };

            var serializer = GetService<IOptions<WorkerOptions>>()!.Value.Serializer!;
            var serialized = serializer.Serialize(encounter);
            var json = JObject.Parse(serialized.ToString());

            var creatures = json["creatures"]!.ToString(Formatting.None);
            Assert.That(creatures, Is.EqualTo("[{\"creature\":{\"name\":\"Goblin\",\"description\":\"Warband\"},\"quantity\":4,\"challengeRating\":\"1/3\"}]"));
        }
    }
}
