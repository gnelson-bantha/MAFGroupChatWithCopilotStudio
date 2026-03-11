# Getting Started with MAF Group Chat + Copilot Studio PoC

This guide walks you through setting up the project from scratch.

## Prerequisites

### Required
- **.NET 9 SDK** — [Download](https://dotnet.microsoft.com/download/dotnet/9.0). Verify with `dotnet --version`.
- **Azure OpenAI resource** — An Azure subscription with an OpenAI resource deployed in a supported region (e.g., East US, UK South).
  - Model: `gpt-4o-mini` deployment (recommended for cost and latency)
  - Note the resource name (e.g., `my-openai-resource`) and deployment name
- **Azure CLI** — [Download](https://learn.microsoft.com/en-us/cli/azure/install-azure-cli). Verify with `az --version`.

### Optional
- **Copilot Studio environment** — If you want to test with a real Copilot Studio agent instead of simulation. See [copilot-studio-setup.md](copilot-studio-setup.md) for details.

## Step 1: Clone and Restore

```bash
# Clone the repository
git clone https://github.com/your-org/MAFGroupChatWithCopilotStudio.git
cd MAFGroupChatWithCopilotStudio

# Restore NuGet packages
dotnet restore
```

This downloads:
- Microsoft.Agents.AI (MAF SDK core)
- Microsoft.Agents.AI.Workflows (group chat orchestration)
- Microsoft.Agents.AI.CopilotStudio (Copilot Studio integration)
- Azure.AI.OpenAI (Azure OpenAI client)
- Azure.Identity (Azure authentication)

## Step 2: Configure Azure OpenAI

1. **Create appsettings.json:**
   ```bash
   cd src/IceCreamShop
   cp appsettings.template.json appsettings.json
   ```

2. **Edit appsettings.json** with your Azure OpenAI details:
   ```json
   {
     "AzureOpenAI": {
       "Endpoint": "https://my-openai-resource.openai.azure.com/",
       "DeploymentName": "gpt-4o-mini",
       "AuthMethod": "AzureCli"
     },
     "CopilotStudio": {
       "EnvironmentId": "",
       "AgentId": ""
     },
     "CashierMode": "Simulated"
   }
   ```

   - **Endpoint**: Your Azure OpenAI resource URL (find in Azure Portal > OpenAI resource > Endpoints)
   - **DeploymentName**: The name of your GPT-4o mini deployment (find in Azure Portal > OpenAI resource > Model deployments)
   - **CashierMode**: Leave as `"Simulated"` for now. (Change to `"CopilotStudio"` only if you've set up Copilot Studio — see [copilot-studio-setup.md](copilot-studio-setup.md))

3. **⚠️ Do NOT commit appsettings.json to Git** — it contains secrets. The file is already in `.gitignore`.

## Step 3: Authenticate with Azure

The application uses Azure CLI for authentication (`AzureCliCredential`).

```bash
az login
```

This opens a browser to authenticate. You'll see:
```
You have logged in. Now let us find all the subscriptions for your account.
```

Choose the subscription that contains your Azure OpenAI resource.

## Step 4: Run the Application

```bash
cd src/IceCreamShop
dotnet run
```

### Expected Console Output

When the app starts, you'll see:

```
🛒 Welcome to the Ice Cream Shop!
------------------------------------
👤 Customer: Please enter your order:
```

**Enter a sample order:**
```
I'd like 2 scoops of vanilla with sprinkles, please.
```

**You'll then see color-coded agent output:**

```
[Cashier - CYAN]
Great! I'd like to confirm your order:
- Flavor: Vanilla
- Quantity: 2 scoops
- Toppings: Sprinkles

Is that correct?

[Scooper - YELLOW]
Got it! Preparing the order now...
- Scooping 2 scoops of vanilla ice cream
- Adding sprinkles on top
- Placing in a cup

Your ice cream is ready!

[ShopManager - GREEN]
Perfect! Let me verify...
✓ Order matches the ticket
✓ Toppings applied correctly
✓ Quality looks great!

Here's your delicious ice cream! 🍦
Enjoy!
```

**Color Scheme:**
- **CYAN** = Cashier (taking the order)
- **YELLOW** = Scooper (preparing the order)
- **GREEN** = ShopManager (quality check & delivery)
- **WHITE** = Customer input / System messages
- **RED** = Errors

## Troubleshooting

### "azure.openai.com 404"
**Error:** 
```
System.Net.Http.HttpRequestException: Response status code does not indicate success: 404 (Not Found).
```

**Cause:** Wrong `Endpoint` or `DeploymentName` in appsettings.json.

**Fix:** 
1. Go to Azure Portal → Your OpenAI resource → "Keys and Endpoint"
2. Copy the full endpoint (e.g., `https://my-resource.openai.azure.com/`)
3. Go to "Model deployments" and verify the deployment name (default is often `gpt-4o-mini` or similar)
4. Update appsettings.json

### "Access denied" or "InvalidAuthenticationToken"
**Error:**
```
Azure.Identity.AuthenticationFailedException: SharedTokenCacheCredential authentication failed.
```

**Cause:** Not authenticated with Azure CLI, or authenticated to the wrong subscription.

**Fix:**
```bash
az login
az account set --subscription <your-subscription-id>
```

Verify with:
```bash
az account show
```

### "EnvironmentId or AgentId not configured"
**Error:**
```
CopilotStudio mode enabled but EnvironmentId or AgentId is empty.
```

**Cause:** You're in Copilot Studio mode but haven't configured the environment.

**Fix:** 
- To use the **Simulated mode** (default), set `"CashierMode": "Simulated"` in appsettings.json
- To use **Copilot Studio mode**, follow [copilot-studio-setup.md](copilot-studio-setup.md) to create an agent, then configure `EnvironmentId` and `AgentId`

### "Could not restore packages"
**Error:**
```
error NU1301: Unable to load the service index for source https://api.nuget.org/v3/index.json
```

**Cause:** Network issue or NuGet source unreachable.

**Fix:**
```bash
dotnet restore --no-cache
```

### Application hangs or times out
**Cause:** Azure OpenAI is overloaded or network latency.

**Fix:**
- Wait a few seconds (the LLM may just be slow)
- Check your Azure OpenAI quota and rate limits in the Azure Portal
- Try a simpler order (shorter input = faster response)

### Color codes not working in terminal
**Cause:** Your terminal doesn't support ANSI color codes (rare on modern terminals).

**Fix:** The code includes fallback `[AgentName]:` prefixes, so you'll still see which agent is speaking.

## Next Steps

### Option A: Continue with Simulated Mode
You're all set! The Simulated Cashier uses Azure OpenAI with the same persona as a real Copilot Studio agent. Perfect for demos and testing.

### Option B: Switch to Copilot Studio
When you're ready to use a real Copilot Studio agent:
1. Follow [copilot-studio-setup.md](copilot-studio-setup.md) to create a Copilot Studio agent
2. Update appsettings.json with your `EnvironmentId` and `AgentId`
3. Change `"CashierMode"` to `"CopilotStudio"`
4. Run `dotnet run` again — no code changes needed!

### Option C: Explore the Architecture
See [architecture.md](architecture.md) for:
- How the group chat pattern works
- How agents exchange messages
- Why this design achieves Level 3 autonomy
- Custom group chat manager logic

## Still Stuck?

1. Check that `.NET 9 SDK` is installed: `dotnet --version`
2. Verify Azure CLI is logged in: `az account show`
3. Double-check appsettings.json has correct `Endpoint` and `DeploymentName`
4. Review Azure Portal to ensure your OpenAI resource exists and has a `gpt-4o-mini` deployment
5. Try running in the `src/IceCreamShop` directory, not the repo root

If issues persist, check the GitHub Issues or reach out to the team.
