# Ice Cream Shop PoC — Comprehensive Test Plan

**Version:** 1.0  
**Date:** 2026-03-11  
**Author:** Zoe (QA Tester)  
**Status:** READY FOR IMPLEMENTATION

---

## Overview

This test plan validates the MAFGroupChatWithCopilotStudio proof-of-concept, which demonstrates a Copilot Studio agent (Cashier) collaborating autonomously with pro-code MAF SDK agents (Scooper, ShopManager) in a group chat workflow. Testing covers functional requirements, integration points, edge cases, and Level 3 autonomy validation.

**Key Testing Principles:**
- Tests are written before code implementation (can execute immediately when code is ready)
- Each test includes clear steps and measurable expected results
- Tests validate both Simulated and CopilotStudio modes
- Priority levels (P0/P1/P2) guide test execution order

---

## Test Scope

**In Scope:**
- Console application workflow execution
- Agent orchestration and speaker selection
- Simulated mode (Azure OpenAI + local Cashier)
- CopilotStudio mode (when configured)
- Configuration validation
- Console output formatting
- Level 3 autonomy: agents collaborate without human intervention post-input
- Error handling and edge cases

**Out of Scope:**
- Web hosting or Bot Framework integration
- Power Platform/Copilot Studio agent creation (configuration assumes pre-existing agent)
- Performance benchmarking
- Security scanning (config validation only)

---

## Section 1: Happy Path — Complete Order Workflow

### TEST-001: Simulated Mode — Complete Ice Cream Order

**Test ID:** TEST-001  
**Description:** Validate complete order workflow in Simulated mode with all three agents participating sequentially  
**Priority:** P0  
**Mode:** Simulated (default)

**Preconditions:**
- Application configured with valid Azure OpenAI credentials
- `CashierMode` set to `"Simulated"` in appsettings.json
- Console is ready to accept input

**Steps:**
1. Start the application
2. Wait for prompt: "Enter your ice cream order:"
3. Input a simple order: `"I'd like 2 scoops of vanilla with sprinkles in a cone"`
4. Press Enter and allow workflow to complete

**Expected Result:**
- **Console Output Order:**
  - Cashier (Cyan) outputs greeting and order confirmation
  - Scooper (Yellow) outputs preparation details
  - ShopManager (Green) outputs quality check and delivery message
- **Workflow Sequence:** Cashier → Scooper → ShopManager (no human intervention after initial input)
- **Content Validation:**
  - Cashier mentions flavors, size, toppings explicitly
  - Scooper confirms scoops, toppings, container type
  - ShopManager verifies correctness and delivers to customer
- **No Errors:** No red error messages in output

---

### TEST-002: Color Coding — Agent Attribution and Visual Clarity

**Test ID:** TEST-002  
**Description:** Validate each agent's console color is distinct and agent names are clearly attributed  
**Priority:** P0  
**Mode:** Simulated

**Steps:**
1. Start application with Simulated mode
2. Submit a simple order: `"Chocolate and vanilla swirl, two scoops"`
3. Observe console output formatting

**Expected Result:**
- Cashier output appears in **Cyan** color
- Scooper output appears in **Yellow** color
- ShopManager output appears in **Green** color
- Customer input appears in **White** color
- Each agent's name is prefixed or clearly attributed to its output (e.g., `[Cashier]:`, `[Scooper]:`, `[ShopManager]:`)
- Colors persist throughout entire workflow
- Terminal supports color output without fallback issues (or graceful fallback to text prefixes)

---

### TEST-003: Workflow Sequence — Agent Handoff Order

**Test ID:** TEST-003  
**Description:** Validate agents speak in correct sequence and build on previous responses  
**Priority:** P0  
**Mode:** Simulated

**Steps:**
1. Start application
2. Input order: `"I want a mint chip sundae with hot fudge"`
3. Monitor agent responses in sequence

**Expected Result:**
- **Round 1 (Cashier):** Acknowledges customer, confirms order details (flavors, toppings, presentation)
- **Round 2 (Scooper):** References Cashier's order, describes preparation (scoops, toppings, container)
- **Round 3 (ShopManager):** References both Cashier and Scooper, validates correctness, delivers
- **Shared Context:** Each agent's response demonstrates awareness of previous messages
- **No Loops:** Workflow terminates after ShopManager's final message (or controlled max iterations)

