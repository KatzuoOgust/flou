namespace Flou;

/// <summary>
/// Concrete implementation of <see cref="ITransition"/>.
/// </summary>
public class Transition : ITransition
{
	public Id<IState> FromStateId { get; }
	public Id<IState> ToStateId { get; }
	public string? EventName { get; }
	public Func<StateMachineContext, bool>? Guard { get; }
	public int Priority { get; }

	public Transition(
		Id<IState> fromStateId,
		Id<IState> toStateId,
		string? eventName = null,
		Func<StateMachineContext, bool>? guard = null,
		int priority = 0)
	{
		FromStateId = fromStateId;
		ToStateId = toStateId;
		EventName = eventName;
		Guard = guard;
		Priority = priority;
	}
}
