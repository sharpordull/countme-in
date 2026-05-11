using Dalamud.Game.Chat;
using Dalamud.Game.Command;
using Dalamud.Game.Text;
using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Interface.Windowing;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using SamplePlugin.Windows;

namespace SamplePlugin;

public sealed class Plugin : IDalamudPlugin
{
    [PluginService]
    internal static IDalamudPluginInterface pluginInterface { get; private set; } = null!;

    [PluginService]
    internal static ICommandManager commandManager { get; private set; } = null!;

    [PluginService]
    internal static IChatGui chatGui { get; private set; } = null!;

    [PluginService]
    internal static IPluginLog log { get; private set; } = null!;

    private const string CommandName = "/petcount";

    public Configuration Configuration { get; init; }

    public readonly WindowSystem WindowSystem = new("PetCounter");

    private MainWindow mainWindow { get; init; }

    public Plugin()
    {
        Configuration =
            pluginInterface.GetPluginConfig() as Configuration
            ?? new Configuration();

        Configuration.Initialize(pluginInterface);

        mainWindow = new MainWindow(this);

        WindowSystem.AddWindow(mainWindow);

        commandManager.AddHandler(CommandName, new CommandInfo(OnCommand)
        {
            HelpMessage = "Shows pet counts"
        });

        pluginInterface.UiBuilder.Draw += WindowSystem.Draw;
        pluginInterface.UiBuilder.OpenMainUi += ToggleMainUi;

        chatGui.ChatMessage += OnChatMessage;

        log.Information("PetCounter loaded");
    }

    public void Dispose()
    {
        pluginInterface.UiBuilder.Draw -= WindowSystem.Draw;
        pluginInterface.UiBuilder.OpenMainUi -= ToggleMainUi;

        chatGui.ChatMessage -= OnChatMessage;

        WindowSystem.RemoveAllWindows();

        mainWindow.Dispose();

        commandManager.RemoveHandler(CommandName);
    }

    private void OnCommand(string command, string args)
    {
        mainWindow.Toggle();
    }

    public void ToggleMainUi()
    {
        mainWindow.Toggle();
    }

    private void OnChatMessage(IChatMessage message)
    {
        string msg = message.Message.TextValue.ToLower();

        // Detect /pet emote text
        if (!msg.Contains("pets"))
            return;

        if (!msg.Contains("you"))
            return;

        string senderName = message.Sender.TextValue;

        if (string.IsNullOrWhiteSpace(senderName))
            return;

        if (!Configuration.PetCounts.ContainsKey(senderName))
        {
            Configuration.PetCounts[senderName] = 0;
        }

        Configuration.PetCounts[senderName]++;

        Configuration.Save();

        chatGui.Print(
            $"{senderName} has pet you " +
            $"{Configuration.PetCounts[senderName]} times!");
    }
}
