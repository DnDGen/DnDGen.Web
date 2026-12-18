using DnDGen.Api.DungeonGen.Validators;
using DnDGen.Api.Tests.Integration.Helpers;
using DnDGen.EncounterGen.Models;

namespace DnDGen.Api.DungeonGen.Tests.Integration.Validators
{
    internal class EncounterValidatorTests : IntegrationTests
    {
        [Test]
        public void GetSpecifications_NoOptions_ReturnsValidSpecifications()
        {
            var url = GetUrl();
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                1);

            Assert.That(spec.IsValid(), Is.True);
            Assert.That(spec.CreatureTypeFilters, Is.Not.Null.And.Empty);
            Assert.That(spec.CreatureTypeFilters.Any(), Is.False);
            Assert.That(spec.Summary, Is.EqualTo("Level 1 Temperate Plains Day"));
        }

        private string GetUrl(
            int dungeonLevel = 1,
            string temperature = EnvironmentConstants.Temperatures.Temperate,
            string environment = EnvironmentConstants.Plains,
            string timeOfDay = EnvironmentConstants.TimesOfDay.Day,
            int partyLevel = 1,
            string query = "")
        {
            var url = $"https://dungeon.dndgen.com/api/v1/dungeon/level/{dungeonLevel}/gate/{temperature}/{environment}/{timeOfDay}/level/{partyLevel}/generate";
            if (query.Any())
                url += "?" + query;

            return url;
        }

        [Test]
        public void GetSpecifications_NoAllowAquatic_ReturnsValidSpecifications()
        {
            var url = GetUrl();
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                1);

            Assert.That(spec.IsValid(), Is.True);
            Assert.That(spec.AllowAquatic, Is.False);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void GetSpecifications_AllowAquatic_ReturnsValidSpecifications(bool allowAquatic)
        {
            var url = GetUrl(query: $"allowAquatic={allowAquatic}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                1);

            Assert.That(spec.IsValid(), Is.True);
            Assert.That(spec.AllowAquatic, Is.EqualTo(allowAquatic));
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public void GetSpecifications_InvalidAllowAquatic_ReturnsValidSpecifications(string allowAquatic)
        {
            var url = GetUrl(query: $"allowAquatic={allowAquatic}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                1);

            Assert.That(spec.IsValid(), Is.True);
            Assert.That(spec.AllowAquatic, Is.False);
        }

        [Test]
        public void GetSpecifications_NoAllowUnderground_ReturnsValidSpecifications()
        {
            var url = GetUrl();
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                1);

            Assert.That(spec.IsValid(), Is.True);
            Assert.That(spec.AllowUnderground, Is.False);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void GetSpecifications_AllowUnderground_ReturnsValidSpecifications(bool allowUnderground)
        {
            var url = GetUrl(query: $"allowUnderground={allowUnderground}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                1);

            Assert.That(spec.IsValid(), Is.True);
            Assert.That(spec.AllowUnderground, Is.EqualTo(allowUnderground));
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public void GetSpecifications_InvalidAllowUnderground_ReturnsValidSpecifications(string allowUnderground)
        {
            var url = GetUrl(query: $"allowUnderground={allowUnderground}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var spec = EncounterValidator.GetSpecifications(
                request,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                1);

            Assert.That(spec.IsValid(), Is.True);
            Assert.That(spec.AllowUnderground, Is.False);
        }
    }
}
