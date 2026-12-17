using DnDGen.Api.EncounterGen.Dependencies;
using DnDGen.EncounterGen.Generators;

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
    }
}
