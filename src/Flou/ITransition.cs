namespace Flou;

/// <summary>
/// Represents a directed edge between two states in a state machine.
/// A transition fires when its <see cref="EventName"/> is triggered (if set)
/// and its <see cref="Guard"/> evaluates to <c>true</c> (if set).
/// </summary>
public interface ITransition
{
	/// <summary>The state this transition originates from.</summary>
	public Id<IState> FromStateId { get; }

	/// <summary>The state this transition leads to.</summary>
	public Id<IState> ToStateId { get; }

	/// <summary>
	/// When non-null, the transition is event-driven and only fires when
	/// <see cref="IStateMachineInstance.TriggerAsync"/> is called with this name.
	/// When <c>null</c>, the transition is automatic and evaluated after each state handler execution.
	/// </summary>
	public string? EventName { get; }

	/// <summary>
	/// Optional condition evaluated before the transition fires.
	/// When <c>null</c> the transition always fires (subject to <see cref="EventName"/>).
	/// </summary>
	public Func<StateMachineContext, bool>? Guard { get; }

	/// <summary>
	/// Determines evaluation order when multiple transitions are eligible.
	/// Higher values are evaluated first.
	/// </summary>
	public int Priority { get; }
}
