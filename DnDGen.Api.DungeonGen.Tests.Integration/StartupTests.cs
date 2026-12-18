using DnDGen.Api.DungeonGen.Dependencies;
using DnDGen.DungeonGen.Generators;
using DnDGen.EncounterGen.Generators;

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
    }
}
