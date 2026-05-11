using Dalamud.Interface.Windowing;
using System;
using System.Linq;
using System.Numerics;

namespace SamplePlugin.Windows;

public class MainWindow : Window, IDisposable
{
    private readonly Plugin plugin;

    public MainWindow(Plugin plugin)
        : base("Pet Counter")
    {
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(300, 200),
            MaximumSize = new Vector2(1000, 1000)
        };

        this.plugin = plugin;
    }

    public void Dispose()
    {
    }

    public override void Draw()
    {
        Dalamud.Bindings.ImGui.ImGui.Text("Players who have pet you:");

        Dalamud.Bindings.ImGui.ImGui.Separator();

        foreach (var entry in plugin.Configuration.PetCounts
                     .OrderByDescending(x => x.Value))
        {
            Dalamud.Bindings.ImGui.ImGui.Text(
                $"{entry.Key}: {entry.Value}");
        }

        if (Dalamud.Bindings.ImGui.ImGui.Button("Reset Counts"))
        {
            plugin.Configuration.PetCounts.Clear();
            plugin.Configuration.Save();
        }
    }
}
