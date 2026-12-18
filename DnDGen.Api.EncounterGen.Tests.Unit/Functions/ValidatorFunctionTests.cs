using DnDGen.Api.EncounterGen.Dependencies;
using DnDGen.Api.EncounterGen.Functions;
using DnDGen.Api.Tests.Unit.Helpers;
using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Moq;
using System.Collections.Specialized;
using System.Net;

namespace DnDGen.Api.EncounterGen.Tests.Unit.Functions
{
    internal class ValidatorFunctionTests
    {
        private ValidateFunction _function;
        private Mock<IEncounterValidator> mockEncounterValidator;
        private Mock<ILogger<ValidateFunction>> mockLogger;
        private RequestHelper requestHelper;

        [SetUp]
        public void Setup()
        {
            mockEncounterValidator = new Mock<IEncounterValidator>();
            mockLogger = new Mock<ILogger<ValidateFunction>>();

            var mockLoggerFactory = new Mock<ILoggerFactory>();
            mockLogger.Setup(l => l.Log(
                It.IsAny<LogLevel>(),
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()));

            mockLoggerFactory.Setup(f => f.CreateLogger("DnDGen.Api.EncounterGen.Functions.ValidateFunction")).Returns(mockLogger.Object);

            var mockDependencyFactory = new Mock<IDependencyFactory>();
            mockDependencyFactory.Setup(f => f.Get<IEncounterValidator>()).Returns(mockEncounterValidator.Object);

            _function = new ValidateFunction(mockLoggerFactory.Object, mockDependencyFactory.Object);
            requestHelper = new RequestHelper();
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV1_ValidSpecifications_ReturnsEncounterValidity(bool validity)
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(validity);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.EqualTo(validity));
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV1_AllowAquatic_ReturnsEncounterValidity(bool validity)
        {
            var query = new NameValueCollection
            {
                { "allowAquatic", bool.TrueString }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic")))
                .Returns(validity);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.EqualTo(validity));
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV1_AllowUnderground_ReturnsEncounterValidity(bool validity)
        {
            var query = new NameValueCollection
            {
                { "allowUnderground", bool.TrueString }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing underground")))
                .Returns(validity);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.EqualTo(validity));
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV1_CreatureTypeFilter_ReturnsEncounterValidity(bool validity)
        {
            var query = new NameValueCollection
            {
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Humanoid }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Humanoid]")))
                .Returns(validity);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.EqualTo(validity));
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV1_MultipleCreatureTypeFilters_ReturnsEncounterValidity(bool validity)
        {
            var query = new NameValueCollection
            {
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Humanoid },
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Animal },
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Animal, Humanoid]")))
                .Returns(validity);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.EqualTo(validity));
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV1_AllParameters_ReturnsEncounterValidity(bool validity)
        {
            var query = new NameValueCollection
            {
                { "allowAquatic", bool.TrueString },
                { "allowUnderground", bool.TrueString },
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Humanoid },
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Animal },
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic, allowing underground, allowing [Animal, Humanoid]")))
                .Returns(validity);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.EqualTo(validity));
        }

        [Test]
        public async Task RunV1_InvalidTemperature_ReturnsInvalid()
        {
            var request = requestHelper.BuildRequest();

            var response = await _function.RunV1(request, "invalid", EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.False);
        }

        [Test]
        public async Task RunV1_InvalidEnvironment_ReturnsInvalid()
        {
            var request = requestHelper.BuildRequest();

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, "invalid", EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.False);
        }

        [Test]
        public async Task RunV1_InvalidTimeOfDay_ReturnsInvalid()
        {
            var request = requestHelper.BuildRequest();

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, "invalid", 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.False);
        }

        [TestCase(EncounterSpecifications.MinimumLevel - 1)]
        [TestCase(EncounterSpecifications.MaximumLevel + 1)]
        public async Task RunV1_InvalidLevel_ReturnsInvalid(int badLevel)
        {
            var request = requestHelper.BuildRequest();

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, badLevel);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.False);
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV2_ValidSpecifications_ReturnsEncounterValidity(bool validity)
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(validity);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.EqualTo(validity));
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV2_AllowAquatic_ReturnsEncounterValidity(bool validity)
        {
            var query = new NameValueCollection
            {
                { "allowAquatic", bool.TrueString }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic")))
                .Returns(validity);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.EqualTo(validity));
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV2_AllowUnderground_ReturnsEncounterValidity(bool validity)
        {
            var query = new NameValueCollection
            {
                { "allowUnderground", bool.TrueString }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing underground")))
                .Returns(validity);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.EqualTo(validity));
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV2_CreatureTypeFilter_ReturnsEncounterValidity(bool validity)
        {
            var query = new NameValueCollection
            {
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Humanoid }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Humanoid]")))
                .Returns(validity);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.EqualTo(validity));
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV2_MultipleCreatureTypeFilters_ReturnsEncounterValidity(bool validity)
        {
            var query = new NameValueCollection
            {
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Humanoid },
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Animal },
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Animal, Humanoid]")))
                .Returns(validity);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.EqualTo(validity));
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task RunV2_AllParameters_ReturnsEncounterValidity(bool validity)
        {
            var query = new NameValueCollection
            {
                { "allowAquatic", bool.TrueString },
                { "allowUnderground", bool.TrueString },
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Humanoid },
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Animal },
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic, allowing underground, allowing [Animal, Humanoid]")))
                .Returns(validity);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.EqualTo(validity));
        }

        [Test]
        public async Task RunV2_InvalidTemperature_ReturnsInvalid()
        {
            var request = requestHelper.BuildRequest();

            var response = await _function.RunV2(request, "invalid", EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.False);
        }

        [Test]
        public async Task RunV2_InvalidEnvironment_ReturnsInvalid()
        {
            var request = requestHelper.BuildRequest();

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, "invalid", EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.False);
        }

        [Test]
        public async Task RunV2_InvalidTimeOfDay_ReturnsInvalid()
        {
            var request = requestHelper.BuildRequest();

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, "invalid", 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.False);
        }

        [TestCase(EncounterSpecifications.MinimumLevel - 1)]
        [TestCase(EncounterSpecifications.MaximumLevel + 1)]
        public async Task RunV2_InvalidLevel_ReturnsInvalid(int badLevel)
        {
            var request = requestHelper.BuildRequest();

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, badLevel);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var body = Convert.ToBoolean(StreamHelper.Read(response.Body));
            Assert.That(body, Is.False);
        }
    }
}
