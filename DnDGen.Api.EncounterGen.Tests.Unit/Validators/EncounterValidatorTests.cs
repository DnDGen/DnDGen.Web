using DnDGen.Api.EncounterGen.Validators;
using DnDGen.Api.Tests.Unit.Helpers;
using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using System.Collections.Specialized;

namespace DnDGen.Api.EncounterGen.Tests.Unit.Validators
{
    internal class EncounterValidatorTests
    {
        private RequestHelper requestHelper;

        [SetUp]
        public void Setup()
        {
            requestHelper = new RequestHelper();
        }

        [Test]
        public void GetSpecifications_ReturnsEncounterSpec()
        {
            var request = requestHelper.BuildRequest();
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                1);

            Assert.That(spec.Temperature, Is.EqualTo(EnvironmentConstants.Temperatures.Temperate));
            Assert.That(spec.Environment, Is.EqualTo(EnvironmentConstants.Plains));
            Assert.That(spec.TimeOfDay, Is.EqualTo(EnvironmentConstants.TimesOfDay.Day));
            Assert.That(spec.Level, Is.EqualTo(1));
            Assert.That(spec.AllowAquatic, Is.False);
            Assert.That(spec.AllowUnderground, Is.False);
            Assert.That(spec.CreatureTypeFilters, Is.Not.Null.And.Empty);
            Assert.That(spec.CreatureTypeFilters.Any(), Is.False);
            Assert.That(spec.Summary, Is.EqualTo("Level 1 Temperate Plains Day"));
        }