---

## Section 2: Simulated Mode Tests

### TEST-004: Simulated Mode — Application Initialization

**Test ID:** TEST-004  
**Description:** Verify application starts successfully in default Simulated mode  
**Priority:** P0  
**Mode:** Simulated

**Steps:**
1. Build application: `dotnet build`
2. Run application: `dotnet run`
3. Observe startup output

**Expected Result:**
- Application starts without errors
- No "CopilotStudio" configuration errors
- Prompt appears: "Enter your ice cream order:"
- Console ready for input

---

### TEST-005: Simulated Mode — Azure OpenAI Backend

**Test ID:** TEST-005  
**Description:** Validate all agents use Azure OpenAI when Simulated mode is active  
**Priority:** P0  
**Mode:** Simulated

**Steps:**
1. Ensure appsettings.json contains valid Azure OpenAI endpoint and deployment name
2. Start application
3. Submit order: `"Strawberry ice cream, please"`
4. Monitor for any Copilot Studio references or API calls

**Expected Result:**
- No attempt to call Copilot Studio API
- Response times reasonable (no timeout on OpenAI calls)
- All three agents generate responses via Azure OpenAI
- Output content matches expected Cashier/Scooper/ShopManager personas
- No authentication errors

---

### TEST-006: Simulated Mode — All Agents Use Same Cashier Configuration

**Test ID:** TEST-006  
**Description:** Verify that in Simulated mode, Cashier agent is part of the same MAF SDK orchestration  
**Priority:** P1  
**Mode:** Simulated

**Steps:**
1. Confirm `CashierMode: "Simulated"` in config
2. Submit order that requires clarification: `"Give me your best shot"`
3. Observe Cashier's response in context with Scooper and ShopManager

**Expected Result:**
- Cashier follows same instruction set (warm greeting, order confirmation format)
- Cashier participates in same group chat orchestration
- Scooper and ShopManager can build on Cashier's output
- No distinction in orchestration between Simulated Cashier and pro-code agents

---

## Section 3: CopilotStudio Mode Tests (when available)

### TEST-007: CopilotStudio Mode — Configuration Switch

**Test ID:** TEST-007  
**Description:** Verify application switches to CopilotStudio mode when configured  
**Priority:** P1  
**Mode:** CopilotStudio (when resources available)

**Preconditions:**
- Copilot Studio agent published and available
- `appsettings.json` contains valid `CopilotStudio.EnvironmentId` and `CopilotStudio.AgentId`
- `CashierMode` set to `"CopilotStudio"`
- Azure AD credentials configured (AzureCliCredential or DefaultAzureCredential)

**Steps:**
1. Set `CashierMode: "CopilotStudio"` in appsettings.json
2. Build and run application: `dotnet run`
3. Observe startup output

**Expected Result:**
- Application initializes without errors
- No attempt to use Azure OpenAI for Cashier
- Prompt appears: "Enter your ice cream order:"
- Application ready for input

---

### TEST-008: CopilotStudio Mode — Complete Workflow

**Test ID:** TEST-008  
**Description:** Validate complete order workflow with Copilot Studio Cashier agent  
**Priority:** P1  
**Mode:** CopilotStudio

**Steps:**
1. Switch to CopilotStudio mode (valid config)
2. Submit order: `"Three scoops of pistachio with crushed pistachios on top"`
3. Allow workflow to complete

**Expected Result:**
- Cashier response comes from Copilot Studio API (observable in response quality/behavior)
- Scooper and ShopManager responses come from Azure OpenAI (Simulated mode)
- All three agents collaborate seamlessly in same group chat
- Workflow sequence: Cashier (CPS) → Scooper (MAF) → ShopManager (MAF)
- Color-coding preserved for all agents
- Complete workflow without human intervention post-input

---

### TEST-009: CopilotStudio Mode — Seamless Integration with Pro-Code Agents

**Test ID:** TEST-009  
**Description:** Verify CopilotStudio Cashier integrates naturally with pro-code Scooper and ShopManager  
**Priority:** P1  
**Mode:** CopilotStudio

**Steps:**
1. Configure CopilotStudio mode with valid credentials
2. Submit complex order: `"Mix and match — one scoop of cookie dough, one of salted caramel, one of mint. Put it in a cup. Add whipped cream and chocolate sauce"`
3. Monitor agent responses

