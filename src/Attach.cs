using System.Diagnostics;

namespace RainbowSixSiegeCheat.Loader;

internal static class Attach
{
    private const string Process = "rainbow";

    internal static bool Probe() => Process.GetProcessesByName(Process).Length > 0;
    internal static void Hold() { /* overlay host loop lives here */ }
}