        [TestCase(EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.Temperatures.Cold)]
        [TestCase("cold", EnvironmentConstants.Temperatures.Cold)]
        [TestCase("COLD", EnvironmentConstants.Temperatures.Cold)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Temperatures.Temperate)]
        [TestCase("temperate", EnvironmentConstants.Temperatures.Temperate)]
        [TestCase("TEMPERATE", EnvironmentConstants.Temperatures.Temperate)]
        [TestCase(EnvironmentConstants.Temperatures.Warm, EnvironmentConstants.Temperatures.Warm)]
        [TestCase("warm", EnvironmentConstants.Temperatures.Warm)]
        [TestCase("WARM", EnvironmentConstants.Temperatures.Warm)]
        [TestCase("", "")]
        [TestCase("invalid", "")]
        public void GetSpecifications_ReturnsEncounterSpec_Temperature(string input, string expected)
        {
            var request = requestHelper.BuildRequest();
            var spec = EncounterValidator.GetSpecifications(
                request,
                input,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                1);

            Assert.That(spec.Temperature, Is.EqualTo(expected));
            Assert.That(spec.Summary, Is.EqualTo($"Level 1 {expected} Plains Day"));
        }

        [TestCase(EnvironmentConstants.Aquatic, EnvironmentConstants.Aquatic)]
        [TestCase("aquatic", EnvironmentConstants.Aquatic)]
        [TestCase("AQUATIC", EnvironmentConstants.Aquatic)]
        [TestCase(EnvironmentConstants.Civilized, EnvironmentConstants.Civilized)]
        [TestCase("civilized", EnvironmentConstants.Civilized)]
        [TestCase("CIVILIZED", EnvironmentConstants.Civilized)]
        [TestCase(EnvironmentConstants.Desert, EnvironmentConstants.Desert)]
        [TestCase("desert", EnvironmentConstants.Desert)]
        [TestCase("DESERT", EnvironmentConstants.Desert)]
        [TestCase(EnvironmentConstants.Hills, EnvironmentConstants.Hills)]
        [TestCase("hills", EnvironmentConstants.Hills)]
        [TestCase("HILLS", EnvironmentConstants.Hills)]
        [TestCase(EnvironmentConstants.Marsh, EnvironmentConstants.Marsh)]
        [TestCase("marsh", EnvironmentConstants.Marsh)]
        [TestCase("MARSH", EnvironmentConstants.Marsh)]
        [TestCase(EnvironmentConstants.Mountain, EnvironmentConstants.Mountain)]
        [TestCase("mountain", EnvironmentConstants.Mountain)]
        [TestCase("MOUNTAIN", EnvironmentConstants.Mountain)]
        [TestCase(EnvironmentConstants.Plains, EnvironmentConstants.Plains)]
        [TestCase("plains", EnvironmentConstants.Plains)]
        [TestCase("PLAINS", EnvironmentConstants.Plains)]
        [TestCase(EnvironmentConstants.Underground, EnvironmentConstants.Underground)]
        [TestCase("underground", EnvironmentConstants.Underground)]
        [TestCase("UNDERGROUND", EnvironmentConstants.Underground)]
        [TestCase("", "")]
        [TestCase("invalid", "")]
        public void GetSpecifications_ReturnsEncounterSpec_Environment(string input, string expected)
        {
            var request = requestHelper.BuildRequest();
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                input,
                EnvironmentConstants.TimesOfDay.Day,
                1);

            Assert.That(spec.Environment, Is.EqualTo(expected));
            Assert.That(spec.Summary, Is.EqualTo($"Level 1 Temperate {expected} Day"));
        }

        [TestCase(EnvironmentConstants.TimesOfDay.Day, EnvironmentConstants.TimesOfDay.Day)]
        [TestCase("day", EnvironmentConstants.TimesOfDay.Day)]
        [TestCase("DAY", EnvironmentConstants.TimesOfDay.Day)]
        [TestCase(EnvironmentConstants.TimesOfDay.Night, EnvironmentConstants.TimesOfDay.Night)]
        [TestCase("night", EnvironmentConstants.TimesOfDay.Night)]
        [TestCase("NIGHT", EnvironmentConstants.TimesOfDay.Night)]
        [TestCase("", "")]
        [TestCase("invalid", "")]
        public void GetSpecifications_ReturnsEncounterSpec_TimeOfDay(string input, string expected)
        {
            var request = requestHelper.BuildRequest();
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                input,
                1);

            Assert.That(spec.TimeOfDay, Is.EqualTo(expected));
            Assert.That(spec.Summary, Is.EqualTo($"Level 1 Temperate Plains {expected}"));
        }

        [TestCase(-2)]
        [TestCase(-1)]
        [TestCase(0)]
        [TestCase(EncounterSpecifications.MinimumLevel)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        [TestCase(5)]
        [TestCase(6)]
        [TestCase(7)]
        [TestCase(8)]
        [TestCase(9)]
        [TestCase(10)]
        [TestCase(11)]
        [TestCase(12)]
        [TestCase(13)]
        [TestCase(14)]
        [TestCase(15)]
        [TestCase(16)]
        [TestCase(17)]
        [TestCase(18)]
        [TestCase(19)]
        [TestCase(20)]
        [TestCase(21)]
        [TestCase(22)]
        [TestCase(23)]
        [TestCase(24)]
        [TestCase(25)]
        [TestCase(26)]
        [TestCase(27)]
        [TestCase(28)]
        [TestCase(29)]
        [TestCase(EncounterSpecifications.MaximumLevel + 1)]
        public void GetSpecifications_ReturnsEncounterSpec_TimeOfDay(int input)
        {
            var request = requestHelper.BuildRequest();
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                input);

            Assert.That(spec.Level, Is.EqualTo(input));
            Assert.That(spec.Summary, Is.EqualTo($"Level {input} Temperate Plains Day"));
        }

        [Test]
        public void GetSpecifications_ReturnsEncounterSpec_AllowAquatic_Default()
        {
            var request = requestHelper.BuildRequest();
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                1);

            Assert.That(spec.AllowAquatic, Is.False);
            Assert.That(spec.Summary, Is.EqualTo("Level 1 Temperate Plains Day"));
        }

        [Test]
        public void GetSpecifications_ReturnsEncounterSpec_AllowAquatic()
        {
            var query = new NameValueCollection
            {
                { "allowAquatic", bool.TrueString }
            };
            var request = requestHelper.BuildRequest(query);
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                1);

            Assert.That(spec.AllowAquatic, Is.True);
            Assert.That(spec.Summary, Is.EqualTo("Level 1 Temperate Plains Day, allowing aquatic"));
        }

        [Test]
        public void GetSpecifications_ReturnsEncounterSpec_DoNotAllowAquatic()
        {
            var query = new NameValueCollection
            {
                { "allowAquatic", bool.FalseString }
            };
            var request = requestHelper.BuildRequest(query);
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                1);

            Assert.That(spec.AllowAquatic, Is.False);
            Assert.That(spec.Summary, Is.EqualTo("Level 1 Temperate Plains Day"));
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public void GetSpecifications_ReturnsInvalidEncounterSpec_AllowAquatic(string allowAquatic)
        {
            var query = new NameValueCollection
            {
                { "allowAquatic", allowAquatic }
            };
            var request = requestHelper.BuildRequest(query);
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                1);

            Assert.That(spec.AllowAquatic, Is.False);
            Assert.That(spec.Summary, Is.EqualTo("Level 1 Temperate Plains Day"));
        }

        [Test]
        public void GetSpecifications_ReturnsEncounterSpec_AllowUnderground_Default()
        {
            var request = requestHelper.BuildRequest();
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                1);

            Assert.That(spec.AllowUnderground, Is.False);
            Assert.That(spec.Summary, Is.EqualTo("Level 1 Temperate Plains Day"));
        }

        [Test]
        public void GetSpecifications_ReturnsEncounterSpec_AllowUnderground()
        {
            var query = new NameValueCollection
            {
                { "allowUnderground", bool.TrueString }
            };
            var request = requestHelper.BuildRequest(query);
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                1);

            Assert.That(spec.AllowUnderground, Is.EqualTo(true));
            Assert.That(spec.Summary, Is.EqualTo("Level 1 Temperate Plains Day, allowing underground"));
        }

        [Test]
        public void GetSpecifications_ReturnsEncounterSpec_DoNotAllowUnderground()
        {
            var query = new NameValueCollection
            {
                { "allowUnderground", bool.FalseString }
            };
            var request = requestHelper.BuildRequest(query);
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                1);

            Assert.That(spec.AllowUnderground, Is.EqualTo(false));
            Assert.That(spec.Summary, Is.EqualTo("Level 1 Temperate Plains Day"));
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public void GetSpecifications_ReturnsInvalidEncounterSpec_AllowUnderground(string allowUnderground)
        {
            var query = new NameValueCollection
            {
                { "allowUnderground", allowUnderground }
            };
            var request = requestHelper.BuildRequest(query);
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                1);

            Assert.That(spec.AllowUnderground, Is.EqualTo(false));
            Assert.That(spec.Summary, Is.EqualTo("Level 1 Temperate Plains Day"));
        }

        [TestCase(EncounterCreatureConstants.Types.Aberration, EncounterCreatureConstants.Types.Aberration)]
        [TestCase("aberration", EncounterCreatureConstants.Types.Aberration)]
        [TestCase("ABERRATION", EncounterCreatureConstants.Types.Aberration)]
        [TestCase(EncounterCreatureConstants.Types.Animal, EncounterCreatureConstants.Types.Animal)]
        [TestCase("animal", EncounterCreatureConstants.Types.Animal)]
        [TestCase("ANIMAL", EncounterCreatureConstants.Types.Animal)]
        [TestCase(EncounterCreatureConstants.Types.Construct, EncounterCreatureConstants.Types.Construct)]
        [TestCase("construct", EncounterCreatureConstants.Types.Construct)]
        [TestCase("CONSTRUCT", EncounterCreatureConstants.Types.Construct)]
        [TestCase(EncounterCreatureConstants.Types.Dragon, EncounterCreatureConstants.Types.Dragon)]
        [TestCase("dragon", EncounterCreatureConstants.Types.Dragon)]
        [TestCase("DRAGON", EncounterCreatureConstants.Types.Dragon)]
        [TestCase(EncounterCreatureConstants.Types.Elemental, EncounterCreatureConstants.Types.Elemental)]
        [TestCase("elemental", EncounterCreatureConstants.Types.Elemental)]
        [TestCase("ELEMENTAL", EncounterCreatureConstants.Types.Elemental)]
        [TestCase(EncounterCreatureConstants.Types.Fey, EncounterCreatureConstants.Types.Fey)]
        [TestCase("fey", EncounterCreatureConstants.Types.Fey)]
        [TestCase("FEY", EncounterCreatureConstants.Types.Fey)]
        [TestCase(EncounterCreatureConstants.Types.Giant, EncounterCreatureConstants.Types.Giant)]
        [TestCase("giant", EncounterCreatureConstants.Types.Giant)]
        [TestCase("GIANT", EncounterCreatureConstants.Types.Giant)]
        [TestCase(EncounterCreatureConstants.Types.Humanoid, EncounterCreatureConstants.Types.Humanoid)]
        [TestCase("humanoid", EncounterCreatureConstants.Types.Humanoid)]
        [TestCase("HUMANOID", EncounterCreatureConstants.Types.Humanoid)]
        [TestCase(EncounterCreatureConstants.Types.MagicalBeast, EncounterCreatureConstants.Types.MagicalBeast)]
        [TestCase("magical beast", EncounterCreatureConstants.Types.MagicalBeast)]
        [TestCase("MAGICAL BEAST", EncounterCreatureConstants.Types.MagicalBeast)]
        [TestCase(EncounterCreatureConstants.Types.MonstrousHumanoid, EncounterCreatureConstants.Types.MonstrousHumanoid)]
        [TestCase("monstrous humanoid", EncounterCreatureConstants.Types.MonstrousHumanoid)]
        [TestCase("MONSTROUS HUMANOID", EncounterCreatureConstants.Types.MonstrousHumanoid)]
        [TestCase(EncounterCreatureConstants.Types.Ooze, EncounterCreatureConstants.Types.Ooze)]
        [TestCase("ooze", EncounterCreatureConstants.Types.Ooze)]
        [TestCase("OOZE", EncounterCreatureConstants.Types.Ooze)]
        [TestCase(EncounterCreatureConstants.Types.Outsider, EncounterCreatureConstants.Types.Outsider)]
        [TestCase("outsider", EncounterCreatureConstants.Types.Outsider)]
        [TestCase("OUTSIDER", EncounterCreatureConstants.Types.Outsider)]
        [TestCase(EncounterCreatureConstants.Types.Plant, EncounterCreatureConstants.Types.Plant)]
        [TestCase("plant", EncounterCreatureConstants.Types.Plant)]
        [TestCase("PLANT", EncounterCreatureConstants.Types.Plant)]
        [TestCase(EncounterCreatureConstants.Types.Undead, EncounterCreatureConstants.Types.Undead)]
        [TestCase("undead", EncounterCreatureConstants.Types.Undead)]
        [TestCase("UNDEAD", EncounterCreatureConstants.Types.Undead)]
        [TestCase(EncounterCreatureConstants.Types.Vermin, EncounterCreatureConstants.Types.Vermin)]
        [TestCase("vermin", EncounterCreatureConstants.Types.Vermin)]
        [TestCase("VERMIN", EncounterCreatureConstants.Types.Vermin)]
        public void GetSpecifications_ReturnsEncounterSpec_CreatureTypeFilter_Valid(string input, string expected)
        {
            var query = new NameValueCollection
            {
                { "creatureTypeFilters", input }
            };
            var request = requestHelper.BuildRequest(query);
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                1);

            Assert.That(spec.CreatureTypeFilters, Is.EquivalentTo(new[] { expected }));
            Assert.That(spec.Summary, Is.EqualTo($"Level 1 Temperate Plains Day, allowing [{expected}]"));
        }

        [TestCase("")]
        [TestCase("invalid")]
        public void GetSpecifications_ReturnsEncounterSpec_CreatureTypeFilter_Invalid(string input)
        {
            var query = new NameValueCollection
            {
                { "creatureTypeFilters", input }
            };
            var request = requestHelper.BuildRequest(query);
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                1);

            Assert.That(spec.CreatureTypeFilters, Is.Not.Null.And.Empty);
            Assert.That(spec.Summary, Is.EqualTo("Level 1 Temperate Plains Day"));
        }

        [Test]
        public void GetSpecifications_ReturnsEncounterSpec_MultipleCreatureTypeFilters()
        {
            var query = new NameValueCollection
            {
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Undead },
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Ooze },
            };
            var request = requestHelper.BuildRequest(query);
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                1);

            Assert.That(spec.CreatureTypeFilters, Is.EquivalentTo(new[] { EncounterCreatureConstants.Types.Undead, EncounterCreatureConstants.Types.Ooze }));
            Assert.That(spec.Summary, Is.EqualTo("Level 1 Temperate Plains Day, allowing [Ooze, Undead]"));
        }
    }
}
