# Web Module Contract

**Owner of:** Blazor rendering, input, presentation timing and offline/remote session adapters.  
**Must not own:** poker legality, chip movement, AI strategy or tournament rules.

## Client direction

Blazor WebAssembly is the product client. The interface uses a simple pixel-2D presentation.
There is no second client framework in the project direction.

## Structure

```text
Apps/Poker.Web/
├── Features/
│   ├── Table/
│   │   ├── TablePage.razor
│   │   ├── TableFelt.razor
│   │   ├── SeatView.razor
│   │   ├── BoardView.razor
│   │   ├── ActionDock.razor
│   │   ├── RangeGrid.razor
│   │   ├── HandLog.razor
│   │   └── BotAssignments.razor
│   └── Tournament/
├── Sessions/
│   ├── ITableClientSession.cs
│   ├── OfflineTableClientSession.cs
│   └── RemoteTableClientSession.cs
├── Layout/
└── wwwroot/
```

Create only the files needed by the current slice.

## Session boundary

Razor components interact with `ITableClientSession` through:

- personalized immutable view models;
- legal-action view models;
- command submission;
- presentation/public event stream;
- explicit debug controls available only in development mode.

Offline and remote sessions expose the same UI-facing semantics. They may differ in transport and
latency, not poker behavior.

`OfflineTableClientSession` calls `Poker.Application` input ports in-process.
`RemoteTableClientSession` translates the same UI requests to versioned protocol messages. Razor
components do not reference `Poker.Table`, `Poker.AI` or `Poker.Tournament` directly.

## Legacy reuse

Reuse from BlazorTester:

- felt/table CSS and responsive layout;
- seat positioning and seat visual states;
- board, action dock, toolbar and hand-log markup;
- range-grid hover interaction;
- bot-assignment and auto-deal UX;
- fullscreen, icons, sprite and suitable static assets.

Replace:

- direct `new GameState()` construction;
- mutable raw-state binding;
- action sizing inferred inside Razor;
- runtime player-subclass checks;
- direct static strategy-data loading;
- default display of every seat's hole cards.

## Presentation timing

Animation delay, auto-deal pacing and fake bot thinking are UI/application concerns. Long-running
loops are cancellable and disposed when navigation/session changes. Tests use controllable time.

## Security and privacy

- Production view models contain only authorized information.
- Debug reveal requires explicit development configuration.
- Remote mode never downloads authoritative hidden state and hides it in CSS.
- Client validation improves UX but never replaces server/table validation.

## Verification

Cross-cutting TDD, test-level and test-double rules are owned by `../TESTING.md`.

- Component tests for view/action mapping.
- Playwright flows for a complete hand, bot assignment, auto-deal and reconnect later.
- Screenshot/visual regression for felt, seats and action dock at supported viewport sizes.
- Architecture tests preventing Razor/components from referencing legacy game types.
