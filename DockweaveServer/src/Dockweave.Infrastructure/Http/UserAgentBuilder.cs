using Dockweave.Application.Settings;

namespace Dockweave.Infrastructure.Http;

public static class UserAgentBuilder
{
    public static string Build(ProjectSettings project)
    {
        return $"{project.Name}/1.0 (local-dev; road-routing)";
    }
}
