namespace IceCreamShop.Console;

/// <summary>
/// Provides color-coded console output for each agent in the ice cream shop workflow.
/// Each agent gets a distinct color so the group chat dialogue is easy to follow.
/// </summary>
public static class ColorConsole
{
    private static readonly Dictionary<string, ConsoleColor> AgentColors = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Cashier"] = ConsoleColor.Cyan,
        ["Scooper"] = ConsoleColor.Yellow,
        ["ShopManager"] = ConsoleColor.Green,
    };

    /// <summary>
    /// Writes a header line announcing which agent is speaking.
    /// </summary>
    public static void WriteAgentHeader(string agentName)
    {
        var color = AgentColors.GetValueOrDefault(agentName, ConsoleColor.Gray);
        var saved = System.Console.ForegroundColor;
        System.Console.ForegroundColor = color;
        System.Console.WriteLine($"\n🗣️  [{agentName}]");
        System.Console.ForegroundColor = saved;
    }

    /// <summary>
    /// Writes streaming text from an agent in that agent's color.
    /// </summary>
    public static void WriteAgentText(string agentName, string text)
    {
        var color = AgentColors.GetValueOrDefault(agentName, ConsoleColor.Gray);
        var saved = System.Console.ForegroundColor;
        System.Console.ForegroundColor = color;
        System.Console.Write(text);
        System.Console.ForegroundColor = saved;
    }

    /// <summary>
    /// Writes customer-facing text in white.
    /// </summary>
    public static void WriteCustomer(string text)
    {
        var saved = System.Console.ForegroundColor;
        System.Console.ForegroundColor = ConsoleColor.White;
        System.Console.WriteLine(text);
        System.Console.ForegroundColor = saved;
    }

    /// <summary>
    /// Writes system/status messages in red.
    /// </summary>
    public static void WriteSystem(string text)
    {
        var saved = System.Console.ForegroundColor;
        System.Console.ForegroundColor = ConsoleColor.Red;
        System.Console.WriteLine(text);
        System.Console.ForegroundColor = saved;
    }

    /// <summary>
    /// Writes an error message in red.
    /// </summary>
    public static void WriteError(string text)
    {
        var saved = System.Console.ForegroundColor;
        System.Console.ForegroundColor = ConsoleColor.Red;
        System.Console.Error.WriteLine($"❌ {text}");
        System.Console.ForegroundColor = saved;
    }
}
