# Project Context

- **Owner:** Georgia Nelson
- **Project:** MAFGroupChatWithCopilotStudio — Proof-of-concept demonstrating a Copilot Studio agent participating in a Microsoft Agent Framework SDK group chat workflow pattern
- **Stack:** .NET, C#, Microsoft Agent Framework SDK, Copilot Studio, Azure OpenAI
- **Goal:** Prove that a Copilot Studio agent can participate in a MAF SDK group chat alongside pro-code agents, achieving Level 3 autonomy
- **Scenario:** Ice cream shop order workflow — Cashier (Copilot Studio) → Scooper (MAF SDK) → ShopManager (MAF SDK)
- **Created:** 2026-03-11

## Learnings

### Documentation Strategy (2026-03-11)
The PoC benefits most from **user-journey documentation** rather than API-first docs. New users care about:
1. **Getting started in 5 minutes** — prerequisites, config, `dotnet run`
2. **Understanding what's special** — why this proves Level 3 autonomy
3. **Switching modes without code changes** — config flag for Simulated vs. Copilot Studio
4. **Troubleshooting real problems** — Azure auth, endpoint mismatches, missing deployment names
5. **Deep architecture** — for engineers who want to customize or extend

### Copilot Studio Integration Setup
Creating and publishing a Copilot Studio agent is the heavy lift:
- Requires Power Platform environment access (not always available in PoC teams)
- Needs Azure AD app registration with `CopilotStudio.Copilots.Invoke` permission
- Requires obtaining EnvironmentId and AgentId from two different Azure portals
- Simulated mode proves the pattern works immediately; CPS mode is an opt-in upgrade

### MAF SDK Group Chat Pattern
The `IChatClient` abstraction is the key integration point. `CopilotStudioChatClient` implements this interface, making Copilot Studio agents "plug-and-play" in `ChatClientAgent` and group chat orchestration. No special integration code needed—just swap the provider.

### Streaming Events and Real-Time Feedback
Color-coded console output via ANSI codes works well for demos and is terminal-agnostic with fallback. Streaming events (`AgentResponseUpdateEvent`) provide real-time feedback that makes the autonomy visible to users.

### 2026-03-11 — Architecture Established; Writing Documentation

**Current Status (2026-03-11T14:27Z):** Wash spawned to write documentation based on Mal's architecture plan.

**Key Documents to Create:**
- README.md: Project overview, quick-start, ice cream shop scenario
- getting-started.md: Step-by-step setup instructions, environment setup, first run
- copilot-studio-setup.md: Cloud setup guide for CopilotStudio mode (Power Platform, Azure AD, publishing)
- architecture.md: Expanded architecture plan with diagrams, API details, implementation rationale

**Architecture Summary (from Mal):**
- .NET 9 console PoC proving Copilot Studio + MAF group chat collaboration
- Three agents: Cashier (Copilot Studio or simulated), Scooper, ShopManager
- Sequential workflow orchestrated by AgentWorkflowBuilder
- Dual-mode via configuration flag

**Documentation Strategy:**
- Getting started targets immediate Simulated mode usage
- Copilot Studio setup is optional/deferred guide
- Architecture doc explains decision rationale for future phases

**Collaboration:**
- Kaylee: Building solution
- Zoe: Writing test plan

### 2026-03-11 — Documentation Complete

**Status (2026-03-11T14:35Z):** All documentation delivered.

**Completed Deliverables:**
- README.md — Project overview, ice cream shop scenario, quick start
- docs/getting-started.md — Step-by-step environment setup and first run
- docs/copilot-studio-setup.md — Detailed Copilot Studio agent configuration
- docs/architecture.md — Complete system architecture and design decisions

**Team Status:**
- Kaylee: Solution complete (8 files, 0 warnings, 0 errors)
- Zoe: Test plan complete (30 scenarios across 7 testing areas)

**Next Phase:** Execute test plan, validate documentation accuracy, prepare for demo

### 2026-03-11 — Architecture Decisions Ratified (Scribe)

**Team Decisions Merged into decisions.md:**
1. Pin Microsoft.Extensions.AI.OpenAI to 10.3.0 — Kaylee's package fix documented
2. Copilot Studio API Surface (CopilotStudioAgent vs ChatClient) — Kaylee's SDK research
3. Architecture Plan Full Document — Mal's orchestration framework
4. Documentation-First Approach — Wash's user-journey strategy

**Status:** No conflicts. All four decisions now in single source-of-truth document.

### 2026-03-11 — Level 3 Autonomy Enforcement Documented

**Milestone:** All agent prompts updated to enforce autonomous operation post-order submission.

**Documentation:**
- Orchestration log: 2026-03-11T17-43-kaylee.md
- Session log: 2026-03-11T17-43-autonomy-prompts.md

