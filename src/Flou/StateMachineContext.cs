using System.Text.Json;
using System.Text.Json.Serialization;

namespace Flou;

/// <summary>
/// Holds the serializable runtime state of a state machine instance.
/// This is the only data that needs to be persisted for distributed or lazy execution —
/// the definition (<see cref="IStateMachine"/>) is reconstructed from code.
/// </summary>
public class StateMachineContext
{
	/// <summary>Unique identifier for this running instance.</summary>
	public string InstanceId { get; set; } = string.Empty;

	/// <summary>Identifier of the <see cref="IStateMachine"/> definition this instance runs.</summary>
	public Id<IStateMachine> MachineId { get; set; }

	/// <summary>The state the instance is currently in.</summary>
	public Id<IState> CurrentStateId { get; set; }

	/// <summary>Current execution status.</summary>
	public StateMachineStatus Status { get; set; } = StateMachineStatus.Running;

	/// <summary>Ordered list of state IDs visited during execution (most-recent last).</summary>
	public List<Id<IState>> StateHistory { get; set; } = new();

	/// <summary>
	/// Named variables shared across states. Values must be serializable by the
	/// <see cref="IStateMachineSerializer"/> in use.
	/// </summary>
	public Dictionary<string, object?> Variables { get; set; } = new();

	/// <summary>Set when <see cref="Status"/> is <see cref="StateMachineStatus.Faulted"/>.</summary>
	public string? ErrorMessage { get; set; }

	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

	[JsonConstructor]
	public StateMachineContext() { }

	public StateMachineContext(string instanceId, Id<IStateMachine> machineId, Id<IState> initialStateId)
	{
		InstanceId = instanceId;
		MachineId = machineId;
		CurrentStateId = initialStateId;
		CreatedAt = DateTime.UtcNow;
		UpdatedAt = DateTime.UtcNow;
	}

	public void SetVariable(string key, object? value)
	{
		Variables[key] = value;
		UpdatedAt = DateTime.UtcNow;
	}

	public object? GetVariable(string key)
		=> Variables.TryGetValue(key, out var value) ? value : null;

	/// <summary>
	/// Returns the variable cast to <typeparamref name="T"/>.
	/// Handles <see cref="JsonElement"/> values produced by JSON deserialization transparently.
	/// </summary>
	public T? GetVariable<T>(string key)
	{
		if (!Variables.TryGetValue(key, out var value))
			return default;

		if (value is T typed)
			return typed;

		if (value is JsonElement element)
			return element.Deserialize<T>();

		try { return (T?)Convert.ChangeType(value, typeof(T)); }
		catch { return default; }
	}

	public bool HasVariable(string key) => Variables.ContainsKey(key);

	internal void RecordTransition(Id<IState> toStateId)
	{
		StateHistory.Add(CurrentStateId);
		CurrentStateId = toStateId;
		UpdatedAt = DateTime.UtcNow;
	}
}
