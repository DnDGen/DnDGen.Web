using DnDGen.Api.EncounterGen.Dependencies;
using DnDGen.Api.EncounterGen.Functions;
using DnDGen.Api.Tests.Integration.Helpers;
using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;

namespace DnDGen.Api.EncounterGen.Tests.Integration.Functions
{
    public class ValidateFunctionTests : IntegrationTests
    {
        private ValidateFunction function;

        [SetUp]
        public void Setup()
        {
            var loggerFactory = new LoggerFactory();
            var dependencyFactory = GetService<IDependencyFactory>()!;
            function = new ValidateFunction(loggerFactory, dependencyFactory);
        }

        [Test]
        public async Task RunV1_ValidSpecifications_ReturnsValid()
        {
            var url = GetUrl();
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        private string GetUrl(
            string temperature = EnvironmentConstants.Temperatures.Temperate,
            string environment = EnvironmentConstants.Plains,
            string timeOfDay = EnvironmentConstants.TimesOfDay.Day,
            int level = 1,
            string query = "",
            string version = "v1")
        {
            var url = $"https://encounter.dndgen.com/api/{version}/encounter/{temperature}/{environment}/{timeOfDay}/level/{level}/validate";
            if (query.Any())
                url += "?" + query;

            return url;
        }

        [TestCase(EnvironmentConstants.Temperatures.Cold)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate)]
        [TestCase(EnvironmentConstants.Temperatures.Warm)]
        public async Task RunV1_ValidTemperature_ReturnsValid(string temperature)
        {
            var url = GetUrl(temperature: temperature);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, temperature, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV1_InvalidTemperature_ReturnsInvalid(string temperature)
        {
            var url = GetUrl(temperature: temperature);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, temperature, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.False);
        }

        [TestCase(EnvironmentConstants.Aquatic)]
        [TestCase(EnvironmentConstants.Civilized)]
        [TestCase(EnvironmentConstants.Desert)]
        [TestCase(EnvironmentConstants.Hills)]
        [TestCase(EnvironmentConstants.Marsh)]
        [TestCase(EnvironmentConstants.Mountain)]
        [TestCase(EnvironmentConstants.Plains)]
        [TestCase(EnvironmentConstants.Underground)]
        public async Task RunV1_ValidEnvironment_ReturnsValid(string environment)
        {
            var url = GetUrl(environment: environment);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV1_InvalidEnvironment_ReturnsInvalid(string environment)
        {
            var url = GetUrl(environment: environment);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.False);
        }

        [TestCase(EnvironmentConstants.TimesOfDay.Day)]
        [TestCase(EnvironmentConstants.TimesOfDay.Night)]
        public async Task RunV1_ValidTimeOfDay_ReturnsValid(string timeOfDay)
        {
            var url = GetUrl(timeOfDay: timeOfDay);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, timeOfDay, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV1_InvalidTimeOfDay_ReturnsInvalid(string timeOfDay)
        {
            var url = GetUrl(timeOfDay: timeOfDay);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, timeOfDay, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.False);
        }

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
        public async Task RunV1_ValidLevel_ReturnsValid(int level)
        {
            var url = GetUrl(level: level);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase(0)]
        [TestCase(EncounterSpecifications.MaximumLevel + 1)]
        [TestCase(EncounterSpecifications.MaximumLevel + 2)]
        public async Task RunV1_InvalidLevel_ReturnsInvalid(int level)
        {
            var url = GetUrl(level: level);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.False);
        }

