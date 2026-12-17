using DnDGen.Api.EncounterGen.Dependencies;
using DnDGen.Api.EncounterGen.Serialization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DnDGen.Api.EncounterGen
{
    public static class Startup
    {
        public static IHost GetHost()
        {
            var host = new HostBuilder()
                .ConfigureFunctionsWorkerDefaults()
                .ConfigureServices(ConfigureServices)
                .Build();

            return host;
        }

        public static void ConfigureServices(IServiceCollection services)
        {
            services.ConfigureDndgenServices(new EncounterCreatureV1Converter());
            services.AddSingleton<IDependencyFactory, NinjectDependencyFactory>();
        }
    }
}
