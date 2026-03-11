# Architecture of the MAF Group Chat + Copilot Studio PoC

This document explains the design and orchestration pattern that makes this PoC work.

## What We're Building

A **group chat orchestration** where three agents collaborate to fulfill a customer's ice cream order:

1. **Cashier** (Copilot Studio agent OR simulated) — Takes the customer's order and confirms details
2. **Scooper** (MAF pro-code agent) — Prepares the ice cream according to the order
3. **ShopManager** (MAF pro-code agent) — Performs quality checks and delivers to the customer

All agents see the **full conversation history**. They exchange messages sequentially, and no agent speaks until it's their turn. This is **Level 3 autonomy**: after the customer provides an order, all three agents collaborate without further human input.

---

## The Group Chat Pattern

### How It Works

```
┌─────────────────────────────────────────────────────────────────┐
│                                                                 │
│                     CUSTOMER INPUT                              │
│              "I'd like 2 scoops of vanilla                       │
│              with sprinkles, please."                            │
│                                                                 │
│                            ↓                                     │
│                                                                 │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │        GROUP CHAT (Shared Conversation History)          │  │
│  │                                                          │  │
│  │  [Customer]: "I'd like 2 scoops of vanilla..."           │  │
│  │  [Cashier]:  "Great! Confirming your order...            │  │
│  │             **ORDER TICKET**..."                         │  │
│  │  [Scooper]:  "Got it! Preparing..."                      │  │
│  │  [Manager]:  "Perfect! Here's your ice cream!"           │  │
│  │                                                          │  │
│  │  ✓ All agents see the full history                       │  │
│  │  ✓ Each agent responds to the latest context             │  │
│  │  ✓ No agent "forgets" what was said before               │  │
│  └──────────────────────────────────────────────────────────┘  │
│                            ↓                                     │
│                    COLOR-CODED CONSOLE OUTPUT                   │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

### Agent Communication Flow

```
Round 1: Customer Provides Order
    └─→ Customer Input: "I'd like 2 scoops of vanilla with sprinkles"

Round 2: Cashier Speaks
    └─→ Cashier receives full history (customer message)
    └─→ Cashier responds with order confirmation
    └─→ Chat history updated with Cashier's response

Round 3: Scooper Speaks
    └─→ Scooper receives full history (customer message + Cashier response)
    └─→ Scooper responds with preparation details
    └─→ Chat history updated with Scooper's response

Round 4: ShopManager Speaks
    └─→ ShopManager receives full history (customer + Cashier + Scooper)
    └─→ ShopManager responds with quality check and delivery
    └─→ Chat history updated with ShopManager's response
    └─→ Workflow terminates (or loops if ShopManager sends back to Scooper)
```

### Key Design Principles

1. **Shared Context:** All agents see the entire conversation, not just the last message
2. **Sequential Speaking:** Agents take turns in a predictable order (custom manager logic)
3. **No Central Coordinator:** The group chat manager orchestrates automatically; no explicit code coordination needed
4. **Stateless Agents:** Each agent's instructions are clear and independent; they don't need to "know" the workflow

---

## How Agents Are Created

### MAF SDK Agent Pattern

Every agent is an `AIAgent` or `ChatClientAgent`:

```csharp
ChatClientAgent agent = new ChatClientAgent(
    chatClient: <some IChatClient>,
    instructions: "You are the Cashier...",
    name: "Cashier",
    description: "Takes customer orders"
);
```

**Components:**
- **chatClient** — A provider (Azure OpenAI, Copilot Studio, etc.) implementing the `IChatClient` interface
- **instructions** — The system prompt defining the agent's role
- **name** — Display name for logging and conversation
- **description** — Brief role description

### Three Agent Implementations

#### 1. Simulated Cashier (Default)
```csharp
var azureOpenAIClient = new AzureOpenAIClient(
    endpoint: new Uri("https://my-resource.openai.azure.com/"),
    credential: new AzureCliCredential()
);

var chatClient = azureOpenAIClient.GetChatClient("gpt-4o-mini");

var cashierAgent = new ChatClientAgent(
    chatClient: chatClient,
    instructions: "You are the Cashier...",
    name: "Cashier",
    description: "Takes customer orders"
);
```

**Why this works:**
- Uses Azure OpenAI directly (no Copilot Studio dependency)
- Same `ChatClientAgent` interface as other agents
- Can be swapped for a real Copilot Studio agent with a config change

#### 2. Copilot Studio Cashier (Opt-in)
```csharp
var copilotClient = new CopilotStudioChatClient(
    environmentId: "<your-environment-id>",
    agentIdentifier: "<your-agent-id>",
    credential: new AzureCliCredential()
);