        [Test]
        public async Task RunV1_NoAllowAquatic_ReturnsValid()
        {
            var url = GetUrl();
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV1_AllowAquatic_ReturnsValid(bool allowAquatic)
        {
            var url = GetUrl(query: $"allowAquatic={allowAquatic}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV1_InvalidAllowAquatic_ReturnsValid(string allowAquatic)
        {
            var url = GetUrl(query: $"allowAquatic={allowAquatic}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [Test]
        public async Task RunV1_NoAllowUnderground_ReturnsValid()
        {
            var url = GetUrl();
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV1_AllowUnderground_ReturnsValid(bool allowUnderground)
        {
            var url = GetUrl(query: $"allowUnderground={allowUnderground}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV1_InvalidAllowUnderground_ReturnsValid(string allowUnderground)
        {
            var url = GetUrl(query: $"allowUnderground={allowUnderground}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [Test]
        public async Task RunV1_NoCreatureTypeFilters_ReturnsValid()
        {
            var url = GetUrl();
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase(EncounterCreatureConstants.Types.Aberration, EnvironmentConstants.Plains, 10)]
        [TestCase(EncounterCreatureConstants.Types.Animal)]
        [TestCase(EncounterCreatureConstants.Types.Construct)]
        [TestCase(EncounterCreatureConstants.Types.Dragon, EnvironmentConstants.Mountain, 10)]
        [TestCase(EncounterCreatureConstants.Types.Elemental)]
        [TestCase(EncounterCreatureConstants.Types.Fey, EnvironmentConstants.Forest, 10)]
        [TestCase(EncounterCreatureConstants.Types.Giant, EnvironmentConstants.Hills, 10)]
        [TestCase(EncounterCreatureConstants.Types.Humanoid)]
        [TestCase(EncounterCreatureConstants.Types.MagicalBeast)]
        [TestCase(EncounterCreatureConstants.Types.MonstrousHumanoid, EnvironmentConstants.Plains, 11)]
        [TestCase(EncounterCreatureConstants.Types.Ooze, EnvironmentConstants.Underground, 7)]
        [TestCase(EncounterCreatureConstants.Types.Outsider)]
        [TestCase(EncounterCreatureConstants.Types.Plant, EnvironmentConstants.Marsh, 6)]
        [TestCase(EncounterCreatureConstants.Types.Undead)]
        [TestCase(EncounterCreatureConstants.Types.Vermin)]
        public async Task RunV1_CreatureTypeFilter_ReturnsValid(string creatureType, string environment = EnvironmentConstants.Plains, int level = 1)
        {
            var url = GetUrl(query: $"creatureTypeFilters={creatureType}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase(EncounterCreatureConstants.Types.Aberration, EnvironmentConstants.Plains, 1)]
        [TestCase(EncounterCreatureConstants.Types.Dragon, EnvironmentConstants.Mountain, 1)]
        [TestCase(EncounterCreatureConstants.Types.Dragon, EnvironmentConstants.Plains, 1)]
        [TestCase(EncounterCreatureConstants.Types.Dragon, EnvironmentConstants.Plains, 10)]
        [TestCase(EncounterCreatureConstants.Types.Fey, EnvironmentConstants.Forest, 1)]
        [TestCase(EncounterCreatureConstants.Types.Fey, EnvironmentConstants.Plains, 1)]
        [TestCase(EncounterCreatureConstants.Types.Fey, EnvironmentConstants.Plains, 10)]
        [TestCase(EncounterCreatureConstants.Types.Giant, EnvironmentConstants.Hills, 1)]
        [TestCase(EncounterCreatureConstants.Types.Giant, EnvironmentConstants.Plains, 1)]
        [TestCase(EncounterCreatureConstants.Types.Giant, EnvironmentConstants.Plains, 10)]
        [TestCase(EncounterCreatureConstants.Types.MonstrousHumanoid, EnvironmentConstants.Plains, 1)]
        [TestCase(EncounterCreatureConstants.Types.Ooze, EnvironmentConstants.Underground, 1)]
        [TestCase(EncounterCreatureConstants.Types.Ooze, EnvironmentConstants.Plains, 1)]
        [TestCase(EncounterCreatureConstants.Types.Ooze, EnvironmentConstants.Plains, 7)]
        [TestCase(EncounterCreatureConstants.Types.Plant, EnvironmentConstants.Marsh, 1)]
        [TestCase(EncounterCreatureConstants.Types.Plant, EnvironmentConstants.Plains, 1)]
        [TestCase(EncounterCreatureConstants.Types.Plant, EnvironmentConstants.Plains, 6)]
        public async Task RunV1_CreatureTypeFilterWithNoValidEncounter_ReturnsInvalid(string creatureType, string environment, int level)
        {
            var url = GetUrl(query: $"creatureTypeFilters={creatureType}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.False);
        }

        [Test]
        public async Task RunV1_MultipleCreatureTypeFilters_ReturnsValid()
        {
            var url = GetUrl(query: $"creatureTypeFilters=humanoid&creatureTypeFilters=animal");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV1_InvalidCreatureTypeFilter_ReturnsValid(string creatureType)
        {
            var url = GetUrl(query: $"creatureTypeFilters={creatureType}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase(true, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(false, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Aberration)]
        [TestCase(false, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Aberration, EncounterCreatureConstants.Types.Vermin)]
        [TestCase(true, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Animal)]
        [TestCase(true, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Construct)]
        [TestCase(false, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Dragon)]
        [TestCase(true, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Elemental)]
        [TestCase(false, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Fey)]
        [TestCase(false, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Giant)]
        [TestCase(false, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Humanoid)]
        [TestCase(true, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.MagicalBeast)]
        [TestCase(false, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.MonstrousHumanoid)]
        [TestCase(false, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Plant)]
        [TestCase(true, EnvironmentConstants.Aquatic, 2, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Aquatic, 10, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Aquatic, 20, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(false, EnvironmentConstants.Aquatic, 20, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Vermin, EncounterCreatureConstants.Types.Animal, EncounterCreatureConstants.Types.Ooze)]
        [TestCase(true, EnvironmentConstants.Civilized, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Civilized, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Desert, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Desert, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, true, true)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, true, true)]
        [TestCase(false, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Aberration)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Animal)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Construct)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Dragon)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Elemental)]
        [TestCase(false, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Fey)]
        [TestCase(false, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Giant)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Humanoid)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.MagicalBeast)]
        [TestCase(false, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.MonstrousHumanoid)]
        [TestCase(false, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Ooze)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Outsider)]
        [TestCase(false, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Plant)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Undead)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Vermin)]
        [TestCase(true, EnvironmentConstants.Forest, 2, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.MonstrousHumanoid)]
        [TestCase(true, EnvironmentConstants.Forest, 3, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Fey)]
        [TestCase(true, EnvironmentConstants.Forest, 3, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Plant)]
        [TestCase(true, EnvironmentConstants.Hills, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Hills, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Hills, 7, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Giant)]
        [TestCase(true, EnvironmentConstants.Marsh, 10, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(false, EnvironmentConstants.Marsh, 10, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Ooze)]
        [TestCase(true, EnvironmentConstants.Mountain, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Mountain, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Plains, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Plains, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Underground, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Underground, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Underground, 7, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Aberration)]
        [TestCase(true, EnvironmentConstants.Underground, 7, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Ooze)]
        public async Task BUG_RunV1_PreviouslyFailingSpecifications_ReturnsValidity(bool valid,
            string environment,
            int level,
            string temperature,
            string timeOfDay,
            bool allowAquatic,
            bool allowUnderground,
            params string[] creatureTypes)
        {
            var query = $"allowAquatic={allowAquatic}";
            query += $"&allowUnderground={allowUnderground}";

            foreach (var creatureType in creatureTypes)
            {
                query += $"&creatureTypeFilters={creatureType}";
            }

            var url = GetUrl(temperature, environment, timeOfDay, level, query);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, temperature, environment, timeOfDay, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.EqualTo(valid));
        }

        [Test]
        public async Task RunV2_ValidSpecifications_ReturnsValid()
        {
            var url = GetUrl(version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase(EnvironmentConstants.Temperatures.Cold)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate)]
        [TestCase(EnvironmentConstants.Temperatures.Warm)]
        public async Task RunV2_ValidTemperature_ReturnsValid(string temperature)
        {
            var url = GetUrl(temperature: temperature, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, temperature, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV2_InvalidTemperature_ReturnsInvalid(string temperature)
        {
            var url = GetUrl(temperature: temperature, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, temperature, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.False);
        }

        [TestCase(EnvironmentConstants.Aquatic)]
        [TestCase(EnvironmentConstants.Civilized)]
        [TestCase(EnvironmentConstants.Desert)]
        [TestCase(EnvironmentConstants.Hills)]
        [TestCase(EnvironmentConstants.Marsh)]
        [TestCase(EnvironmentConstants.Mountain)]
        [TestCase(EnvironmentConstants.Plains)]
        [TestCase(EnvironmentConstants.Underground)]
        public async Task RunV2_ValidEnvironment_ReturnsValid(string environment)
        {
            var url = GetUrl(environment: environment, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV2_InvalidEnvironment_ReturnsInvalid(string environment)
        {
            var url = GetUrl(environment: environment, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.False);
        }

        [TestCase(EnvironmentConstants.TimesOfDay.Day)]
        [TestCase(EnvironmentConstants.TimesOfDay.Night)]
        public async Task RunV2_ValidTimeOfDay_ReturnsValid(string timeOfDay)
        {
            var url = GetUrl(timeOfDay: timeOfDay, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, timeOfDay, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV2_InvalidTimeOfDay_ReturnsInvalid(string timeOfDay)
        {
            var url = GetUrl(timeOfDay: timeOfDay, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, timeOfDay, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.False);
        }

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
        public async Task RunV2_ValidLevel_ReturnsValid(int level)
        {
            var url = GetUrl(level: level, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase(0)]
        [TestCase(EncounterSpecifications.MaximumLevel + 1)]
        [TestCase(EncounterSpecifications.MaximumLevel + 2)]
        public async Task RunV2_InvalidLevel_ReturnsInvalid(int level)
        {
            var url = GetUrl(level: level, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.False);
        }

        [Test]
        public async Task RunV2_NoAllowAquatic_ReturnsValid()
        {
            var url = GetUrl(version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV2_AllowAquatic_ReturnsValid(bool allowAquatic)
        {
            var url = GetUrl(query: $"allowAquatic={allowAquatic}", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV2_InvalidAllowAquatic_ReturnsValid(string allowAquatic)
        {
            var url = GetUrl(query: $"allowAquatic={allowAquatic}", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [Test]
        public async Task RunV2_NoAllowUnderground_ReturnsValid()
        {
            var url = GetUrl(version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV2_AllowUnderground_ReturnsValid(bool allowUnderground)
        {
            var url = GetUrl(query: $"allowUnderground={allowUnderground}", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV2_InvalidAllowUnderground_ReturnsValid(string allowUnderground)
        {
            var url = GetUrl(query: $"allowUnderground={allowUnderground}", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [Test]
        public async Task RunV2_NoCreatureTypeFilters_ReturnsValid()
        {
            var url = GetUrl(version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase(EncounterCreatureConstants.Types.Aberration, EnvironmentConstants.Plains, 10)]
        [TestCase(EncounterCreatureConstants.Types.Animal)]
        [TestCase(EncounterCreatureConstants.Types.Construct)]
        [TestCase(EncounterCreatureConstants.Types.Dragon, EnvironmentConstants.Mountain, 10)]
        [TestCase(EncounterCreatureConstants.Types.Elemental)]
        [TestCase(EncounterCreatureConstants.Types.Fey, EnvironmentConstants.Forest, 10)]
        [TestCase(EncounterCreatureConstants.Types.Giant, EnvironmentConstants.Hills, 10)]
        [TestCase(EncounterCreatureConstants.Types.Humanoid)]
        [TestCase(EncounterCreatureConstants.Types.MagicalBeast)]
        [TestCase(EncounterCreatureConstants.Types.MonstrousHumanoid, EnvironmentConstants.Plains, 11)]
        [TestCase(EncounterCreatureConstants.Types.Ooze, EnvironmentConstants.Underground, 7)]
        [TestCase(EncounterCreatureConstants.Types.Outsider)]
        [TestCase(EncounterCreatureConstants.Types.Plant, EnvironmentConstants.Marsh, 6)]
        [TestCase(EncounterCreatureConstants.Types.Undead)]
        [TestCase(EncounterCreatureConstants.Types.Vermin)]
        public async Task RunV2_CreatureTypeFilter_ReturnsValid(string creatureType, string environment = EnvironmentConstants.Plains, int level = 1)
        {
            var url = GetUrl(query: $"creatureTypeFilters={creatureType}", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase(EncounterCreatureConstants.Types.Aberration, EnvironmentConstants.Plains, 1)]
        [TestCase(EncounterCreatureConstants.Types.Dragon, EnvironmentConstants.Mountain, 1)]
        [TestCase(EncounterCreatureConstants.Types.Dragon, EnvironmentConstants.Plains, 1)]
        [TestCase(EncounterCreatureConstants.Types.Dragon, EnvironmentConstants.Plains, 10)]
        [TestCase(EncounterCreatureConstants.Types.Fey, EnvironmentConstants.Forest, 1)]
        [TestCase(EncounterCreatureConstants.Types.Fey, EnvironmentConstants.Plains, 1)]
        [TestCase(EncounterCreatureConstants.Types.Fey, EnvironmentConstants.Plains, 10)]
        [TestCase(EncounterCreatureConstants.Types.Giant, EnvironmentConstants.Hills, 1)]
        [TestCase(EncounterCreatureConstants.Types.Giant, EnvironmentConstants.Plains, 1)]
        [TestCase(EncounterCreatureConstants.Types.Giant, EnvironmentConstants.Plains, 10)]
        [TestCase(EncounterCreatureConstants.Types.MonstrousHumanoid, EnvironmentConstants.Plains, 1)]
        [TestCase(EncounterCreatureConstants.Types.Ooze, EnvironmentConstants.Underground, 1)]
        [TestCase(EncounterCreatureConstants.Types.Ooze, EnvironmentConstants.Plains, 1)]
        [TestCase(EncounterCreatureConstants.Types.Ooze, EnvironmentConstants.Plains, 7)]
        [TestCase(EncounterCreatureConstants.Types.Plant, EnvironmentConstants.Marsh, 1)]
        [TestCase(EncounterCreatureConstants.Types.Plant, EnvironmentConstants.Plains, 1)]
        [TestCase(EncounterCreatureConstants.Types.Plant, EnvironmentConstants.Plains, 6)]
        public async Task RunV2_CreatureTypeFilterWithNoValidEncounter_ReturnsInvalid(string creatureType, string environment, int level)
        {
            var url = GetUrl(query: $"creatureTypeFilters={creatureType}", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.False);
        }

        [Test]
        public async Task RunV2_MultipleCreatureTypeFilters_ReturnsValid()
        {
            var url = GetUrl(query: $"creatureTypeFilters=humanoid&creatureTypeFilters=animal", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV2_InvalidCreatureTypeFilter_ReturnsValid(string creatureType)
        {
            var url = GetUrl(query: $"creatureTypeFilters={creatureType}", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.True);
        }

        [TestCase(true, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(false, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Aberration)]
        [TestCase(false, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Aberration, EncounterCreatureConstants.Types.Vermin)]
        [TestCase(true, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Animal)]
        [TestCase(true, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Construct)]
        [TestCase(false, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Dragon)]
        [TestCase(true, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Elemental)]
        [TestCase(false, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Fey)]
        [TestCase(false, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Giant)]
        [TestCase(false, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Humanoid)]
        [TestCase(true, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.MagicalBeast)]
        [TestCase(false, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.MonstrousHumanoid)]
        [TestCase(false, EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Plant)]
        [TestCase(true, EnvironmentConstants.Aquatic, 2, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Aquatic, 10, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Aquatic, 20, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(false, EnvironmentConstants.Aquatic, 20, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Vermin, EncounterCreatureConstants.Types.Animal, EncounterCreatureConstants.Types.Ooze)]
        [TestCase(true, EnvironmentConstants.Civilized, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Civilized, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Desert, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Desert, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, true, true)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, true, true)]
        [TestCase(false, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Aberration)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Animal)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Construct)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Dragon)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Elemental)]
        [TestCase(false, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Fey)]
        [TestCase(false, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Giant)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Humanoid)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.MagicalBeast)]
        [TestCase(false, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.MonstrousHumanoid)]
        [TestCase(false, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Ooze)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Outsider)]
        [TestCase(false, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Plant)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Undead)]
        [TestCase(true, EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Vermin)]
        [TestCase(true, EnvironmentConstants.Forest, 2, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.MonstrousHumanoid)]
        [TestCase(true, EnvironmentConstants.Forest, 3, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Fey)]
        [TestCase(true, EnvironmentConstants.Forest, 3, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Plant)]
        [TestCase(true, EnvironmentConstants.Hills, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Hills, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Hills, 7, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Giant)]
        [TestCase(true, EnvironmentConstants.Marsh, 10, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(false, EnvironmentConstants.Marsh, 10, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Ooze)]
        [TestCase(true, EnvironmentConstants.Mountain, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Mountain, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Plains, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Plains, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Underground, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Underground, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(true, EnvironmentConstants.Underground, 7, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Aberration)]
        [TestCase(true, EnvironmentConstants.Underground, 7, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Ooze)]
        public async Task BUG_RunV2_PreviouslyFailingSpecifications_ReturnsValidity(bool valid,
            string environment,
            int level,
            string temperature,
            string timeOfDay,
            bool allowAquatic,
            bool allowUnderground,
            params string[] creatureTypes)
        {
            var query = $"allowAquatic={allowAquatic}";
            query += $"&allowUnderground={allowUnderground}";

            foreach (var creatureType in creatureTypes)
            {
                query += $"&creatureTypeFilters={creatureType}";
            }

            var url = GetUrl(temperature, environment, timeOfDay, level, query, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, temperature, environment, timeOfDay, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.EqualTo(valid));
        }
    }
}