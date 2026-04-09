namespace Flou;

/// <summary>
/// A live, running state machine instance that combines an immutable
/// <see cref="IStateMachine"/> definition with a mutable, serializable
/// <see cref="StateMachineContext"/>.
///
/// <para>
/// For distributed or lazy execution: serialize <see cref="Context"/> via
/// <see cref="IStateMachineSerializer"/>, store it, then reconstruct this instance
/// in another process by passing the deserialized context to the constructor.
/// </para>
/// </summary>
public class StateMachineInstance
{
	public IStateMachine Definition { get; }
	public StateMachineContext Context { get; }

	public StateMachineInstance(IStateMachine definition, StateMachineContext context)
	{
		Definition = definition;
		Context = context;
	}

	/// <summary>
	/// Constructs a new instance, starting the context from the definition's initial state.
	/// </summary>
	public StateMachineInstance(IStateMachine definition, string instanceId)
		: this(definition, new StateMachineContext(instanceId, definition.Id, definition.InitialStateId))
	{
	}

	/// <summary>
	/// Runs the state machine until it reaches a final state, requires an external event,
	/// or faults. Safe to call on a previously suspended (WaitingForEvent) instance after
	/// injecting an event via <see cref="TriggerAsync"/>.
	/// </summary>
	public async Task RunAsync(CancellationToken ct = default)
	{
		if (Context.Status is StateMachineStatus.Completed or StateMachineStatus.Faulted)
			return;

		Context.Status = StateMachineStatus.Running;

		try
		{
			while (!ct.IsCancellationRequested)
			{
				var state = GetRequiredState(Context.CurrentStateId);

				if (state.Handler != null)
					await state.Handler.ExecuteAsync(Context, ct);

				if (state.IsFinal)
				{
					Context.Status = StateMachineStatus.Completed;
					return;
				}

				var autoTransition = FindAutoTransition(Context.CurrentStateId);
				if (autoTransition == null)
				{
					Context.Status = StateMachineStatus.WaitingForEvent;
					return;
				}

				Context.RecordTransition(autoTransition.ToStateId);
			}

			ct.ThrowIfCancellationRequested();
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex)
		{
			Context.Status = StateMachineStatus.Faulted;
			Context.ErrorMessage = ex.Message;
		}
	}

	/// <summary>
	/// Injects a named event into the current state, fires the first matching transition
	/// (by priority, then guard), and continues running via <see cref="RunAsync"/>.
	/// </summary>
	/// <returns>
	/// <c>true</c> if a matching transition was found and fired; <c>false</c> otherwise.
	/// </returns>
	public async Task<bool> TriggerAsync(string eventName, CancellationToken ct = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(eventName);

		if (Context.Status is StateMachineStatus.Completed or StateMachineStatus.Faulted)
			return false;

		var transition = Definition
			.GetTransitions(Context.CurrentStateId)
			.Where(t => t.EventName == eventName && (t.Guard == null || t.Guard(Context)))
			.OrderByDescending(t => t.Priority)
			.FirstOrDefault();

		if (transition == null)
			return false;

		Context.RecordTransition(transition.ToStateId);
		await RunAsync(ct);
		return true;
	}

	private ITransition? FindAutoTransition(Id<IState> fromStateId)
		=> Definition
			.GetTransitions(fromStateId)
			.Where(t => t.EventName == null && (t.Guard == null || t.Guard(Context)))
			.OrderByDescending(t => t.Priority)
			.FirstOrDefault();

	private IState GetRequiredState(Id<IState> id)
		=> Definition.GetState(id)
		   ?? throw new InvalidOperationException(
			   $"State '{id}' not found in definition '{Definition.Id}'.");
}
