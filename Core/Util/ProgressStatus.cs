using System.Diagnostics.CodeAnalysis;

namespace Core.Util;

/// <summary>
/// Represents the state of the current operation
/// </summary>
internal enum ProgressStatusState
{
    /// <summary>
    /// The operation is still in progress
    /// </summary>
    InProgress,

    /// <summary>
    /// The operation has successfully completed
    /// </summary>
    Completed,

    /// <summary>
    /// The operation has failed to complete
    /// </summary>
    Failed
}

/// <summary>
/// A structure representing the progress status of an operation,
/// with a failed status and status message
/// </summary>
public class ProgressStatus
{
    private ProgressStatusState State { get; init; }
    public string Message { get; internal init; } = string.Empty;

    public bool IsInProgress()
    {
        return State == ProgressStatusState.InProgress;
    }

    public bool IsCompleted()
    {
        return State == ProgressStatusState.Completed;
    }

    public bool IsFailed()
    {
        return State == ProgressStatusState.Failed;
    }

    public static ProgressStatus InProgress()
    {
        return new ProgressStatus()
        {
            State = ProgressStatusState.InProgress,
        };
    }

    public static ProgressStatus InProgress(string message)
    {
        return new ProgressStatus()
        {
            State = ProgressStatusState.InProgress,
            Message = message
        };
    }

    public static ProgressStatus Completed()
    {
        return new ProgressStatus()
        {
            State = ProgressStatusState.Completed,
        };
    }

    public static ProgressStatus Completed(string message)
    {
        return new ProgressStatus()
        {
            State = ProgressStatusState.Completed,
            Message = message
        };
    }

    public static ProgressStatus Failure(string errorMessage)
    {
        return new ProgressStatus()
        {
            State = ProgressStatusState.Failed,
            Message = errorMessage
        };
    }
}

/// <summary>
/// A structure representing the progress status of an operation, with a status message
/// for each step, and an error value of type <typeparamref name="TError"/> in case of failure
/// </summary>
/// <typeparam name="TError">The type of the error value</typeparam>
public readonly struct ProgressStatus<TError>
{
    private readonly ProgressStatusState _state;
    private readonly string? _message;
    private readonly TError? _error;

    public string Message => _message ?? string.Empty;
    public TError? Error => _error;

    private ProgressStatus(ProgressStatusState state, string message, TError? error = default)
    {
        _state = state;
        _message = message;
        _error = error;
    }

    public bool IsInProgress()
    {
        return _state == ProgressStatusState.InProgress;
    }

    public bool IsCompleted()
    {
        return _state == ProgressStatusState.Completed;
    }

    [MemberNotNullWhen(true, nameof(Error))]
    public bool IsFailed()
    {
        return _state == ProgressStatusState.Failed;
    }

    public static ProgressStatus<TError> InProgress(string message = "")
    {
        return new ProgressStatus<TError>(ProgressStatusState.InProgress, message);
    }

    public static ProgressStatus<TError> Completed(string message = "")
    {
        return new ProgressStatus<TError>(ProgressStatusState.Completed, message);
    }

    public static ProgressStatus<TError> Failure(TError error, string message = "")
    {
        return new ProgressStatus<TError>(ProgressStatusState.Failed, message, error);
    }
}
