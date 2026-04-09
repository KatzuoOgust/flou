# Flou

A lightweight, embeddable state machine engine for .NET. Define machines with a
fluent builder, run them in-process, and resume them across processes via a
serializable context snapshot.

## Quick start

```csharp
var definition = new StateMachineBuilder((Id<IStateMachine>)"order")
    .AddState("pending")
    .AddState("processing", handler: new ProcessOrderHandler())
    .AddState("done", isFinal: true)
    .AddTransition("pending", "processing", guard: ctx => ctx.HasVariable("orderId"))
    .AddTransition("processing", "done")
    .SetInitialState("pending")
    .Build();

var instance = new StateMachineInstance(definition, instanceId: "order-42");
instance.Context.SetVariable("orderId", "42");
await instance.RunAsync();

Console.WriteLine(instance.Context.Status); // Completed
```

## Key concepts

| Concept | Description |
|---|---|
| `StateMachineBuilder` | Fluent builder for an immutable `StateMachineDefinition` |
| `IState` | A named node the machine can occupy; optionally holds an `IStateHandler` |
| `IStateHandler` | Executes work while the machine is in a given state |
| `ITransition` | Directed edge with optional event name, guard, and priority |
| Guard | `Func<StateMachineContext, bool>` — evaluated before a transition fires |
| Event | Named signal injected via `StateMachineInstance.TriggerAsync(eventName)` |
| `StateMachineContext` | Serializable runtime snapshot: current state, variables, history, status |
| `IStateMachineStore` | Pluggable persistence for snapshots (DB, Redis, blob, …) |
| `IStateMachineSerializer` | Pluggable serialization for the context (JSON, MessagePack, …) |

## Transition types

**Automatic** — fires immediately after the state handler runs, when the guard
(if any) returns `true`.

**Event-driven** — waits for an external signal. The machine suspends with
`Status = WaitingForEvent` until `TriggerAsync(eventName)` is called.

## Distributed / resumable execution

```csharp
// 1. Run until the machine suspends (WaitingForEvent)
var instance = new StateMachineInstance(definition, instanceId: "run-1");
await instance.RunAsync();

// 2. Persist the context
await store.SaveAsync(instance.Context);

// 3. Later, in another process: restore and continue
var ctx = await store.LoadAsync("run-1");
var resumed = new StateMachineInstance(definition, ctx!);
await resumed.TriggerAsync("payment-received");
```

## Examples

See [`examples/`](examples/README.md) for runnable examples:

- **HelloWorld** — guard-driven automatic transitions (`make run-hello`)
- **DataProcessing** — event-driven transitions + serialization (`make run-data`)

## Build & test

Requires [.NET 10 SDK](https://dotnet.microsoft.com/download).

```
make build    # build the solution
make test     # run tests
make help     # list all targets
```

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md).