**Expected Result:**
- Cashier (CPS) parses complex order correctly
- Scooper builds on Cashier's order details without confusion
- ShopManager validates all three scoops and toppings mentioned
- No communication gaps between low-code (CPS) and pro-code agents
- Conversation flows naturally despite different underlying platforms

---

## Section 4: Edge Cases

### TEST-010: Empty Customer Input

**Test ID:** TEST-010  
**Description:** Validate graceful handling of empty or whitespace-only order input  
**Priority:** P1  
**Mode:** Simulated

**Steps:**
1. Start application
2. Press Enter without typing anything (empty input)
3. Observe application response

**Expected Result:**
- Application does NOT crash
- One of the following:
  - Reprompt user: "Please enter a valid order"
  - Cashier agent requests clarification from customer
  - Graceful error message in red
- Workflow terminates cleanly or loops for retry

---

### TEST-011: Malformed Customer Input

**Test ID:** TEST-011  
**Description:** Validate handling of nonsensical or non-order input  
**Priority:** P1  
**Mode:** Simulated

**Steps:**
1. Start application
2. Input: `"Lorem ipsum dolor sit amet consectetur adipiscing elit"`
3. Observe workflow response

**Expected Result:**
- Application does NOT crash
- Cashier agent attempts to interpret input (even if confused)
- Scooper and ShopManager respond gracefully to unclear order
- One of:
  - Workflow completes with best-effort attempt
  - Cashier requests clarification
  - Graceful error message appears
- Workflow terminates cleanly

---

### TEST-012: Very Long Order Input

**Test ID:** TEST-012  
**Description:** Validate handling of extremely detailed or verbose order input  
**Priority:** P2  
**Mode:** Simulated

**Steps:**
1. Start application
2. Input a very long order (e.g., 500+ characters with multiple detailed requirements)
3. Monitor for token limits or timeout

**Expected Result:**
- Application processes full input without truncation
- All order details are captured by Cashier
- Scooper receives complete order information
- ShopManager validates all details
- No API token errors or timeouts

---

### TEST-013: Missing Azure OpenAI Configuration

**Test ID:** TEST-013  
**Description:** Validate clear error message when Azure OpenAI credentials are missing  
**Priority:** P0  
**Mode:** Simulated

**Preconditions:**
- Remove or invalidate Azure OpenAI endpoint/key in appsettings.json

**Steps:**
1. Try to run application: `dotnet run`
2. Observe error output

**Expected Result:**
- Application fails to start (not after user input)
- Clear error message indicates missing Azure OpenAI configuration
- Error message in red console output
- Suggests remediation: "Configure Azure OpenAI endpoint and deployment name in appsettings.json"
- No partial workflow execution

---

### TEST-014: Missing CopilotStudio Configuration (CopilotStudio Mode)

**Test ID:** TEST-014  
**Description:** Validate clear error when CopilotStudio mode enabled but credentials missing  
**Priority:** P1  
**Mode:** CopilotStudio

**Preconditions:**
- `CashierMode: "CopilotStudio"`
- Remove `EnvironmentId` or `AgentId` from config

**Steps:**
1. Try to run application: `dotnet run`
2. Observe startup behavior

**Expected Result:**
- Application fails before user input prompt
- Error message specifies missing CopilotStudio configuration:
  - "Missing CopilotStudio.EnvironmentId"
  - "Missing CopilotStudio.AgentId"
- Suggests fallback: "Set CashierMode to 'Simulated' or provide CopilotStudio credentials"
- Error appears in red

---

### TEST-015: Agent Timeout Scenario

**Test ID:** TEST-015  
**Description:** Validate handling when an agent fails to respond within timeout  
**Priority:** P2  
**Mode:** Simulated (simulate timeout by network latency or invalid API key)

**Steps:**
1. Configure invalid Azure OpenAI API key
2. Start application
3. Submit order: `"Vanilla ice cream"`
4. Wait for timeout

**Expected Result:**
- After reasonable timeout (e.g., 30 seconds), clear error message appears
- Error indicates which agent timed out: "[Cashier] timed out after 30 seconds"
- Message displayed in red
- Workflow terminates cleanly
- Application does not hang indefinitely

