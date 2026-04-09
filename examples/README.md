# Flou Examples

This folder contains practical examples demonstrating how to use the Flou state machine engine.

## Examples

### 1. HelloWorldExample.cs
**Demonstrates:** A simple 3-state machine with guard-driven automatic transitions.

- Defining states and transitions with the fluent `StateMachineBuilder`
- Attaching `IStateHandler` implementations to states for work execution
- Using guard conditions to control automatic transitions
- Inspecting `StateMachineContext` after completion

**State flow:** `idle` → `greeting` → `printing` → `done`

### 2. DataProcessingExample.cs
**Demonstrates:** A multi-state machine combining guards, event-driven transitions, and serialization for distributed/lazy execution.

- Suspending execution (`WaitingForEvent`) when no automatic transition is eligible
- Resuming execution by triggering a named event (`TriggerAsync`)
- Serializing the runtime context with `JsonStateMachineSerializer` (snapshot)
- Deserializing the snapshot and continuing in a new `StateMachineInstance` — simulating hand-off to another process

**State flow:**
```
ingesting ──(guard)──► filtering ──(event: filter-complete, guard: count>0)──► reporting ──► done
                                 └──(event: filter-complete, guard: count==0)──► empty-result
```

## Key Concepts

| Concept | Description |
|---|---|
| `IState` | A named node the machine can occupy; optionally holds an `IStateHandler` |
| `IStateHandler` | Executes work while the machine is in a state |
| `ITransition` | A directed edge with an optional event name, optional guard, and priority |
| Guard | `Func<StateMachineContext, bool>` — condition evaluated before a transition fires |
| Event | Named signal injected via `StateMachineInstance.TriggerAsync(eventName)` |
| `StateMachineContext` | Serializable runtime snapshot: current state, variables, history, status |
| `IStateMachineSerializer` | Pluggable interface to serialize/deserialize context (JSON, MessagePack, etc.) |
| `IStateMachineStore` | Pluggable interface to persist and load serialized snapshots |
| `StateMachineBuilder` | Fluent builder for constructing an immutable `StateMachineDefinition` |
| `StateMachineInstance` | Live runtime that pairs a definition with a context |

## Distributed / Lazy Execution Pattern

```csharp
// 1. Run until the machine suspends (WaitingForEvent)
var instance = new StateMachineInstance(definition, instanceId: "run-1");
instance.Context.SetVariable("input", myData);
await instance.RunAsync();                // suspends when no auto-transition matches

// 2. Save context to the store (DB, Redis, blob storage…)
await store.SaveAsync(instance.Context);

// 3. Later / elsewhere: restore and continue
var ctx = await store.LoadAsync("run-1");
var resumed = new StateMachineInstance(definition, ctx!);  // definition re-created from code
await resumed.TriggerAsync("payment-received");            // fires event, resumes RunAsync loop
```

