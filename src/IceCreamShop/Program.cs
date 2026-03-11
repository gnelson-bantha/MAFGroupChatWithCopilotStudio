// =============================================================================
// Ice Cream Shop PoC — MAF Group Chat with Copilot Studio
//
// Demonstrates a Copilot Studio agent participating in a Microsoft Agent
// Framework SDK group chat alongside pro-code agents (Level 3 autonomy).
//
// Workflow: Customer → Cashier → Scooper → ShopManager → Customer
// =============================================================================

using Azure.AI.OpenAI;
using Azure.Identity;
using IceCreamShop.Agents;
using IceCreamShop.Console;
using IceCreamShop.Orchestration;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;

// ── 1. Load configuration ───────────────────────────────────────────────────
// Override chain: appsettings.json → appsettings.{env}.json → env vars (last wins)
var env = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";
var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: false)
    .AddEnvironmentVariables()
    .Build();

// ── 2. Create Azure OpenAI IChatClient ──────────────────────────────────────
// AzureCliCredential uses your `az login` session — no secrets in config.
var endpoint = new Uri(config["AzureOpenAI:Endpoint"]!);
var deploymentName = config["AzureOpenAI:DeploymentName"] ?? "gpt-4o-mini";
var credential = new AzureCliCredential();
IChatClient openAIChatClient = new AzureOpenAIClient(endpoint, credential)
    .GetChatClient(deploymentName)
    .AsIChatClient();

// ── 3. Create agents ────────────────────────────────────────────────────────
ColorConsole.WriteSystem("🍦 Ice Cream Shop — MAF Group Chat PoC");
ColorConsole.WriteSystem("Setting up agents...");

// Cashier: Simulated (Azure OpenAI) or CopilotStudio — controlled by CashierMode config
AIAgent cashier = CashierAgentFactory.Create(config, openAIChatClient);

// Scooper and ShopManager are always pro-code agents backed by Azure OpenAI
ChatClientAgent scooper = ScooperAgent.Create(openAIChatClient);
ChatClientAgent shopManager = ShopManagerAgent.Create(openAIChatClient);

ColorConsole.WriteSystem("Agents ready: Cashier, Scooper, ShopManager\n");

// ── 4. Build group chat workflow ────────────────────────────────────────────
// AgentWorkflowBuilder wires agents into a group chat with our custom manager.
// The IceCreamShopManager controls speaker order (Cashier → Scooper → ShopManager)
// and terminates after one complete round.
var workflow = AgentWorkflowBuilder
    .CreateGroupChatBuilderWith(agents => IceCreamShopManager.Create(agents))
    .AddParticipants([cashier, scooper, shopManager])
    .WithName("Ice Cream Shop Workflow")
    .WithDescription("Three agents collaborate to take, prepare, and verify an ice cream order.")
    .Build();

// ── 5. Prompt the customer for their order ──────────────────────────────────
ColorConsole.WriteCustomer("🧑 What would you like to order?");
System.Console.Write("> ");
var customerOrder = System.Console.ReadLine();

if (string.IsNullOrWhiteSpace(customerOrder))
{
    customerOrder = "I'd like two scoops of chocolate in a waffle cone with sprinkles, please!";
    ColorConsole.WriteSystem($"(Using default order: \"{customerOrder}\")");
}

// ── 6. Execute workflow with streaming ──────────────────────────────────────
ColorConsole.WriteSystem("\n━━━ Order Processing Started ━━━\n");

var messages = new List<ChatMessage> { new(ChatRole.User, customerOrder) };

// InProcessExecution.RunStreamingAsync starts the workflow and returns a StreamingRun.
// We then send a TurnToken to trigger agent processing (required by the SDK).
await using StreamingRun run = await InProcessExecution.RunStreamingAsync(workflow, messages);
await run.TrySendMessageAsync(new TurnToken(emitEvents: true));

// ── 7. Stream color-coded output per agent ──────────────────────────────────
string? lastAgentId = null;

await foreach (WorkflowEvent evt in run.WatchStreamAsync())
{
    if (evt is AgentResponseUpdateEvent updateEvt)
    {
        // Streaming chunk from an agent — display incrementally in the agent's color.
        // ExecutorId maps to the agent's name as registered in the workflow.
        var agentId = updateEvt.ExecutorId;

        if (agentId != lastAgentId)
        {
            lastAgentId = agentId;
            ColorConsole.WriteAgentHeader(agentId);
        }

        ColorConsole.WriteAgentText(agentId, updateEvt.Update?.Text ?? "");
    }
    else if (evt is WorkflowOutputEvent)
    {
        // ── 8. Final output — workflow complete ─────────────────────────────
        System.Console.WriteLine();
        ColorConsole.WriteSystem("\n━━━ Order Complete! ━━━");
    }
}

ColorConsole.WriteSystem("\nThank you for visiting the Ice Cream Shop! 🍦");
