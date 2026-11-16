using System.Diagnostics.CodeAnalysis;

namespace Core.Util;

/// <summary>
/// Represents a success or failure status of an operation, with an error value of type <typeparamref name="T"/> in case of failure.
/// </summary>
/// <typeparam name="TError">The type of the error value</typeparam>
public readonly struct Result<TError>
{
    private readonly TError? _error;
    private readonly bool _isFailed;

    public TError? Error => _error;

    [MemberNotNullWhen(false, nameof(Error))]
    public bool IsSuccess => !_isFailed;

    [MemberNotNullWhen(true, nameof(Error))]
    public bool IsFailed => _isFailed;

    private Result(TError error)
    {
        _error = error;
        _isFailed = true;
    }

    public static Result<TError> Success() => default;
    public static Result<TError> Failure(TError error) => new(error);
}

/// <summary>
/// Represents the result of an operation that can succeed or fail, with a data value of type <typeparamref name="TData"/> in case of success, and an error value of type <typeparamref name="TError"/> in case of failure.
/// </summary>
/// <remarks>A successful result contains data, while a failed result contains an error.</remarks>
/// <typeparam name="TData">The type of the data returned when the operation succeeds.</typeparam>
/// <typeparam name="TError">The type of the error returned when the operation fails.</typeparam>
public readonly struct Result<TData, TError>
{
    private readonly TData? _data;
    private readonly TError? _error;
    private readonly bool _isFailed;

    public TData? Data => _data;
    public TError? Error => _error;

    [MemberNotNullWhen(true, nameof(Data))]
    [MemberNotNullWhen(false, nameof(Error))]
    public bool IsSuccess => !_isFailed;

    [MemberNotNullWhen(true, nameof(Error))]
    [MemberNotNullWhen(false, nameof(Data))]
    public bool IsFailed => _isFailed;

    private Result(TData data)
    {
        _data = data;
    }

    private Result(TError error)
    {
        _error = error;
        _data = default;
        _isFailed = true;
    }

    public static Result<TData, TError> Success(TData data) => new(data);
    public static Result<TData, TError> Failure(TError error) => new(error);
}
