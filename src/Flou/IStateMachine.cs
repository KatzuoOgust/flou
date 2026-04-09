namespace Flou;

/// <summary>
/// Defines the structure of a state machine: its states, transitions, and initial state.
/// Implementations are immutable and reused across many <see cref="IStateMachineInstance"/>s.
/// </summary>
public interface IStateMachine
{
	/// <summary>Unique identifier for this state machine definition.</summary>
	public Id<IStateMachine> Id { get; }

	/// <summary>The ID of the state the machine starts in.</summary>
	public Id<IState> InitialStateId { get; }

	/// <summary>All states registered in this definition.</summary>
	public IReadOnlyList<IState> States { get; }

	/// <summary>All transitions registered in this definition.</summary>
	public IReadOnlyList<ITransition> Transitions { get; }

	/// <summary>Returns the state with the given ID, or <c>null</c> if not found.</summary>
	public IState? GetState(Id<IState> id);

	/// <summary>Returns all transitions whose <see cref="ITransition.FromStateId"/> matches <paramref name="fromStateId"/>.</summary>
	public IEnumerable<ITransition> GetTransitions(Id<IState> fromStateId);
}
