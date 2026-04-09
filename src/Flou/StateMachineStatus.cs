namespace Flou;

/// <summary>
/// Represents the execution status of a state machine instance.
/// </summary>
public enum StateMachineStatus
{
	/// <summary>The instance is actively running and evaluating transitions.</summary>
	Running,

	/// <summary>The instance has paused; it requires an external event to continue.</summary>
	WaitingForEvent,

	/// <summary>The instance has reached a final state and completed successfully.</summary>
	Completed,

	/// <summary>The instance has stopped due to an unhandled error.</summary>
	Faulted
}