---

### TEST-016: Invalid Azure OpenAI Configuration (Wrong Endpoint)

**Test ID:** TEST-016  
**Description:** Validate error handling for incorrect Azure OpenAI endpoint  
**Priority:** P1  
**Mode:** Simulated

**Steps:**
1. Set Azure OpenAI endpoint to invalid URL (e.g., `https://invalid-endpoint.openai.azure.com/`)
2. Start application
3. Submit order

**Expected Result:**
- Connection error occurs
- Clear message indicates Azure OpenAI is unreachable
- Error in red
- Workflow terminates, does not hang
- User can fix config and retry

---

## Section 5: Console Output Validation

### TEST-017: Agent Color Assignment

**Test ID:** TEST-017  
**Description:** Verify each agent has correct and consistent color throughout workflow  
**Priority:** P0  
**Mode:** Simulated

**Steps:**
1. Run application and submit order
2. Capture console output
3. Examine color codes for each agent across full workflow

**Expected Result:**
- **Cashier:** Cyan (RGB: 0, 255, 255 or equivalent ANSI code)
- **Scooper:** Yellow (RGB: 255, 255, 0 or equivalent ANSI code)
- **ShopManager:** Green (RGB: 0, 128, 0 or equivalent ANSI code)
- **Customer Input:** White (default console color)
- **Errors/System Messages:** Red (RGB: 255, 0, 0 or equivalent ANSI code)
- Colors consistent across multiple test runs

---

### TEST-018: Agent Name Attribution

**Test ID:** TEST-018  
**Description:** Verify agent names are clearly attributed to outputs  
**Priority:** P0  
**Mode:** Simulated

**Steps:**
1. Run workflow with sample order
2. Examine each line of agent output

**Expected Result:**
- Cashier output prefixed with `[Cashier]:` or similar clear attribution
- Scooper output prefixed with `[Scooper]:`
- ShopManager output prefixed with `[ShopManager]:`
- Each agent's name visible even without color support
- Clear visual or textual separation between agents

---

### TEST-019: Workflow Sequence Visibility

**Test ID:** TEST-019  
**Description:** Validate workflow sequence is evident from console output  
**Priority:** P1  
**Mode:** Simulated

**Steps:**
1. Submit order and monitor output flow
2. Collect full console output

**Expected Result:**
- Output clearly shows: Cashier speaks first, then Scooper, then ShopManager
- Timestamps or ordering indicators present (if implemented)
- Reader can follow workflow: "Customer input → Cashier response → Scooper response → ShopManager response"
- No interleaved or out-of-order responses

---

### TEST-020: Error Message Visibility

**Test ID:** TEST-020  
**Description:** Verify error messages are clearly visible and distinct from normal output  
**Priority:** P1  
**Mode:** Simulated

**Steps:**
1. Simulate an error condition (e.g., invalid API key)
2. Observe error output

**Expected Result:**
- Error message appears in **Red** color
- Clear error description (e.g., "Authentication failed: Invalid API key")
- Error message distinct from agent responses
- User can quickly identify and understand the issue

---

## Section 6: Level 3 Autonomy Validation

### TEST-021: No Human Intervention After Initial Input

**Test ID:** TEST-021  
**Description:** Verify agents collaborate without human intervention after customer order is submitted  
**Priority:** P0  
**Mode:** Simulated

**Steps:**
1. Start application
2. Submit order: `"I'd like 2 scoops of chocolate in a cup"`
3. DO NOT provide any additional input after submitting the order
4. Monitor workflow to completion

**Expected Result:**
- No prompts for additional user input
- Cashier, Scooper, and ShopManager collaborate without intervention
- Workflow completes to logical end (ShopManager delivers order)
- Application terminates or returns to main prompt cleanly
- **Autonomy Claim:** Three distinct agents (one potentially low-code) collaborate independently to fulfill a business process

---

### TEST-022: Agent Collaboration via Shared Context

**Test ID:** TEST-022  
**Description:** Validate agents build on each other's work using shared conversation history  
**Priority:** P0  
**Mode:** Simulated

**Steps:**
1. Submit order: `"One scoop of rocky road, please"`
2. Examine each agent's response for references to previous messages

