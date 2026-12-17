using DnDGen.Api.Tests.Unit;
using DnDGen.Api.Tests.Unit.Helpers;
using DnDGen.Api.Web.Functions;
using DnDGen.Api.Web.Models;
using DnDGen.EncounterGen.Models;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Moq;
using System.Net;

namespace DnDGen.Api.Web.Tests.Unit.Functions
{
    public class GetEncounterViewModelFunctionTests
    {
        private GetEncounterViewModelFunction function;
        private Mock<ILogger<GetEncounterViewModelFunction>> mockLogger;
        private RequestHelper requestHelper;

        [SetUp]
        public void Setup()
        {
            mockLogger = new Mock<ILogger<GetEncounterViewModelFunction>>();

            var mockLoggerFactory = new Mock<ILoggerFactory>();
            mockLogger.Setup(l => l.Log(
                It.IsAny<LogLevel>(),
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()));

            mockLoggerFactory.Setup(f => f.CreateLogger("DnDGen.Api.Web.Functions.GetEncounterViewModelFunction")).Returns(mockLogger.Object);

            function = new GetEncounterViewModelFunction(mockLoggerFactory.Object);
            requestHelper = new RequestHelper();
        }

        [Test]
        public async Task Run_AnyRequest_ReturnsEncounterViewModel()
        {
            var request = requestHelper.BuildRequest();

            var response = await function.Run(request);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var model = StreamHelper.Read<EncounterViewModel>(response.Body);
            Assert.That(model, Is.Not.Null);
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
            Assert.That(model.Temperatures, Is.EquivalentTo(new[]
            {
                EnvironmentConstants.Temperatures.Cold,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Temperatures.Warm,
            }));
            Assert.That(model.TimesOfDay, Is.EquivalentTo(new[]
            {
                EnvironmentConstants.TimesOfDay.Day,
                EnvironmentConstants.TimesOfDay.Night,
            }));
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

            Assert.That(model.Defaults, Is.Not.Null);
            Assert.That(model.Defaults.Temperature, Is.EqualTo(EnvironmentConstants.Temperatures.Temperate));
            Assert.That(model.Defaults.Environment, Is.EqualTo(EnvironmentConstants.Plains));
            Assert.That(model.Defaults.TimeOfDay, Is.EqualTo(EnvironmentConstants.TimesOfDay.Day));
            Assert.That(model.Defaults.Level, Is.EqualTo(1));
            Assert.That(model.Defaults.AllowAquatic, Is.False);
            Assert.That(model.Defaults.AllowUnderground, Is.False);
            Assert.That(model.Defaults.CreatureTypeFilters, Is.Empty);

            mockLogger.AssertLog("C# HTTP trigger function (GetEncounterViewModelFunction.Run) processed a request.");
        }
    }
}