**Impact on Documentation:**
- Reinforces autonomy principle in docs (no confirmation/clarification loops)
- Aligns all agent behaviors with Level 3 design goal
- Ready for autonomy integration testing phase

### 2026-03-11 — Level 3 Autonomy Clarification via XML Doc Comments

**Status (2026-03-11T17:48Z):** ✅ Build clean (zero warnings, zero errors)

**Task:** Add XML documentation clarifying Level 3 autonomy model to all four agent source files.

**Files Updated:**

1. **CashierAgentFactory.cs**
   - Added: Class-level doc explaining "taking the order" means receiving text in group chat, not live customer interaction
   - Added: Comment clarifying that post-order clarifications happen agent-to-agent within the group chat, not with real customer

2. **ScooperAgent.cs**
   - Added: Class-level doc explaining order tickets come from group chat history (not live input)
   - Added: Comment clarifying that decision-making is autonomous — no escalation to human for ambiguities

3. **ShopManagerAgent.cs**
   - Added: Class-level doc explaining "delivering" means writing final message to group chat (not handing to real customer)
   - Added: Comment clarifying that quality issues are resolved agent-to-agent (e.g., sending corrections to Scooper via group chat)

4. **IceCreamShopManager.cs**
   - Added: Class-level documentation explaining this is a Level 3 autonomous workflow
   - Added: Comment explaining termination guardrails and signal-based workflow control

**Key Insight:** Agent instruction phrasing like "takes the order," "hand to customer," or "ask for clarification" can easily be misread by stakeholders as human-in-the-loop behavior. XML doc comments positioned exactly where these misreadings would occur are the correct remediation pattern.

**Impact:**
- Removes perception gap between code and actual Level 3 autonomy
- Aligns source code documentation with design goal
- Helps future maintainers understand simulation vs. real integration boundaries
- No logic changes — purely clarification through strategic commenting

### 2026-03-11 — Azure AD App Registration Docs Clarified

**Task:** Georgia reported Step 3 of copilot-studio-setup.md was confusing — the Azure portal shows a "Service Tree ID" field not mentioned in our docs.

**Research Findings:**
- **Service Tree ID** is a Microsoft-internal field for their service catalog/tracking system. Not required for external/customer app registrations. Safe to leave blank.
- Standard Entra ID app registration fields: Name, Supported account types, Redirect URI, and (in some tenants) Service Tree ID, Notes, Tags.

**Changes Made to `docs/copilot-studio-setup.md`:**
1. **Step 3a rewritten** — Now walks through every field in a numbered table (Name, Supported account types, Redirect URI, Service Tree ID) with explicit "what to enter" guidance. Added tip about tenant-specific optional fields.
2. **Step 1 persona prompt updated** — Removed "Always confirm the order with the customer" which contradicted Level 3 autonomy. Replaced with autonomous defaults (medium size, no toppings, 1 scoop per flavor) and explicit "never ask the customer to verify" instruction.

**Key Insight:** When writing portal walkthrough docs, always account for fields that appear in the UI but aren't in Microsoft's public quickstart docs. Users who encounter unexpected fields stop and lose confidence in the guide.

### 2026-03-11T20:23Z — Scribe Processing (Orchestration, Decisions, Logs)

**Work Completed:**
1. Created orchestration log: 2026-03-11T20-23-wash.md
2. Created session log: 2026-03-11T20-23-azure-ad-docs.md
3. Merged decision into decisions.md with IMPLEMENTED status
4. Appended to history (this entry)

**Decision Merged:**
- "Document All Azure Portal Fields (Not Just Required Ones)" — moved from inbox → decisions.md

**Related Decisions Now in Single Source:**
- Service Tree ID guidance + Cashier autonomy alignment + all prior team decisions

### Service Tree ID Can Be Required in Enterprise Tenants

**Task:** Georgia reported the Service Tree ID field is **required** (not optional) in her Azure tenant, blocking her app registration.

**Research Findings:**
- Some Azure/Entra ID tenants (especially Microsoft-internal and large enterprise) enforce Service Tree ID as a required field for all app registrations.
- The Service Tree portal is at https://aka.ms/servicetree — users sign in with org credentials, find their team's service node, and copy the ID.
- If a user doesn't have a service node, their Azure/IT admin can provide the ID or create a node.
- For PoC/testing, using an existing team service node is usually acceptable.

**Changes Made to `docs/copilot-studio-setup.md`:**
- Replaced the "Leave blank" guidance in the Step 3a table with a dual-path callout block covering both optional and required cases.
- Added step-by-step instructions for obtaining a Service Tree ID from the portal.
- Added fallback guidance (ask your IT admin) for users without a service node.

**Key Insight:** Enterprise tenant policies can make "optional" portal fields mandatory. Documentation for portal walkthroughs should always account for both states of any field that varies by tenant configuration, not just document the common case.
