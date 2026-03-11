using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;

namespace IceCreamShop.Orchestration;

/// <summary>
/// Factory that creates a configured group chat manager for the ice cream shop workflow.
/// This orchestration achieves Level 3 autonomy: after the customer's initial input, all
/// agent communication is fully autonomous with no human-in-the-loop.
///
/// The workflow follows a sequential pattern:
///   Round 1: Cashier takes the order from the customer
///   Round 2: Scooper prepares the order based on the Cashier's ticket
///   Round 3: ShopManager verifies quality and delivers to the customer
///
/// Uses RoundRobinGroupChatManager (built into the MAF SDK) with a custom
/// termination callback that checks ShopManager signal words after the first round.
/// If the ShopManager says "ORDER APPROVED", the workflow ends. If it says
/// "CORRECTION NEEDED", the round-robin continues so the Scooper can retry.
/// MaximumIterationCount = 6 acts as a safety net — a key Level 3 guardrail ensuring
/// autonomous agents cannot run indefinitely.
/// </summary>
public static class IceCreamShopManager
{
    /// <summary>
    /// Creates a <see cref="RoundRobinGroupChatManager"/> configured for the ice cream shop workflow.
    /// Called by <see cref="AgentWorkflowBuilder.CreateGroupChatBuilderWith"/> which provides
    /// the registered participants in the order they were added.
    /// </summary>
    /// <param name="agents">
    /// The agents in workflow order: [0] Cashier, [1] Scooper, [2] ShopManager.
    /// </param>
    public static RoundRobinGroupChatManager Create(IReadOnlyList<AIAgent> agents) =>
        new(agents, shouldTerminateFunc: (manager, history, cancellationToken) =>
        {
            // Require at least one full round (3 iterations for 3 agents).
            if (manager.IterationCount < agents.Count)
                return new ValueTask<bool>(false);

            // After the first round, check the last message for ShopManager signal words.
            // "ORDER APPROVED" means the order is done — terminate.
            // "CORRECTION NEEDED" means the Scooper needs another pass — continue.
            var lastMessage = history.LastOrDefault()?.Text;
            var approved = lastMessage?.Contains("ORDER APPROVED", StringComparison.OrdinalIgnoreCase) ?? false;

            return new ValueTask<bool>(approved);
        })
        {
            // Safety net: if the callback doesn't trigger, stop after 6 iterations max.
            MaximumIterationCount = 6
        };
}
