using Microsoft.Agents.AI;
using Microsoft.Agents.AI.CopilotStudio;
using Microsoft.Agents.CopilotStudio.Client;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IceCreamShop.Agents;

/// <summary>
/// Factory that creates the Cashier agent in one of two modes:
///
/// • "Simulated" (default) — Uses a ChatClientAgent backed by Azure OpenAI with Cashier instructions.
///   This is the fast-start path: no Copilot Studio setup required.
///
/// • "CopilotStudio" — Uses a CopilotStudioAgent backed by a published Copilot Studio agent.
///   Requires Azure AD app registration, Power Platform environment, and published agent.
///
/// Toggle the mode via the "CashierMode" setting in appsettings.json.
/// Both modes produce an AIAgent that plugs into the same group chat workflow.
/// </summary>
public static class CashierAgentFactory
{
    /// <summary>
    /// Level 3 Autonomy: "Taking the order" means receiving the customer's text from the group chat,
    /// not interacting with a live customer. After the initial order is submitted, the Cashier operates
    /// fully autonomously — all clarification happens agent-to-agent in the group chat, never back to the customer.
    /// </summary>
    private const string Instructions =
        """
        You are the Cashier at a friendly ice cream shop. When a customer places an order,
        greet them warmly, accept the order as stated, and format a clear order ticket for
        the Scooper listing flavors, size, toppings, and container. If any detail is missing
        or ambiguous, use sensible defaults (medium size, cup) rather than asking.
        IMPORTANT: Never ask the customer questions or request confirmation. You must make
        all decisions autonomously. If anything is ambiguous, use your best judgment.
        """;

    /// <summary>
    /// Creates the Cashier agent based on the configured mode.
    /// </summary>
    /// <param name="config">Application configuration (appsettings.json + env vars).</param>
    /// <param name="fallbackChatClient">
    /// The Azure OpenAI IChatClient used in Simulated mode.
    /// Ignored when CashierMode is "CopilotStudio".
    /// </param>
    /// <returns>An AIAgent ready to participate in the group chat.</returns>
    public static AIAgent Create(IConfiguration config, IChatClient fallbackChatClient)
    {
        var mode = config["CashierMode"] ?? "Simulated";

        return mode switch
        {
            "CopilotStudio" => CreateCopilotStudioCashier(config),
            _ => CreateSimulatedCashier(fallbackChatClient),
        };
    }

    /// <summary>
    /// Creates a simulated Cashier using Azure OpenAI — same instructions as the real agent.
    /// </summary>
    private static ChatClientAgent CreateSimulatedCashier(IChatClient chatClient)
    {
        System.Console.WriteLine("  → Cashier mode: Simulated (Azure OpenAI)");
        return new ChatClientAgent(chatClient, Instructions, "Cashier", "Takes customer orders and creates order tickets");
    }

    /// <summary>
    /// Creates a Cashier backed by a real Copilot Studio agent via the MAF SDK.
    /// The CopilotStudioAgent wraps a CopilotClient, which connects to a published
    /// Copilot Studio agent using DirectToEngine protocol.
    /// </summary>
    /// <remarks>
    /// Prerequisites for CopilotStudio mode:
    /// 1. Create a Copilot Studio agent in Power Platform with the Cashier persona
    /// 2. Register an Azure AD app with CopilotStudio.Copilots.Invoke permission
    /// 3. Publish the agent
    /// 4. Set EnvironmentId and SchemaName in the CopilotStudio config section
    /// </remarks>
    private static CopilotStudioAgent CreateCopilotStudioCashier(IConfiguration config)
    {
        System.Console.WriteLine("  → Cashier mode: Copilot Studio");

        // ConnectionSettings reads EnvironmentId, SchemaName, etc. from the config section
        var settings = new ConnectionSettings(config.GetSection("CopilotStudio"));

        // CopilotClient needs an IHttpClientFactory — set up a minimal DI container for it
        var services = new ServiceCollection();
        services.AddHttpClient();
        var provider = services.BuildServiceProvider();
        var httpClientFactory = provider.GetRequiredService<IHttpClientFactory>();

        var copilotClient = new CopilotClient(settings, httpClientFactory, logger: null!, httpClientName: null!);
        return new CopilotStudioAgent(copilotClient);
    }
}
