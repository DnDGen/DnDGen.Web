using DnDGen.Api.EncounterGen.Models.Legacy;
using DnDGen.Api.EncounterGen.Dependencies;
using DnDGen.Api.EncounterGen.Functions;
using DnDGen.Api.Tests.Integration.Helpers;
using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using System.Net;

namespace DnDGen.Api.EncounterGen.Tests.Integration.Functions
{
    public class GenerateFunctionTests : IntegrationTests
    {
        private GenerateFunction function;

        [SetUp]
        public void Setup()
        {
            var loggerFactory = new LoggerFactory();
            var dependencyFactory = GetService<IDependencyFactory>()!;
            function = new GenerateFunction(loggerFactory, dependencyFactory);
        }

        [Test]
        public async Task RunV1_ValidSpecifications_ReturnsEncounter()
        {
            var url = GetUrl();
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [Test]
        public async Task RunV1_ValidSpecifications_ReturnsCreaturesInTheV1Shape()
        {
            var url = GetUrl();
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var content = StreamHelper.Read(response.Body);
            var json = JObject.Parse(content);
            var creatures = json["creatures"]!.Children().ToArray();
            Assert.That(creatures, Is.Not.Empty);

            foreach (var creature in creatures)
            {
                var message = creature.ToString();
                var name = creature["creature"]?["name"]?.Value<string>();
                var quantity = creature["quantity"]?.Value<int>();
                var challengeRating = creature["challengeRating"]?.Value<string>();
                Assert.That(name, Is.Not.Empty, message);
                Assert.That(quantity, Is.Positive, message);
                Assert.That(challengeRating, Is.Not.Empty, message);
            }
        }

        private string GetUrl(
            string temperature = EnvironmentConstants.Temperatures.Temperate,
            string environment = EnvironmentConstants.Plains,
            string timeOfDay = EnvironmentConstants.TimesOfDay.Day,
            int level = 1,
            string query = "",
            string version = "v1")
        {
            var url = $"https://encounter.dndgen.com/api/{version}/encounter/{temperature}/{environment}/{timeOfDay}/level/{level}/generate";
            if (query.Any())
                url += "?" + query;

            return url;
        }

        [TestCase(EnvironmentConstants.Temperatures.Cold)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate)]
        [TestCase(EnvironmentConstants.Temperatures.Warm)]
        public async Task RunV1_ValidTemperature_ReturnsEncounter(string temperature)
        {
            var url = GetUrl(temperature: temperature);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, temperature, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV1_InvalidTemperature_ReturnsBadRequest(string temperature)
        {
            var url = GetUrl(temperature: temperature);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, temperature, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [TestCase(EnvironmentConstants.Aquatic)]
        [TestCase(EnvironmentConstants.Civilized)]
        [TestCase(EnvironmentConstants.Desert)]
        [TestCase(EnvironmentConstants.Hills)]
        [TestCase(EnvironmentConstants.Marsh)]
        [TestCase(EnvironmentConstants.Mountain)]
        [TestCase(EnvironmentConstants.Plains)]
        [TestCase(EnvironmentConstants.Underground)]
        public async Task RunV1_ValidEnvironment_ReturnsEncounter(string environment)
        {
            var url = GetUrl(environment: environment);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV1_InvalidEnvironment_ReturnsBadRequest(string environment)
        {
            var url = GetUrl(environment: environment);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [TestCase(EnvironmentConstants.TimesOfDay.Day)]
        [TestCase(EnvironmentConstants.TimesOfDay.Night)]
        public async Task RunV1_ValidTimeOfDay_ReturnsEncounter(string timeOfDay)
        {
            var url = GetUrl(timeOfDay: timeOfDay);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, timeOfDay, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV1_InvalidTimeOfDay_ReturnsBadRequest(string timeOfDay)
        {
            var url = GetUrl(timeOfDay: timeOfDay);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, timeOfDay, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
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
        public async Task RunV1_ValidLevel_ReturnsEncounter(int level)
        {
            var url = GetUrl(level: level);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(level));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [TestCase(0)]
        [TestCase(EncounterSpecifications.MaximumLevel + 1)]
        [TestCase(EncounterSpecifications.MaximumLevel + 2)]
        public async Task RunV1_InvalidLevel_ReturnsBadRequest(int level)
        {
            var url = GetUrl(level: level);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV1_NoAllowAquatic_ReturnsEncounter()
        {
            var url = GetUrl();
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV1_AllowAquatic_ReturnsEncounter(bool allowAquatic)
        {
            var url = GetUrl(query: $"allowAquatic={allowAquatic}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV1_InvalidAllowAquatic_ReturnsEncounter(string allowAquatic)
        {
            var url = GetUrl(query: $"allowAquatic={allowAquatic}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [Test]
        public async Task RunV1_NoAllowUnderground_ReturnsEncounter()
        {
            var url = GetUrl();
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV1_AllowUnderground_ReturnsEncounter(bool allowUnderground)
        {
            var url = GetUrl(query: $"allowUnderground={allowUnderground}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV1_InvalidAllowUnderground_ReturnsEncounter(string allowUnderground)
        {
            var url = GetUrl(query: $"allowUnderground={allowUnderground}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [Test]
        public async Task RunV1_NoCreatureTypeFilters_ReturnsEncounter()
        {
            var url = GetUrl();
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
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
        public async Task RunV1_CreatureTypeFilter_ReturnsEncounter(string creatureType, string environment = EnvironmentConstants.Plains, int level = 1)
        {
            var url = GetUrl(query: $"creatureTypeFilters={creatureType}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(level));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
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
        public async Task RunV1_CreatureTypeFilterWithNoValidEncounter_ReturnsBadRequest(string creatureType, string environment, int level)
        {
            var url = GetUrl(query: $"creatureTypeFilters={creatureType}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV1_MultipleCreatureTypeFilters_ReturnsEncounter()
        {
            var url = GetUrl(query: $"creatureTypeFilters=humanoid&creatureTypeFilters=animal");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV1_InvalidCreatureTypeFilter_ReturnsEncounter(string creatureType)
        {
            var url = GetUrl(query: $"creatureTypeFilters={creatureType}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [TestCase(EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, true, true)]
        [TestCase(EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, true, true)]
        [TestCase(EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Animal)]
        [TestCase(EnvironmentConstants.Aquatic, 2, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(EnvironmentConstants.Aquatic, 10, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(EnvironmentConstants.Aquatic, 20, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(EnvironmentConstants.Underground, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(EnvironmentConstants.Plains, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(EnvironmentConstants.Mountain, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(EnvironmentConstants.Hills, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(EnvironmentConstants.Desert, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(EnvironmentConstants.Civilized, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        public async Task BUG_RunV1_PreviouslyFailingSpecifications_ReturnsEncounter(string environment,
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

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(level));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [Test]
        public async Task BUG_RunV1_ValidSpecifications_WritesCamelCaseJson()
        {
            var url = GetUrl();
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var json = StreamHelper.Read(response.Body);
            Assert.That(json, Contains.Substring("\"description\""));
            Assert.That(json, Contains.Substring("\"targetEncounterLevel\""));
            Assert.That(json, Contains.Substring("\"averageEncounterLevel\""));
            Assert.That(json, Contains.Substring("\"actualEncounterLevel\""));
            Assert.That(json, Contains.Substring("\"averageDifficulty\""));
            Assert.That(json, Contains.Substring("\"actualDifficulty\""));
            Assert.That(json, Contains.Substring("\"creatures\""));
            Assert.That(json, Contains.Substring("\"characters\""));
            Assert.That(json, Contains.Substring("\"treasures\""));
        }

        [Test]
        public async Task RunV2_ValidSpecifications_ReturnsEncounter()
        {
            var url = GetUrl(version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [Test]
        public async Task RunV2_ValidSpecifications_ReturnsCreaturesInTheV2Shape()
        {
            var url = GetUrl(version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var content = StreamHelper.Read(response.Body);
            var json = JObject.Parse(content);
            var creatures = json["creatures"]!.Children().ToArray();
            Assert.That(creatures, Is.Not.Empty);

            foreach (var creature in creatures)
            {
                var message = creature.ToString();
                var name = creature["name"]?.Value<string>();
                var quantity = creature["quantity"]?.Value<int>();
                var challengeRating = creature["challengeRating"]?.Value<string>();
                Assert.That(name, Is.Not.Empty, message);
                Assert.That(quantity, Is.Positive, message);
                Assert.That(challengeRating, Is.Not.Empty, message);
            }
        }

        [TestCase(EnvironmentConstants.Temperatures.Cold)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate)]
        [TestCase(EnvironmentConstants.Temperatures.Warm)]
        public async Task RunV2_ValidTemperature_ReturnsEncounter(string temperature)
        {
            var url = GetUrl(temperature: temperature, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, temperature, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV2_InvalidTemperature_ReturnsBadRequest(string temperature)
        {
            var url = GetUrl(temperature: temperature, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, temperature, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [TestCase(EnvironmentConstants.Aquatic)]
        [TestCase(EnvironmentConstants.Civilized)]
        [TestCase(EnvironmentConstants.Desert)]
        [TestCase(EnvironmentConstants.Hills)]
        [TestCase(EnvironmentConstants.Marsh)]
        [TestCase(EnvironmentConstants.Mountain)]
        [TestCase(EnvironmentConstants.Plains)]
        [TestCase(EnvironmentConstants.Underground)]
        public async Task RunV2_ValidEnvironment_ReturnsEncounter(string environment)
        {
            var url = GetUrl(environment: environment, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV2_InvalidEnvironment_ReturnsBadRequest(string environment)
        {
            var url = GetUrl(environment: environment, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [TestCase(EnvironmentConstants.TimesOfDay.Day)]
        [TestCase(EnvironmentConstants.TimesOfDay.Night)]
        public async Task RunV2_ValidTimeOfDay_ReturnsEncounter(string timeOfDay)
        {
            var url = GetUrl(timeOfDay: timeOfDay, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, timeOfDay, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV2_InvalidTimeOfDay_ReturnsBadRequest(string timeOfDay)
        {
            var url = GetUrl(timeOfDay: timeOfDay, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, timeOfDay, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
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
        public async Task RunV2_ValidLevel_ReturnsEncounter(int level)
        {
            var url = GetUrl(level: level, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(level));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [TestCase(0)]
        [TestCase(EncounterSpecifications.MaximumLevel + 1)]
        [TestCase(EncounterSpecifications.MaximumLevel + 2)]
        public async Task RunV2_InvalidLevel_ReturnsBadRequest(int level)
        {
            var url = GetUrl(level: level, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV2_NoAllowAquatic_ReturnsEncounter()
        {
            var url = GetUrl(version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV2_AllowAquatic_ReturnsEncounter(bool allowAquatic)
        {
            var url = GetUrl(query: $"allowAquatic={allowAquatic}", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV2_InvalidAllowAquatic_ReturnsEncounter(string allowAquatic)
        {
            var url = GetUrl(query: $"allowAquatic={allowAquatic}", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [Test]
        public async Task RunV2_NoAllowUnderground_ReturnsEncounter()
        {
            var url = GetUrl(version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV2_AllowUnderground_ReturnsEncounter(bool allowUnderground)
        {
            var url = GetUrl(query: $"allowUnderground={allowUnderground}", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV2_InvalidAllowUnderground_ReturnsEncounter(string allowUnderground)
        {
            var url = GetUrl(query: $"allowUnderground={allowUnderground}", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [Test]
        public async Task RunV2_NoCreatureTypeFilters_ReturnsEncounter()
        {
            var url = GetUrl(version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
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
        public async Task RunV2_CreatureTypeFilter_ReturnsEncounter(string creatureType, string environment = EnvironmentConstants.Plains, int level = 1)
        {
            var url = GetUrl(query: $"creatureTypeFilters={creatureType}", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(level));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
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
        public async Task RunV2_CreatureTypeFilterWithNoValidEncounter_ReturnsBadRequest(string creatureType, string environment, int level)
        {
            var url = GetUrl(query: $"creatureTypeFilters={creatureType}", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV2_MultipleCreatureTypeFilters_ReturnsEncounter()
        {
            var url = GetUrl(query: $"creatureTypeFilters=humanoid&creatureTypeFilters=animal", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV2_InvalidCreatureTypeFilter_ReturnsEncounter(string creatureType)
        {
            var url = GetUrl(query: $"creatureTypeFilters={creatureType}", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(1));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [TestCase(EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Day, true, true)]
        [TestCase(EnvironmentConstants.Forest, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, true, true)]
        [TestCase(EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(EnvironmentConstants.Aquatic, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false,
            EncounterCreatureConstants.Types.Animal)]
        [TestCase(EnvironmentConstants.Aquatic, 2, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(EnvironmentConstants.Aquatic, 10, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(EnvironmentConstants.Aquatic, 20, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(EnvironmentConstants.Underground, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(EnvironmentConstants.Plains, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(EnvironmentConstants.Mountain, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(EnvironmentConstants.Hills, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(EnvironmentConstants.Desert, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        [TestCase(EnvironmentConstants.Civilized, 1, EnvironmentConstants.Temperatures.Cold, EnvironmentConstants.TimesOfDay.Day, false, false)]
        public async Task BUG_RunV2_PreviouslyFailingSpecifications_ReturnsEncounter(string environment,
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

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(level));
            Assert.That(encounter.AverageEncounterLevel, Is.Positive);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive);
            Assert.That(encounter.AverageDifficulty, Is.Not.Empty);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
        }

        [Test]
        public async Task BUG_RunV2_ValidSpecifications_WritesCamelCaseJson()
        {
            var url = GetUrl(version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var json = StreamHelper.Read(response.Body);
            Assert.That(json, Contains.Substring("\"description\""));
            Assert.That(json, Contains.Substring("\"targetEncounterLevel\""));
            Assert.That(json, Contains.Substring("\"averageEncounterLevel\""));
            Assert.That(json, Contains.Substring("\"actualEncounterLevel\""));
            Assert.That(json, Contains.Substring("\"averageDifficulty\""));
            Assert.That(json, Contains.Substring("\"actualDifficulty\""));
            Assert.That(json, Contains.Substring("\"creatures\""));
            Assert.That(json, Contains.Substring("\"characters\""));
            Assert.That(json, Contains.Substring("\"treasures\""));
        }
    }
}