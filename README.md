# MAF Group Chat with Copilot Studio

A proof-of-concept demonstrating **Copilot Studio agents participating in Microsoft Agent Framework (MAF) SDK group chat orchestration** alongside pro-code agents, achieving Level 3 autonomy (agents collaborate and hand off work autonomously after initial human input).

## What This PoC Proves

This project implements an ice cream shop scenario where:
- A **Cashier** (Copilot Studio agent OR simulated with Azure OpenAI) takes a customer's order
- A **Scooper** (MAF pro-code agent) prepares the order
- A **ShopManager** (MAF pro-code agent) performs quality checks and delivers the order

The three agents exchange messages through a shared group chat context, demonstrating:
1. **Mixed autonomy:** A low-code Copilot Studio agent working seamlessly with pro-code agents
2. **Sequential workflow:** Agents hand off work with full conversation history visible to all
3. **Level 3 autonomy:** All collaboration happens autonomously after a single customer input

## Quick Start

### Prerequisites
- **.NET 9 SDK** — [Download here](https://dotnet.microsoft.com/download/dotnet/9.0)
- **Azure OpenAI resource** — with a `gpt-4o-mini` deployment (for Cashier simulation)
- **Azure CLI** — for authentication (`az login`)
- *(Optional)* **Copilot Studio access** — if you want to use a real Copilot Studio agent instead of simulation

### Setup (5 minutes)

1. **Clone the repository:**
   ```bash
   git clone https://github.com/your-org/MAFGroupChatWithCopilotStudio.git
   cd MAFGroupChatWithCopilotStudio
   ```

2. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

3. **Configure Azure OpenAI:**
   Copy `src/IceCreamShop/appsettings.template.json` to `src/IceCreamShop/appsettings.json` and fill in your values:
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
   - `Endpoint`: Your Azure OpenAI resource URL
   - `DeploymentName`: Name of your GPT-4o mini deployment
   - `CashierMode`: Set to `"Simulated"` for the default mode (no Copilot Studio needed)

4. **Authenticate with Azure:**
   ```bash
   az login
   ```

5. **Run the application:**
   ```bash
   cd src/IceCreamShop
   dotnet run
   ```

### Expected Output

You'll see color-coded agent dialogue:
```
🛒 Welcome to the Ice Cream Shop!
👤 Customer: I'd like 2 scoops of vanilla with sprinkles, please.

[Cashier - CYAN]
> Great! I'd like to confirm your order...
> 
> **Order Ticket:**
> - Flavor: Vanilla (2 scoops)
> - Toppings: Sprinkles
> - Size: Regular

[Scooper - YELLOW]
> I'm preparing your order now...
> Adding 2 scoops of vanilla ice cream
> Adding sprinkles on top
> Ready for quality check!

[ShopManager - GREEN]
> Perfect! Order looks great!
> Here's your delicious ice cream 🍦
> Enjoy!
```

## Architecture Overview

See [docs/architecture.md](docs/architecture.md) for a detailed explanation of:
- The group chat pattern and how agents communicate
- How the dual-mode Cashier works (Simulated vs. Copilot Studio)
- Level 3 autonomy explained

## Switching Between Modes

### Simulated Mode (Default)
The Cashier uses Azure OpenAI directly. Perfect for quick testing.

**Setup:** Set `"CashierMode": "Simulated"` in `appsettings.json`. No Copilot Studio resources needed.

### Copilot Studio Mode
The Cashier is a real Copilot Studio agent running in your Power Platform environment.

**Setup:** 
1. Create a Copilot Studio agent (see [docs/copilot-studio-setup.md](docs/copilot-studio-setup.md))
2. Set `"CashierMode": "CopilotStudio"` in `appsettings.json`
3. Configure `EnvironmentId` and `AgentId`

No code changes required — just flip the config flag.

## Documentation

- **[Getting Started](docs/getting-started.md)** — Step-by-step setup with troubleshooting
- **[Copilot Studio Setup](docs/copilot-studio-setup.md)** — How to create and publish a Copilot Studio agent
- **[Architecture](docs/architecture.md)** — Deep dive into the group chat pattern and integration design

## Project Structure

```
src/IceCreamShop/
├── Program.cs                    # Entry point, DI, orchestration
├── appsettings.json             # Config (gitignored)
├── appsettings.template.json    # Config template
├── Agents/
│   ├── CashierAgentFactory.cs   # Creates Simulated or CopilotStudio cashier
│   ├── ScooperAgent.cs          # Scooper agent setup
│   └── ShopManagerAgent.cs      # ShopManager agent setup
├── Orchestration/
│   └── IceCreamShopManager.cs   # Custom group chat orchestration
└── Console/
    └── ColorConsole.cs          # Color-coded output
```

## Technology Stack

- **Framework:** .NET 9 with C# top-level statements
- **Agent Orchestration:** Microsoft.Agents.AI, Microsoft.Agents.AI.Workflows
- **Copilot Studio Integration:** Microsoft.Agents.AI.CopilotStudio
- **LLM:** Azure OpenAI (gpt-4o-mini)
- **Authentication:** Azure.Identity (Azure CLI)

## Contributing

This is a PoC managed by Georgia Nelson and the team at MAF. For changes or issues, please reach out.

## License

[Your License Here]
