namespace Flou;

/// <summary>
/// Fluent builder for constructing a <see cref="StateMachineDefinition"/>.
/// </summary>
public class StateMachineBuilder
{
	private readonly Id<IStateMachine> _id;
	private Id<IState>? _initialStateId;
	private readonly List<IState> _states = new();
	private readonly List<ITransition> _transitions = new();

	public StateMachineBuilder(Id<IStateMachine> id)
	{
		_id = id;
	}

	/// <summary>Registers a state.</summary>
	public StateMachineBuilder AddState(
		Id<IState> id,
		string? displayName = null,
		bool isFinal = false,
		IStateHandler? handler = null)
	{
		_states.Add(new State(id, displayName, isFinal, handler));
		return this;
	}

	/// <summary>Registers a pre-built <see cref="IState"/> instance.</summary>
	public StateMachineBuilder AddState(IState state)
	{
		ArgumentNullException.ThrowIfNull(state);
		_states.Add(state);
		return this;
	}

	/// <summary>
	/// Registers a transition between two states.
	/// </summary>
	/// <param name="fromStateId">Origin state.</param>
	/// <param name="toStateId">Destination state.</param>
	/// <param name="eventName">
	/// When provided, the transition is event-driven (fires on <see cref="StateMachineInstance.TriggerAsync"/>).
	/// When <c>null</c>, the transition is automatic (evaluated after the state handler runs).
	/// </param>
	/// <param name="guard">Optional condition; transition fires only when this returns <c>true</c>.</param>
	/// <param name="priority">Higher values are evaluated first when multiple transitions are eligible.</param>
	public StateMachineBuilder AddTransition(
		Id<IState> fromStateId,
		Id<IState> toStateId,
		string? eventName = null,
		Func<StateMachineContext, bool>? guard = null,
		int priority = 0)
	{
		_transitions.Add(new Transition(fromStateId, toStateId, eventName, guard, priority));
		return this;
	}

	/// <summary>Registers a pre-built <see cref="ITransition"/> instance.</summary>
	public StateMachineBuilder AddTransition(ITransition transition)
	{
		ArgumentNullException.ThrowIfNull(transition);
		_transitions.Add(transition);
		return this;
	}

	/// <summary>Sets the ID of the state the machine will start in.</summary>
	public StateMachineBuilder SetInitialState(Id<IState> stateId)
	{
		_initialStateId = stateId;
		return this;
	}

	/// <summary>
	/// Validates the configuration and returns an immutable <see cref="StateMachineDefinition"/>.
	/// </summary>
	/// <exception cref="InvalidOperationException">
	/// Thrown when no initial state is set, or any transition references an unknown state.
	/// </exception>
	public StateMachineDefinition Build()
	{
		if (_initialStateId == null) throw Error.NoInitialStateSet();

		var stateIds = _states.Select(s => s.Id.Value).ToHashSet();

		if (!stateIds.Contains(_initialStateId.Value.Value))
			throw Error.UnknownInitialState(_initialStateId.Value.Value);

		foreach (var t in _transitions)
		{
			if (!stateIds.Contains(t.FromStateId.Value)) throw Error.UnknownSourceState(t.FromStateId.Value);
			if (!stateIds.Contains(t.ToStateId.Value)) throw Error.UnknownTargetState(t.ToStateId.Value);
		}

		return new StateMachineDefinition(_id, _initialStateId.Value, _states.AsReadOnly(), _transitions.AsReadOnly());
	}

	private static class Error
	{
		public static Exception NoInitialStateSet()
			=> new InvalidOperationException("Initial state must be set via SetInitialState().");

		public static Exception UnknownInitialState(string stateId)
			=> new InvalidOperationException($"Initial state '{stateId}' is not registered.");

		public static Exception UnknownSourceState(string stateId)
			=> new InvalidOperationException($"Transition references unknown source state '{stateId}'.");

		public static Exception UnknownTargetState(string stateId)
			=> new InvalidOperationException($"Transition references unknown target state '{stateId}'.");
	}
}
