using DecisionFlow.Api.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace DecisionFlow.Api.IntegrationTests.Infrastructure;

public class DecisionFlowApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"DecisionFlowTests_{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configBuilder) =>
        {
            configBuilder.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Database:ForceInMemory"] = "true",
                ["Database:InMemoryName"] = _databaseName,
                ["Notifications:EnableReminderHostedService"] = "false",
                ["ConnectionStrings:DefaultConnection"] = "Server=(localdb)\\MSSQLLocalDB;Database=DecisionFlowTests;Trusted_Connection=True;TrustServerCertificate=True"
            });
        });

        builder.ConfigureServices(services =>
        {
            var reminderService = services.SingleOrDefault(descriptor =>
                descriptor.ServiceType == typeof(IHostedService) &&
                descriptor.ImplementationType == typeof(NotificationReminderHostedService));

            if (reminderService is not null)
            {
                services.Remove(reminderService);
            }
        });
    }
}