var cashierAgent = new ChatClientAgent(
    chatClient: copilotClient,
    instructions: "You are the Cashier...",
    name: "Cashier",
    description: "Takes customer orders"
);
```

**Why this works:**
- `CopilotStudioChatClient` implements `IChatClient`
- Plugs into `ChatClientAgent` with no orchestration changes
- The Copilot Studio agent runs in Power Platform; results stream back to the chat

#### 3. Scooper & ShopManager (Pro-code Agents)
```csharp
var chatClient = new AzureOpenAIClient(...).GetChatClient("gpt-4o-mini");

var scooperAgent = new ChatClientAgent(
    chatClient: chatClient,
    instructions: "You are the Scooper...",
    name: "Scooper",
    description: "Prepares the ice cream order"
);
```

Same pattern: `ChatClientAgent` backed by Azure OpenAI with specific instructions.

---

## Group Chat Orchestration

### Building the Group Chat

```csharp
var workflow = AgentWorkflowBuilder
    .CreateGroupChatBuilderWith(agents =>
        new RoundRobinGroupChatManager(agents) { MaximumIterationCount = 6 }
    )
    .AddParticipants(cashierAgent, scooperAgent, shopManagerAgent)
    .Build();
```

**Components:**
- **AgentWorkflowBuilder** — Fluent API to construct the orchestration
- **RoundRobinGroupChatManager** — Selects speakers in a round-robin order (Cashier → Scooper → ShopManager → repeat)
- **MaximumIterationCount** — Prevents infinite loops (max 6 rounds)
- **AddParticipants** — Registers the three agents
- **.Build()** — Compiles the workflow

### Executing the Workflow with Streaming

```csharp
var messages = new List<ChatMessage>
{
    new ChatMessage(ChatRole.User, "I'd like 2 scoops of vanilla with sprinkles, please.")
};

await foreach (var agentEvent in InProcessExecution.StreamAsync(workflow, messages))
{
    if (agentEvent is AgentResponseUpdateEvent responseEvent)
    {
        Console.ForegroundColor = GetColorForAgent(responseEvent.AgentName);
        Console.WriteLine($"[{responseEvent.AgentName}]: {responseEvent.Delta}");
        Console.ResetColor();
    }
}
```

**Streaming events provide:**
- Real-time agent responses (delta updates)
- Agent name and timing
- Full conversation context at each step

### Custom Group Chat Manager (Optional Advanced)

For the ice cream shop, we can extend `RoundRobinGroupChatManager` with workflow-aware logic:

```csharp
public class IceCreamShopManager : RoundRobinGroupChatManager
{
    public override async Task<(IChatClient, ChatMessage?)> SelectNextSpeakerAsync(
        IReadOnlyList<IChatClient> agents,
        IReadOnlyList<ChatMessage> history)
    {
        // Example: If ShopManager says "rejected", loop back to Scooper for fixes
        var lastMessage = history.Last();
        if (lastMessage.Content?.Contains("rejected") == true && CurrentRound > 2)
        {
            return (agents[1], null); // Back to Scooper
        }

        // Otherwise, use round-robin
        return await base.SelectNextSpeakerAsync(agents, history);
    }
}
```

This allows domain-specific logic: quality checks, retries, conditional routing, etc.

---

## Dual-Mode Design (Simulated vs. Copilot Studio)

### Why Two Modes?

| Aspect | Simulated | Copilot Studio |
|--------|-----------|-----------------|
| **Setup** | Fast (just Azure OpenAI) | Complex (Power Platform, AAD, publishing) |
| **Network** | Direct to Azure OpenAI | Via Copilot Studio service |
| **Cost** | Pay-per-call (Azure OpenAI) | Included in Copilot Studio license |
| **Customization** | Full control via instructions | GUI-based in Power Platform |
| **Real-world** | Proof of concept | Production-ready |

### Switching Modes (No Code Change)

**appsettings.json:**
```json
{
  "CashierMode": "Simulated"
}
```

**CashierAgentFactory.cs:**
```csharp
public static ChatClientAgent CreateCashier(IConfiguration config, IChatClient fallbackClient)
{
    var mode = config["CashierMode"] ?? "Simulated";

    IChatClient chatClient = mode switch
    {
        "CopilotStudio" => new CopilotStudioChatClient(
            environmentId: config["CopilotStudio:EnvironmentId"]!,
            agentIdentifier: config["CopilotStudio:AgentId"]!,
            credential: new AzureCliCredential()),
        _ => fallbackClient  // Simulated: uses Azure OpenAI
    };

    return new ChatClientAgent(chatClient,
        instructions: CashierInstructions,
        name: "Cashier",
        description: "Takes customer orders");
}
```

**The result:** Same orchestration logic, different underlying provider.

---

## Level 3 Autonomy Explained

**Autonomy Levels (Microsoft definition):**
- **Level 1** — Agent receives direct instruction (human in the loop)
- **Level 2** — Agent executes pre-defined workflow (guided by human)
- **Level 3** — Agents collaborate autonomously (handoff without human input)

### How This PoC Achieves Level 3

1. **Single Human Input:** Customer provides one order via console
2. **Autonomous Collaboration:**
   - Cashier reads the order and responds
   - Scooper reads Cashier's ticket and responds
   - ShopManager reads both prior messages and responds
3. **No Further Human Intervention:** The workflow completes without asking for more input
4. **Shared Context:** All agents see the full history, so decisions are informed
5. **Optional Feedback Loop:** ShopManager can send back to Scooper (e.g., "fix the toppings"), demonstrating autonomous error handling

### Evidence of Level 3 in the Code

```csharp
// Step 1: Single customer input
var messages = new List<ChatMessage>
{
    new ChatMessage(ChatRole.User, "Order: 2 scoops vanilla with sprinkles")
};

