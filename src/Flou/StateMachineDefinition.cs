namespace Flou;

/// <summary>
/// Immutable state machine definition. Create instances via <see cref="StateMachineBuilder"/>.
/// A single definition can be shared across many <see cref="StateMachineInstance"/>s.
/// </summary>
public class StateMachineDefinition : IStateMachine
{
	private readonly Dictionary<Id<IState>, IState> _statesById;
	private readonly ILookup<Id<IState>, ITransition> _transitionsByFrom;

	public Id<IStateMachine> Id { get; }
	public Id<IState> InitialStateId { get; }
	public IReadOnlyList<IState> States { get; }
	public IReadOnlyList<ITransition> Transitions { get; }

	internal StateMachineDefinition(
		Id<IStateMachine> id,
		Id<IState> initialStateId,
		IReadOnlyList<IState> states,
		IReadOnlyList<ITransition> transitions)
	{
		Id = id;
		InitialStateId = initialStateId;
		States = states;
		Transitions = transitions;
		_statesById = states.ToDictionary(s => s.Id);
		_transitionsByFrom = transitions.ToLookup(t => t.FromStateId);
	}

	public IState? GetState(Id<IState> id)
		=> _statesById.GetValueOrDefault(id.Value);

	public IEnumerable<ITransition> GetTransitions(Id<IState> fromStateId)
		=> _transitionsByFrom[fromStateId.Value];
}
