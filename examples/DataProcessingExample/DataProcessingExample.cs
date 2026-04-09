using Flou;
using System.Text.Json;

// Example 2: Data processing — a multi-state machine with event-driven transitions,
// guard conditions, and a demonstration of serialization / lazy resumption.
//
// States:
//   ingesting ──(guard: data loaded)──► filtering ──(event: filter-complete)──► reporting ──► done
//                                                                            └─(guard: empty)──► empty-result (final)

public class Person
{
	public string Name { get; set; } = string.Empty;
	public int Age { get; set; }
}

// Handler: parses JSON from context variable "rawData" and stores the list back
public class IngestHandler : IStateHandler
{
	public Task ExecuteAsync(StateMachineContext context, CancellationToken ct = default)
	{
		var json = context.GetVariable("rawData") as string ?? "[]";
		Console.WriteLine("Parsing JSON data...");
		var people = JsonSerializer.Deserialize<List<Person>>(json) ?? new();
		Console.WriteLine($"Parsed {people.Count} records");
		// Store as JSON string so it survives serialization
		context.SetVariable("people", JsonSerializer.Serialize(people));
		context.SetVariable("dataLoaded", true);
		return Task.CompletedTask;
	}
}

// Handler: filters people by minimum age
public class FilterHandler : IStateHandler
{
	public Task ExecuteAsync(StateMachineContext context, CancellationToken ct = default)
	{
		var json = context.GetVariable<string>("people") ?? "[]";
		var people = JsonSerializer.Deserialize<List<Person>>(json) ?? new();
		var minAge = context.GetVariable<int>("minAge");
		Console.WriteLine($"Filtering: age >= {minAge}...");
		var filtered = people.Where(p => p.Age >= minAge).ToList();
		Console.WriteLine($"Filtered down to {filtered.Count} records");
		context.SetVariable("people", JsonSerializer.Serialize(filtered));
		context.SetVariable("filteredCount", filtered.Count);
		return Task.CompletedTask;
	}
}

// Handler: generates and stores a report string
public class ReportHandler : IStateHandler
{
	public Task ExecuteAsync(StateMachineContext context, CancellationToken ct = default)
	{
		var json = context.GetVariable<string>("people") ?? "[]";
		var people = JsonSerializer.Deserialize<List<Person>>(json) ?? new();
		Console.WriteLine("Generating report...");
		var report = $"Total: {people.Count}, Avg age: {(people.Count > 0 ? people.Average(p => p.Age) : 0):F1}, Names: {string.Join(", ", people.Select(p => p.Name))}";
		context.SetVariable("report", report);
		return Task.CompletedTask;
	}
}

public class DataProcessingExample
{
	public static async Task Main(string[] args)
	{
		Console.WriteLine("=== Flou Data Processing Example ===\n");

		var jsonData = """
			[
				{"Name":"Alice","Age":28},
				{"Name":"Bob","Age":35},
				{"Name":"Charlie","Age":22}
			]
			""";

		// Build definition
		var definition = new StateMachineBuilder((Id<IStateMachine>)"data-processing")
			.AddState("ingesting",    handler: new IngestHandler())
			.AddState("filtering",    handler: new FilterHandler())
			.AddState("reporting",    handler: new ReportHandler())
			.AddState("done",         isFinal: true)
			.AddState("empty-result", isFinal: true)
			// Auto-transition once data is loaded
			.AddTransition(
				"ingesting",
				"filtering",
				guard: ctx => ctx.GetVariable<bool>("dataLoaded")
			)
			// Filtering suspends here — caller must send "filter-complete" event
			.AddTransition(
				"filtering",
				"reporting",
				eventName: "filter-complete",
				guard: ctx => ctx.GetVariable<int>("filteredCount") > 0
			)
			.AddTransition(
				"filtering",
				"empty-result",
				eventName: "filter-complete",
				guard: ctx => ctx.GetVariable<int>("filteredCount") == 0
			)
			.AddTransition("reporting", "done")
			.SetInitialState("ingesting")
			.Build();

		// --- Phase 1: run until suspended ---
		var instance = new StateMachineInstance(definition, instanceId: "run-1");
		instance.Context.SetVariable("rawData", jsonData);
		instance.Context.SetVariable("minAge", 25);

		await instance.RunAsync();
		Console.WriteLine($"\nPhase 1 status: {instance.Context.Status} (in state: {instance.Context.CurrentStateId})");

		// --- Save to store & "hand off" to another process ---
		IStateMachineStore store = new InMemoryStateMachineStore();
		await store.SaveAsync(instance.Context);
		Console.WriteLine("\nContext saved to store — ready to hand off.");

		// --- Phase 2: restore from store and send the event ---
		Console.WriteLine("Restoring from store and sending 'filter-complete' event...");
		var restoredContext = await store.LoadAsync("run-1");
		var restoredInstance = new StateMachineInstance(definition, restoredContext!);

		var fired = await restoredInstance.TriggerAsync("filter-complete");
		Console.WriteLine($"Event fired: {fired}");

		// --- Results ---
		Console.WriteLine($"\n=== Results ===");
		Console.WriteLine($"Status:        {restoredInstance.Context.Status}");
		Console.WriteLine($"Final state:   {restoredInstance.Context.CurrentStateId}");
		Console.WriteLine($"States visited: {string.Join(" → ", restoredInstance.Context.StateHistory)}");
		Console.WriteLine($"Report:        {restoredInstance.Context.GetVariable<string>("report")}");
	}
}

// Minimal in-memory store used by this example.
// A real implementation would persist to a database, Redis, blob storage, etc.
public class InMemoryStateMachineStore : IStateMachineStore
{
	private readonly Dictionary<string, StateMachineContext> _store = new();

	public Task<StateMachineContext?> LoadAsync(string instanceId, CancellationToken ct = default)
		=> Task.FromResult(_store.TryGetValue(instanceId, out var ctx) ? ctx : null);

	public Task SaveAsync(StateMachineContext context, CancellationToken ct = default)
	{
		_store[context.InstanceId] = context;
		return Task.CompletedTask;
	}
}
