using Aurora.Features;
using Godot;

namespace AuroraHomestead.Core;

public static class Entry
{
    public static void OnStandaloneLoad() => PanelHost.Start("Homestead", Key.F7);
}