**Expected Result:**
- **Cashier** creates initial order ticket (e.g., "rocky road, single scoop, cup")
- **Scooper** references Cashier's ticket: "I'll prepare your single scoop of rocky road..."
- **ShopManager** references both: "I see the rocky road scoop prepared. Order matches the ticket. Here you go!"
- Each agent's response demonstrates awareness of conversation history
- Agents are not operating in isolation; they're collaborating on a shared goal

---

### TEST-023: ShopManager Approval/Rejection Loop

**Test ID:** TEST-023  
**Description:** Validate ShopManager can approve or reject order (potential re-work loop)  
**Priority:** P1  
**Mode:** Simulated

**Steps:**
1. Submit order: `"Neapolitan ice cream — 3 layers exactly"`
2. Monitor ShopManager's response
3. If ShopManager rejects (e.g., "The layers aren't distinct"), observe workflow

**Expected Result:**
- **Scenario A (Approval):** ShopManager approves order and delivers to customer
- **Scenario B (Rejection):** ShopManager identifies issue and sends back to Scooper
  - Scooper receives rejection and attempts correction
  - ShopManager verifies correction
  - Workflow converges to delivery or max iterations
- Demonstrates **feedback loop** enabling re-work without human intervention

---

## Section 7: Configuration Tests

### TEST-024: appsettings.json Loads Successfully

**Test ID:** TEST-024  
**Description:** Verify appsettings.json is correctly parsed and configuration loaded  
**Priority:** P0  
**Mode:** Simulated

**Preconditions:**
- Valid appsettings.json present with required sections

**Steps:**
1. Start application
2. Observe any configuration-related errors

**Expected Result:**
- No JSON parsing errors
- No "configuration not found" messages
- Application proceeds to order prompt
- Configuration values used by application (e.g., Azure OpenAI endpoint is called)

---

### TEST-025: CashierMode Switch — Simulated

**Test ID:** TEST-025  
**Description:** Verify CashierMode configuration switch works for Simulated mode  
**Priority:** P0  
**Mode:** Simulated

**Steps:**
1. Set `"CashierMode": "Simulated"` in appsettings.json
2. Run application
3. Submit order

**Expected Result:**
- Application uses Azure OpenAI for Cashier agent
- No Copilot Studio API calls
- Workflow completes successfully

---

### TEST-026: CashierMode Switch — CopilotStudio

**Test ID:** TEST-026  
**Description:** Verify CashierMode configuration switch works for CopilotStudio mode  
**Priority:** P1  
**Mode:** CopilotStudio

**Preconditions:**
- Valid CopilotStudio configuration present

**Steps:**
1. Set `"CashierMode": "CopilotStudio"` in appsettings.json
2. Run application
3. Submit order

**Expected Result:**
- Application uses Copilot Studio for Cashier agent
- Copilot Studio API is called (observable in response quality)
- No Azure OpenAI calls for Cashier
- Workflow completes successfully

---

### TEST-027: Configuration Validation — Azure OpenAI Endpoint

**Test ID:** TEST-027  
**Description:** Verify Azure OpenAI endpoint is validated as a valid URL  
**Priority:** P1  
**Mode:** Simulated

**Steps:**
1. Set `AzureOpenAI.Endpoint` to invalid URL (e.g., `"not-a-url"`)
2. Run application
3. Submit order

**Expected Result:**
- Application detects invalid endpoint format
- Clear error message: "Invalid Azure OpenAI endpoint URL format"
- Error appears during startup or first agent call
- Remediation suggested in error message

---

### TEST-028: Configuration Validation — Deployment Name

**Test ID:** TEST-028  
**Description:** Verify deployment name is required and used  
**Priority:** P1  
**Mode:** Simulated

**Steps:**
1. Omit `AzureOpenAI.DeploymentName` from config
2. Run application
3. Submit order

**Expected Result:**
- Error occurs before first workflow step
- Message indicates: "Azure OpenAI deployment name not configured"
- Application does not crash mid-workflow
- User guided to add deployment name to config

---

## Section 8: Integration Tests

### TEST-029: Multi-Agent Orchestration — Round-Robin Sequence

**Test ID:** TEST-029  
**Description:** Validate orchestration manager speaks to agents in correct round-robin order  
**Priority:** P0  
**Mode:** Simulated

**Steps:**
1. Submit order
2. Capture all agent responses and their sequence

