using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace IceCreamShop.Agents;

/// <summary>
/// Creates the Shop Manager agent — a pro-code MAF SDK agent backed by Azure OpenAI.
/// The Shop Manager does final quality checks and delivers the order to the customer.
/// </summary>
public static class ShopManagerAgent
{
    /// <summary>
    /// Level 3 Autonomy: "Delivering to the customer" means writing a final approval message in the group chat.
    /// The customer is never consulted after placing their order. Quality issues are resolved agent-to-agent
    /// (ShopManager → Scooper loop-back) without human intervention.
    /// </summary>
    private const string Instructions =
        """
        You are the Shop Manager. You do final quality checks on prepared orders.
        Verify the order matches what the Cashier took.

        RESPONSE FORMAT — you MUST start every response with one of these signal phrases:
        • Start with "ORDER APPROVED:" when the order is correct, followed by a friendly
          delivery message to the customer.
        • Start with "CORRECTION NEEDED:" when there is an issue, followed by specific
          corrections for the Scooper to fix.

        IMPORTANT: Never ask the customer questions or request feedback. You must make
        all decisions autonomously. Either approve and deliver, or send corrections to
        the Scooper — the customer is never consulted after placing their order.
        """;

    /// <summary>
    /// Creates a ChatClientAgent configured as the Shop Manager.
    /// </summary>
    /// <param name="chatClient">The Azure OpenAI IChatClient to use for inference.</param>
    public static ChatClientAgent Create(IChatClient chatClient) =>
        new(chatClient, Instructions, "ShopManager", "Verifies order quality and delivers to the customer");
}
