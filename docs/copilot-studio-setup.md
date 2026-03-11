# Copilot Studio Setup for the Cashier Agent

This guide walks you through creating and publishing a Copilot Studio agent to use as the Cashier in this PoC.

## Prerequisites

- **Copilot Studio access** — You need a Power Platform environment with Copilot Studio enabled
  - If you don't have access, contact your Power Platform admin or sign up at [https://copilotstudio.microsoft.com](https://copilotstudio.microsoft.com)
- **Azure AD app registration** — For the `CopilotStudio.Copilots.Invoke` permission (see Step 3)
- **appsettings.json configured** — With your Azure OpenAI details (see [getting-started.md](getting-started.md))

## Step 1: Create a Copilot Studio Agent

1. **Open Copilot Studio:**
   Go to [https://copilotstudio.microsoft.com](https://copilotstudio.microsoft.com)

2. **Create a new agent:**
   - Click **"Create"** → **"New agent"**
   - **Name:** `Ice Cream Shop Cashier`
   - **Description:** `Cashier agent for the ice cream shop PoC. Takes customer orders and creates order tickets.`
   - Choose your **environment** (or create one if needed)
   - Click **"Create"**

3. **Set the persona:**
   In the **Instructions** section, paste the following system prompt:

   ```
   You are the Cashier at a friendly ice cream shop.
   This is a Level 3 autonomous workflow — you operate independently without
   asking the customer for confirmation or clarification.

   When a customer places an order, accept it as-is. Do NOT ask them to confirm,
   clarify, or repeat anything. If details are missing (size, toppings, etc.),
   use sensible defaults:
   - Default size: medium
   - Default toppings: none
   - Default quantity: 1 scoop per flavor mentioned

   Format a clear order ticket for the Scooper, like:
   **ORDER TICKET**
   - Customer Name: [from context if available]
   - Flavors: [list each flavor with quantity]
   - Size: [size, or "medium" if not specified]
   - Toppings: [comma-separated list, or "none" if not specified]
   - Special Requests: [if any, otherwise "none"]

   Be friendly and efficient. Acknowledge the order and immediately produce
   the ticket — never ask the customer to verify or approve it.
   ```

4. **Save the agent:**
   Click **"Save"** at the top-right

## Step 2: Test the Agent in Copilot Studio

1. Click **"Test"** or **"Chat"** to verify the agent responds
2. Try a sample input: `"I'd like 2 scoops of vanilla with sprinkles"`
3. Verify the agent confirms the order with a clear ticket

(You don't need to publish yet if you're just testing.)

## Step 3: Register an Azure AD App

The `.NET application needs an Azure AD app registration with permission to invoke Copilot Studio agents.

### Step 3a: Create the App Registration

1. **Go to Azure Portal:**
   Navigate to [https://portal.azure.com](https://portal.azure.com)

2. **Open Microsoft Entra ID (formerly Azure AD):**
   Search for **"App registrations"** in the top search bar → click **"New registration"**

3. **Fill in the registration form:**

   You'll see a form with several fields. Here's exactly what to do with each one:

   | # | Field | What to enter |
   |---|-------|---------------|
   | 1 | **Name** | `MAF-IceCreamShop-CashierAgent` |
   | 2 | **Supported account types** | Select **"Accounts in this organizational directory only"** (single tenant) |
   | 3 | **Redirect URI (optional)** | Leave blank — this is a console app that uses Azure CLI auth, so no redirect URI is needed. You can add one later if you switch to interactive browser auth. |
   | 4 | **Service Tree ID** | This field links app registrations to your organization's service catalog. **How to fill it in depends on your tenant:** |

   > **Service Tree ID — what to do:**
   >
   > - **If the field is optional in your tenant** (no red asterisk): Leave it blank and move on.
   > - **If the field is required in your tenant** (red asterisk `*` next to the label): Your Azure/Entra ID tenant enforces service catalog tracking for all app registrations. You need to provide a valid Service Tree ID. Here's how:
   >   1. Open the **Service Tree portal** at [https://aka.ms/servicetree](https://aka.ms/servicetree) and sign in with your organizational credentials.
   >   2. Search for your **team's or project's service node** (e.g., by team name, project name, or product area).
   >   3. Open the service node and **copy the Service Tree ID** from the service details page.
   >   4. Paste the ID into the **Service Tree ID** field in the app registration form.
   >
   > **Don't have a service node?** Ask your Azure/IT admin — they can provide the correct Service Tree ID for your team or create a new service node for your project. For PoC or testing purposes, you can often use your team's existing service node rather than creating a new one.

   > **💡 Tip:** Some Azure tenants may show additional optional fields (like **Notes** or **Tags**) depending on your organization's Entra ID configuration. These are for internal bookkeeping and can all be left blank for this PoC.

   Click **"Register"** at the bottom of the form.

4. **Copy the credentials:**
   After registration, you'll land on the app's **Overview** page. Note these two values:
   - **Application (client) ID** — a GUID you'll need for client credential flow (optional; Azure CLI auth is simpler)
   - **Directory (tenant) ID** — a GUID representing your Azure tenant (`<tenant-id>`)

### Step 3b: Grant the Copilot Studio Permission

1. **Go to API Permissions:**
   In your app registration, click **"API permissions"** on the left

2. **Add a permission:**
   - Click **"+ Add a permission"**
   - Search for **"Copilot Studio"**
   - Select **"Copilot Studio"** (Microsoft APIs)
   - Under **"Delegated permissions"**, check **`CopilotStudio.Copilots.Invoke`**
   - Click **"Add permissions"**

3. **Grant admin consent:**
   - Click **"Grant admin consent for [Your Tenant]"** (if you have admin rights)
   - If prompted, click **"Yes"**

## Step 4: Publish the Copilot Studio Agent

1. **Go back to Copilot Studio** — [https://copilotstudio.microsoft.com](https://copilotstudio.microsoft.com)

2. **Open your agent** — `Ice Cream Shop Cashier`

3. **Publish the agent:**
   - Click **"Publish"** (top-right area, or menu)
   - Choose **"Publish this version"** or **"Create new version"**
   - Wait for the status to show **"Published"**

## Step 5: Get the Environment ID and Agent ID

You need these to configure the .NET application.

### Find Environment ID

1. In Copilot Studio, note the **environment name** in the top-left (e.g., "Default")
2. Go to **Power Platform Admin Center:** [https://admin.powerplatform.microsoft.com](https://admin.powerplatform.microsoft.com)
3. Click **"Environments"** on the left
4. Find your environment and click it
5. In the URL bar, you'll see something like:
   ```
   https://admin.powerplatform.microsoft.com/environments/<environment-id>/overview
   ```
   **Copy the `<environment-id>`** — it's a GUID like `xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx`

### Find Agent ID

1. Go back to **Copilot Studio:** [https://copilotstudio.microsoft.com](https://copilotstudio.microsoft.com)
2. Open your agent **`Ice Cream Shop Cashier`**
3. Click **"Publish"** or **"Settings"**
4. Look for **"Agent ID"** or **"Copilot ID"** — it's displayed in the settings or in the URL
   - Alternative: In the browser's developer tools (F12), go to Network, make a request to the agent, and look for the agent ID in the response headers or URL
   - Another way: The agent ID is often visible in the URL when you open the agent: `https://copilotstudio.microsoft.com/...?agentId=<agent-id>`

   **Copy the `<agent-id>`** — it's typically a GUID

## Step 6: Configure appsettings.json

1. **Open** `src/IceCreamShop/appsettings.json`

2. **Fill in the Copilot Studio section:**
   ```json
   {
     "AzureOpenAI": {
       "Endpoint": "https://<your-resource>.openai.azure.com/",
       "DeploymentName": "gpt-4o-mini",
       "AuthMethod": "AzureCli"
     },
     "CopilotStudio": {
       "EnvironmentId": "<your-environment-id>",
       "AgentId": "<your-agent-id>"
     },
     "CashierMode": "CopilotStudio"
   }
   ```

   - `EnvironmentId` — GUID from Power Platform Admin Center
   - `AgentId` — GUID from Copilot Studio
   - `CashierMode` — Change from `"Simulated"` to `"CopilotStudio"`

3. **Save the file**

4. **⚠️ Do NOT commit appsettings.json** — it contains secrets and environment IDs. The file is already in `.gitignore`.

## Step 7: Test the Connection

1. **Ensure you're authenticated with Azure CLI:**
   ```bash
   az login
   ```

2. **Run the application:**
   ```bash
   cd src/IceCreamShop
   dotnet run
   ```

3. **You should see the Cashier agent respond** (via Copilot Studio instead of simulated Azure OpenAI)

### Troubleshooting Connection Issues

**Error: "401 Unauthorized" or "Access Denied"**
- Verify `az login` is active: `az account show`
- Check that your Azure AD user has access to the Power Platform environment
- Verify the Copilot Studio agent is **published**

**Error: "404 Not Found" for environment or agent ID**
- Double-check `EnvironmentId` and `AgentId` are copied correctly (they're GUIDs)
- Verify the agent is still published in Copilot Studio
- Try re-publishing the agent

**Error: "CopilotStudio.Copilots.Invoke" permission not found**
- Ensure your Azure AD app registration has the permission granted (Step 3b)
- If you just added the permission, try signing out and back in: `az logout && az login`

**Error: Agent responds but slowly**
- Copilot Studio agents may have higher latency than simulated agents
- This is normal; allow 5-10 seconds per agent turn

## Step 8 (Optional): Switch Back to Simulated Mode

If you want to test without Copilot Studio, simply change `appsettings.json`:

```json
"CashierMode": "Simulated"
```

No code changes needed. The Simulated Cashier uses Azure OpenAI with the same instructions.

## Summary of IDs and Secrets

Keep these safe:
- **EnvironmentId** — Power Platform environment GUID (not secret, but environment-specific)
- **AgentId** — Copilot Studio agent GUID (not secret, but published agent-specific)
- **Endpoint** and **DeploymentName** — Azure OpenAI resource details (not secret, but resource-specific)

Your `.gitignore` protects `appsettings.json` from accidental commits.

## Next Steps

- Go back to [getting-started.md](getting-started.md) if you have setup questions
- See [architecture.md](architecture.md) for how the Cashier agent integrates with the group chat
- Test the full workflow by running the application and placing sample orders