**Expected Result:**
- First response: Cashier
- Second response: Scooper
- Third response: ShopManager
- No agent speaks out of turn
- No duplicate agent responses in same round

---

### TEST-030: Shared Conversation History

**Test ID:** TEST-030  
**Description:** Verify all agents see full conversation history (no information loss)  
**Priority:** P0  
**Mode:** Simulated

**Steps:**
1. Submit order with multiple specific details: `"Two vanilla beans, one pistachio, sprinkles, nuts, and hot fudge on a waffle cone"`
2. Observe each agent's response

**Expected Result:**
- Cashier acknowledges all details in order confirmation
- Scooper references all items mentioned by customer and confirmed by Cashier
- ShopManager validates all details mentioned by both Cashier and Scooper
- No details are lost between rounds
- Each agent builds on complete history, not just previous message

---

## Test Execution Strategy

### Phased Approach

**Phase 1 (P0 Tests — Blocking):**
- Tests 001, 002, 003, 004, 005, 013, 017, 018, 021, 022, 024, 025, 029, 030
- Must all pass before claiming "minimal viable PoC"
- Run after initial code implementation

**Phase 2 (P1 Tests — Core Functionality):**
- Tests 006, 007, 008, 009, 010, 011, 014, 015, 016, 019, 020, 023, 026, 027, 028
- Run after Phase 1 passes
- Covers edge cases and CopilotStudio mode

**Phase 3 (P2 Tests — Polish):**
- Tests 012
- Run after Phase 2 if time permits
- Validates extreme input handling

### Test Environment Setup

1. **Simulated Mode (all phases):**
   - Requires: Valid Azure OpenAI endpoint, API key, and deployment name
   - No Copilot Studio setup required
   - Fastest to execute

2. **CopilotStudio Mode (Phase 2 onwards):**
   - Requires: Published Copilot Studio agent, Azure AD app registration, valid EnvironmentId and AgentId
   - Configure when Copilot Studio resources are ready
   - Extend test timeline accordingly

### Test Reporting

Each test execution should record:
- **Test ID:** Identifier (e.g., TEST-001)
- **Status:** Pass / Fail / Blocked
- **Notes:** Observed behavior, any discrepancies
- **Timestamp:** Date and time of execution
- **Tester:** Name of tester
- **Environment:** Simulated / CopilotStudio, .NET version, OS

---

## Success Criteria

**The ice cream shop PoC is READY FOR DEMO when:**

1. ✅ All P0 tests pass consistently
2. ✅ All agent colors display correctly in console
3. ✅ Workflow executes Cashier → Scooper → ShopManager with no human intervention post-input
4. ✅ Azure OpenAI configuration validated and working
5. ✅ Application handles empty/invalid input gracefully
6. ✅ Shared context demonstrated across agents
7. ✅ CopilotStudio mode optional and configured separately (P1 tests)

---

## Known Limitations & Future Testing

**Known Limitations:**
- Console color support depends on terminal emulator (fallback to text prefixes if needed)
- Agent timeout behavior depends on underlying LLM API (Azure OpenAI / Copilot Studio)
- Group chat max iterations limited to prevent runaway loops

**Future Testing (Not in Scope for PoC):**
- Load testing with concurrent orders
- Stress testing with multi-hour uptime
- Performance benchmarking across regions
- Security testing (auth, data encryption)
- Accessibility testing (screen readers, etc.)

---

## Appendix: Test Case Template

For each test, use this structure:

```
## Test-XXX: [Test Name]

**Test ID:** TEST-XXX
**Description:** [What is being tested]
**Priority:** P0/P1/P2
**Mode:** Simulated / CopilotStudio

**Preconditions:** [What must be true before test]

**Steps:**
1. [Action 1]
2. [Action 2]
3. [etc.]

**Expected Result:**
- [Expected outcome 1]
- [Expected outcome 2]
- [etc.]

**Acceptance Criteria:**
- [ ] Criterion 1
- [ ] Criterion 2
```

---

## Document Control

| Version | Date | Author | Change |
|---------|------|--------|--------|
| 1.0 | 2026-03-11 | Zoe | Initial comprehensive test plan |

**Next Review:** After Phase 1 test execution  
**Last Updated:** 2026-03-11
