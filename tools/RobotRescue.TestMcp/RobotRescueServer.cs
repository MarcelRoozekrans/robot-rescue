using Microsoft.Extensions.DependencyInjection;
using ModelContextProtocol.Server;

namespace RobotRescue.TestMcp;

public static class RobotRescueServer
{
    /// <summary>Registers one play session and the tools. The caller adds the transport.</summary>
    public static IMcpServerBuilder AddRobotRescue(this IServiceCollection services)
    {
        services.AddSingleton<TestGame>();
        return services.AddMcpServer().WithTools<RobotRescueTools>();
    }
}
