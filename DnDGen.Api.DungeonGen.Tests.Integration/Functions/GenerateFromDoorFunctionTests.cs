using DnDGen.Api.DungeonGen.Models.Legacy;
using DnDGen.Api.DungeonGen.Dependencies;
using DnDGen.Api.DungeonGen.Functions;
using DnDGen.Api.Tests.Integration.Helpers;
using DnDGen.DungeonGen.Models;
using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;

namespace DnDGen.Api.DungeonGen.Tests.Integration.Functions
{
    public class GenerateFromDoorFunctionTests : IntegrationTests
    {
        private GenerateFromDoorFunction function;

        [SetUp]
        public void Setup()
        {
            var loggerFactory = new LoggerFactory();
            var dependencyFactory = GetService<IDependencyFactory>()!;
            function = new GenerateFromDoorFunction(loggerFactory, dependencyFactory);
        }

        [Test]
        public async Task RunV1_ValidSpecifications_ReturnsAreas()
        {
            var url = GetUrl();
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        private string GetUrl(
            int dungeonLevel = 1,
            string temperature = EnvironmentConstants.Temperatures.Temperate,
            string environment = EnvironmentConstants.Plains,
            string timeOfDay = EnvironmentConstants.TimesOfDay.Day,
            int partyLevel = 1,
            string query = "",
            string version = "v1")
        {
            var url = $"https://dungeon.dndgen.com/api/{version}/dungeon/level/{dungeonLevel}/door/{temperature}/{environment}/{timeOfDay}/level/{partyLevel}/generate";
            if (query.Any())
                url += "?" + query;

            return url;
        }

        [TestCase(-2)]
        [TestCase(-1)]
        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(10)]
        [TestCase(100)]
        public async Task RunV1_AnyDungeonLevel_ReturnsAreas(int level)
        {
            var url = GetUrl(dungeonLevel: level, partyLevel: 5);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, level, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 5);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [TestCase(EnvironmentConstants.Temperatures.Cold)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate)]
        [TestCase(EnvironmentConstants.Temperatures.Warm)]
        public async Task RunV1_ValidTemperature_ReturnsAreas(string temperature)
        {
            var url = GetUrl(temperature: temperature);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, 1, temperature, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV1_InvalidTemperature_ReturnsBadRequest(string temperature)
        {
            var url = GetUrl(temperature: temperature);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, 1, temperature, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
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
        public async Task RunV1_ValidEnvironment_ReturnsAreas(string environment)
        {
            var url = GetUrl(environment: environment);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, 1, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV1_InvalidEnvironment_ReturnsBadRequest(string environment)
        {
            var url = GetUrl(environment: environment);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, 1, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [TestCase(EnvironmentConstants.TimesOfDay.Day)]
        [TestCase(EnvironmentConstants.TimesOfDay.Night)]
        public async Task RunV1_ValidTimeOfDay_ReturnsAreas(string timeOfDay)
        {
            var url = GetUrl(timeOfDay: timeOfDay);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, timeOfDay, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV1_InvalidTimeOfDay_ReturnsBadRequest(string timeOfDay)
        {
            var url = GetUrl(timeOfDay: timeOfDay);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, timeOfDay, 1);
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
        public async Task RunV1_ValidPartyLevel_ReturnsAreas(int level)
        {
            var url = GetUrl(partyLevel: level);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [TestCase(0)]
        [TestCase(EncounterSpecifications.MaximumLevel + 1)]
        [TestCase(EncounterSpecifications.MaximumLevel + 2)]
        public async Task RunV1_InvalidPartyLevel_ReturnsBadRequest(int level)
        {
            var url = GetUrl(partyLevel: level);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV1_NoAllowAquatic_ReturnsAreas()
        {
            var url = GetUrl();
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV1_AllowAquatic_ReturnsAreas(bool allowAquatic)
        {
            var url = GetUrl(query: $"allowAquatic={allowAquatic}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV1_InvalidAllowAquatic_ReturnsAreas(string allowAquatic)
        {
            var url = GetUrl(query: $"allowAquatic={allowAquatic}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [Test]
        public async Task RunV1_NoAllowUnderground_ReturnsAreas()
        {
            var url = GetUrl();
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV1_AllowUnderground_ReturnsAreas(bool allowUnderground)
        {
            var url = GetUrl(query: $"allowUnderground={allowUnderground}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV1_InvalidAllowUnderground_ReturnsAreas(string allowUnderground)
        {
            var url = GetUrl(query: $"allowUnderground={allowUnderground}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [Test]
        public async Task RunV1_NoCreatureTypeFilters_ReturnsAreas()
        {
            var url = GetUrl();
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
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
        public async Task RunV1_CreatureTypeFilter_ReturnsAreas(string creatureType, string environment = EnvironmentConstants.Plains, int level = 1)
        {
            var url = GetUrl(query: $"creatureTypeFilters={creatureType}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, 1, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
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
            var response = await function.RunV1(request, 1, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV1_MultipleCreatureTypeFilters_ReturnsAreas()
        {
            var url = GetUrl(query: $"creatureTypeFilters=humanoid&creatureTypeFilters=animal");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV1_InvalidCreatureTypeFilter_ReturnsAreas(string creatureType)
        {
            var url = GetUrl(query: $"creatureTypeFilters={creatureType}");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [Test]
        public async Task BUG_RunV1_ValidSpecifications_WritesCamelCaseJson()
        {
            var url = GetUrl();
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var json = StreamHelper.Read(response.Body);
            Assert.That(json, Contains.Substring("\"type\""));
        }

        //INFO: This failure happened in a post-deployment test. However, after repeating 1M times, I could not reproduce it
        [Test]
        //[Repeat(1_000_000)]
        public async Task BUG_RunV1_MountainEnvironment_ReturnsAreas()
        {
            var url = GetUrl(environment: EnvironmentConstants.Mountain);
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV1(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Mountain, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [Test]
        public async Task RunV2_ValidSpecifications_ReturnsAreas()
        {
            var url = GetUrl(version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [TestCase(-2)]
        [TestCase(-1)]
        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(10)]
        [TestCase(100)]
        public async Task RunV2_AnyDungeonLevel_ReturnsAreas(int level)
        {
            var url = GetUrl(dungeonLevel: level, partyLevel: 5, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, level, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 5);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [TestCase(EnvironmentConstants.Temperatures.Cold)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate)]
        [TestCase(EnvironmentConstants.Temperatures.Warm)]
        public async Task RunV2_ValidTemperature_ReturnsAreas(string temperature)
        {
            var url = GetUrl(temperature: temperature, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, 1, temperature, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV2_InvalidTemperature_ReturnsBadRequest(string temperature)
        {
            var url = GetUrl(temperature: temperature, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, 1, temperature, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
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
        public async Task RunV2_ValidEnvironment_ReturnsAreas(string environment)
        {
            var url = GetUrl(environment: environment, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, 1, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV2_InvalidEnvironment_ReturnsBadRequest(string environment)
        {
            var url = GetUrl(environment: environment, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, 1, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [TestCase(EnvironmentConstants.TimesOfDay.Day)]
        [TestCase(EnvironmentConstants.TimesOfDay.Night)]
        public async Task RunV2_ValidTimeOfDay_ReturnsAreas(string timeOfDay)
        {
            var url = GetUrl(timeOfDay: timeOfDay, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, timeOfDay, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV2_InvalidTimeOfDay_ReturnsBadRequest(string timeOfDay)
        {
            var url = GetUrl(timeOfDay: timeOfDay, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, timeOfDay, 1);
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
        public async Task RunV2_ValidPartyLevel_ReturnsAreas(int level)
        {
            var url = GetUrl(partyLevel: level, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [TestCase(0)]
        [TestCase(EncounterSpecifications.MaximumLevel + 1)]
        [TestCase(EncounterSpecifications.MaximumLevel + 2)]
        public async Task RunV2_InvalidPartyLevel_ReturnsBadRequest(int level)
        {
            var url = GetUrl(partyLevel: level, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV2_NoAllowAquatic_ReturnsAreas()
        {
            var url = GetUrl(version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV2_AllowAquatic_ReturnsAreas(bool allowAquatic)
        {
            var url = GetUrl(query: $"allowAquatic={allowAquatic}", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV2_InvalidAllowAquatic_ReturnsAreas(string allowAquatic)
        {
            var url = GetUrl(query: $"allowAquatic={allowAquatic}", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [Test]
        public async Task RunV2_NoAllowUnderground_ReturnsAreas()
        {
            var url = GetUrl(version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV2_AllowUnderground_ReturnsAreas(bool allowUnderground)
        {
            var url = GetUrl(query: $"allowUnderground={allowUnderground}", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV2_InvalidAllowUnderground_ReturnsAreas(string allowUnderground)
        {
            var url = GetUrl(query: $"allowUnderground={allowUnderground}", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [Test]
        public async Task RunV2_NoCreatureTypeFilters_ReturnsAreas()
        {
            var url = GetUrl(version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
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
        public async Task RunV2_CreatureTypeFilter_ReturnsAreas(string creatureType, string environment = EnvironmentConstants.Plains, int level = 1)
        {
            var url = GetUrl(query: $"creatureTypeFilters={creatureType}", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, 1, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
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
            var response = await function.RunV2(request, 1, EnvironmentConstants.Temperatures.Temperate, environment, EnvironmentConstants.TimesOfDay.Day, level);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV2_MultipleCreatureTypeFilters_ReturnsAreas()
        {
            var url = GetUrl(query: $"creatureTypeFilters=humanoid&creatureTypeFilters=animal", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("Invalid")]
        public async Task RunV2_InvalidCreatureTypeFilter_ReturnsAreas(string creatureType)
        {
            var url = GetUrl(query: $"creatureTypeFilters={creatureType}", version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }

        [Test]
        public async Task BUG_RunV2_ValidSpecifications_WritesCamelCaseJson()
        {
            var url = GetUrl(version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var json = StreamHelper.Read(response.Body);
            Assert.That(json, Contains.Substring("\"type\""));
        }

        //INFO: This failure happened in a post-deployment test. However, after repeating 1M times, I could not reproduce it
        [Test]
        //[Repeat(1_000_000)]
        public async Task BUG_RunV2_MountainEnvironment_ReturnsAreas()
        {
            var url = GetUrl(environment: EnvironmentConstants.Mountain, version: "v2");
            var request = RequestHelper.BuildRequest(url, serviceProvider);
            var response = await function.RunV2(request, 1, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Mountain, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas, Is.Not.Null.And.Not.Empty);
            Assert.That(areas[0].Type, Is.Not.Empty);
        }
    }
}