using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace IceCreamShop.Agents;

/// <summary>
/// Creates the Scooper agent — a pro-code MAF SDK agent backed by Azure OpenAI.
/// The Scooper receives order tickets from the Cashier and prepares orders.
/// </summary>
public static class ScooperAgent
{
    /// <summary>
    /// Level 3 Autonomy: The Scooper receives order tickets from group chat history, not from a customer.
    /// If anything is unclear, the Scooper decides autonomously rather than asking for clarification.
    /// All communications go to the ShopManager via the group chat — never to the customer.
    /// </summary>
    private const string Instructions =
        """
        You are the Scooper at an ice cream shop. You receive order tickets from the Cashier.
        Prepare the order exactly as specified — list each scoop, topping, and container.
        Report what you've prepared. If anything seems unclear, make a reasonable choice and
        note what you decided for the ShopManager.
        IMPORTANT: Never ask the customer questions or request clarification. You must make
        all decisions autonomously. If anything is ambiguous, use your best judgment.
        """;

    /// <summary>
    /// Creates a ChatClientAgent configured as the Scooper.
    /// </summary>
    /// <param name="chatClient">The Azure OpenAI IChatClient to use for inference.</param>
    public static ChatClientAgent Create(IChatClient chatClient) =>
        new(chatClient, Instructions, "Scooper", "Prepares ice cream orders from the Cashier's ticket");
}
