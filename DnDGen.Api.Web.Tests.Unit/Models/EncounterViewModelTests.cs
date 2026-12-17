using DnDGen.Api.Web.Models;
using DnDGen.EncounterGen.Models;

namespace DnDGen.Api.Web.Tests.Unit.Models
{
    [TestFixture]
    public class EncounterViewModelTests
    {
        private EncounterViewModel model;

        [SetUp]
        public void Setup()
        {
            model = new EncounterViewModel();
        }

        [Test]
        public void Environments_NewModel_ContainsEveryEnvironment()
        {
            Assert.That(model.Environments, Is.EquivalentTo(new[]
            {
                EnvironmentConstants.Aquatic,
                EnvironmentConstants.Civilized,
                EnvironmentConstants.Desert,
                EnvironmentConstants.Forest,
                EnvironmentConstants.Hills,
                EnvironmentConstants.Marsh,
                EnvironmentConstants.Mountain,
                EnvironmentConstants.Plains,
                EnvironmentConstants.Underground,
            }));
        }

        [Test]
        public void Temperatures_NewModel_ContainsEveryTemperature()
        {
            Assert.That(model.Temperatures, Is.EquivalentTo(new[]
            {
                EnvironmentConstants.Temperatures.Cold,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Temperatures.Warm,
            }));
        }

        [Test]
        public void TimesOfDay_NewModel_ContainsEveryTimeOfDay()
        {
            Assert.That(model.TimesOfDay, Is.EquivalentTo(new[]
            {
                EnvironmentConstants.TimesOfDay.Day,
                EnvironmentConstants.TimesOfDay.Night,
            }));
        }

        [Test]
        public void CreatureTypes_NewModel_ContainsEveryCreatureType()
        {
            Assert.That(model.CreatureTypes, Is.EquivalentTo(new[]
            {
                EncounterCreatureConstants.Types.Aberration,
                EncounterCreatureConstants.Types.Animal,
                EncounterCreatureConstants.Types.Construct,
                EncounterCreatureConstants.Types.Dragon,
                EncounterCreatureConstants.Types.Elemental,
                EncounterCreatureConstants.Types.Fey,
                EncounterCreatureConstants.Types.Giant,
                EncounterCreatureConstants.Types.Humanoid,
                EncounterCreatureConstants.Types.MagicalBeast,
                EncounterCreatureConstants.Types.MonstrousHumanoid,
                EncounterCreatureConstants.Types.Ooze,
                EncounterCreatureConstants.Types.Outsider,
                EncounterCreatureConstants.Types.Plant,
                EncounterCreatureConstants.Types.Undead,
                EncounterCreatureConstants.Types.Vermin,
            }));
        }

        [Test]
        public void Defaults_NewModel_AreTheDefaultSpecifications()
        {
            Assert.That(model.Defaults, Is.Not.Null);
            Assert.That(model.Defaults.Temperature, Is.EqualTo(EnvironmentConstants.Temperatures.Temperate));
            Assert.That(model.Defaults.Environment, Is.EqualTo(EnvironmentConstants.Plains));
            Assert.That(model.Defaults.TimeOfDay, Is.EqualTo(EnvironmentConstants.TimesOfDay.Day));
            Assert.That(model.Defaults.Level, Is.EqualTo(1));
            Assert.That(model.Defaults.AllowAquatic, Is.False);
            Assert.That(model.Defaults.AllowUnderground, Is.False);
            Assert.That(model.Defaults.CreatureTypeFilters, Is.Empty);
        }
    }
}
