using System.Reflection;
using RobotRescue.Core;

namespace RobotRescue.Core.Tests;

public class CoreAssemblyTests
{
    [Fact]
    public void Core_has_no_reference_to_Godot()
    {
        var references = AssemblyMarker.Assembly.GetReferencedAssemblies();

        Assert.DoesNotContain(references, r => r.Name!.StartsWith("Godot", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Core_targets_net9()
    {
        var target = AssemblyMarker.Assembly.GetCustomAttribute<System.Runtime.Versioning.TargetFrameworkAttribute>();

        Assert.Equal(".NETCoreApp,Version=v9.0", target?.FrameworkName);
    }
}
