using Flou;

// Example 1: Hello World — a simple 3-state machine driven by guard conditions.
//
// States:   idle ──► greeting ──► done
// Triggers: automatic transitions evaluated after each state handler

// Handler: converts the stored message to uppercase
public class ToUpperHandler : IStateHandler
{
	public Task ExecuteAsync(StateMachineContext context, CancellationToken ct = default)
	{
		var message = context.GetVariable<string>("message") ?? string.Empty;
		Console.WriteLine($"Converting '{message}' to uppercase...");
		context.SetVariable("message", message.ToUpper());
		return Task.CompletedTask;
	}
}

// Handler: appends a suffix and prints the final message
public class PrintHandler : IStateHandler
{
	public Task ExecuteAsync(StateMachineContext context, CancellationToken ct = default)
	{
		var message = context.GetVariable<string>("message") ?? string.Empty;
		var result = message + "!!!";
		Console.WriteLine($"Output: {result}");
		context.SetVariable("message", result);
		return Task.CompletedTask;
	}
}

public class HelloWorldExample
{
	public static async Task Main(string[] args)
	{
		Console.WriteLine("=== Flou Hello World Example ===\n");

		// Build the state machine definition (reusable across many instances)
		var definition = new StateMachineBuilder((Id<IStateMachine>)"greeting-machine")
			.AddState("idle")
			.AddState("greeting", handler: new ToUpperHandler())
			.AddState("printing", handler: new PrintHandler())
			.AddState("done", isFinal: true)
			.AddTransition(
				"idle",
				"greeting",
				guard: ctx => ctx.HasVariable("message")
			)
			.AddTransition("greeting", "printing")   // automatic (no guard, fires immediately)
			.AddTransition("printing", "done")        // automatic
			.SetInitialState("idle")
			.Build();

		// Create an instance, set the initial input variable, then run
		var instance = new StateMachineInstance(definition, instanceId: "greeting-1");
		instance.Context.SetVariable("message", "hello world");

		var started = DateTime.UtcNow;
		await instance.RunAsync();

		Console.WriteLine($"\n=== Results ===");
		Console.WriteLine($"Status:        {instance.Context.Status}");
		Console.WriteLine($"Final state:   {instance.Context.CurrentStateId}");
		Console.WriteLine($"States visited: {string.Join(" → ", instance.Context.StateHistory)}");
		Console.WriteLine($"Duration:      {(DateTime.UtcNow - started).TotalMilliseconds:F1}ms");
	}
}

