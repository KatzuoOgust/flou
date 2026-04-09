namespace Flou;

/// <summary>
/// Represents a state in a state machine — a named node the machine can occupy.
/// </summary>
public interface IState
{
	/// <summary>Unique identifier for this state within its <see cref="IStateMachine"/>.</summary>
	public Id<IState> Id { get; }

	/// <summary>Human-readable label (defaults to <see cref="Id"/> when not provided).</summary>
	public string? DisplayName { get; }

	/// <summary>
	/// When <c>true</c> the machine stops after entering this state and
	/// <see cref="StateMachineStatus"/> becomes <see cref="StateMachineStatus.Completed"/>.
	/// </summary>
	public bool IsFinal { get; }

	/// <summary>Optional handler that executes work while the machine occupies this state.</summary>
	public IStateHandler? Handler { get; }
}