// Step 2: Workflow runs to completion autonomously
await foreach (var agentEvent in InProcessExecution.StreamAsync(workflow, messages))
{
    // Agents respond to each other; no human input needed
    Console.WriteLine($"[{agentEvent.AgentName}]: {agentEvent.Delta}");
}

// Step 3: No intervention required; workflow exits naturally
```

---

## Configuration and Extensibility

### appsettings.json Structure

```json
{
  "AzureOpenAI": {
    "Endpoint": "https://<your-resource>.openai.azure.com/",
    "DeploymentName": "gpt-4o-mini",
    "AuthMethod": "AzureCli"
  },
  "CopilotStudio": {
    "EnvironmentId": "<your-environment-id>",
    "AgentId": "<your-copilot-agent-id>"
  },
  "CashierMode": "Simulated"
}
```

### Extending the Workflow

**Add a new agent:**
```csharp
var newAgent = new ChatClientAgent(chatClient, instructions, name, description);
var workflow = AgentWorkflowBuilder
    .CreateGroupChatBuilderWith(agents =>
        new RoundRobinGroupChatManager(agents) { MaximumIterationCount = 8 })
    .AddParticipants(cashierAgent, scooperAgent, shopManagerAgent, newAgent)
    .Build();
```

**Change agent order:**
Create a custom manager class that overrides `SelectNextSpeakerAsync` with your ordering logic.

**Add termination conditions:**
Override the manager's `ShouldTerminateAsync` method to detect when the workflow should stop.

---

## Project Structure Summary

```
src/IceCreamShop/
├── Program.cs                    # Main entry: DI, config, workflow execution
├── appsettings.json             # Azure OpenAI & Copilot Studio config
│
├── Agents/
│   ├── CashierAgentFactory.cs   # Dual-mode factory (Simulated or CPS)
│   ├── ScooperAgent.cs          # Scooper setup
│   └── ShopManagerAgent.cs      # ShopManager setup
│
├── Orchestration/
│   └── IceCreamShopManager.cs   # Custom group chat manager (if used)
│
└── Console/
    └── ColorConsole.cs          # Color-coded output helper
```

---

## Key Takeaways

1. **Microsoft Agent Framework (MAF) SDK** provides `AgentWorkflowBuilder` and `ChatClientAgent` for building group chats
2. **IChatClient abstraction** lets any LLM provider (Azure OpenAI, Copilot Studio, etc.) plug in interchangeably
3. **Copilot Studio integration** is seamless: `CopilotStudioChatClient` implements `IChatClient` and works in the same orchestration as pro-code agents
4. **Simulated mode** proves the pattern without Copilot Studio complexity; real mode switches with a config flag
5. **Full conversation history** shared among agents enables Level 3 autonomy and informed decision-making
6. **Custom managers** allow workflow logic (retries, quality gates, routing) beyond round-robin

This architecture demonstrates that **Copilot Studio agents can be first-class participants in complex orchestrations**, not just standalone chatbots.

---

## Further Reading

- [Microsoft Agent Framework Documentation](https://github.com/microsoft/agent-framework)
- [Copilot Studio Developer Docs](https://learn.microsoft.com/en-us/power-virtual-agents/fundamentals-get-started)
- [Azure OpenAI API Reference](https://learn.microsoft.com/en-us/azure/cognitive-services/openai/reference)
- [IChatClient Abstraction (Microsoft.Extensions.AI)](https://github.com/dotnet/extensions/tree/main/src/Libraries/Microsoft.Extensions.AI)
