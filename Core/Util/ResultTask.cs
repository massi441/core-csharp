namespace Core.Util;

/// <summary>
/// A task whose value is a <see cref="Result{TError}"/>.
/// </summary>
/// <typeparam name="T">The type of the error value of the result.</typeparam>
public class ResultTask<T> : Task<Result<T>>
{
    public ResultTask(Func<Result<T>> function) : base(function)
    {

    }

    public ResultTask(Func<Result<T>> function, CancellationToken cancellationToken) : base(function, cancellationToken)
    {

    }

    public ResultTask(Func<Result<T>> function, TaskCreationOptions creationOptions) : base(function, creationOptions)
    {

    }

    public ResultTask(Func<Result<T>> function, CancellationToken cancellationToken, TaskCreationOptions creationOptions) : base(function, cancellationToken, creationOptions)
    {

    }

    public ResultTask(Func<object?, Result<T>> function, object? state) : base(function, state)
    {

    }

    public ResultTask(Func<object?, Result<T>> function, object? state, CancellationToken cancellationToken) : base(function, state, cancellationToken)
    {

    }

    public ResultTask(Func<object?, Result<T>> function, object? state, TaskCreationOptions creationOptions) : base(function, state, creationOptions)
    {

    }

    public ResultTask(Func<object?, Result<T>> function, object? state, CancellationToken cancellationToken, TaskCreationOptions creationOptions) : base(function, state, cancellationToken, creationOptions)
    {

    }
}

/// <summary>
/// A task whose value is a <see cref="Result{TData, TError}"/>.
/// </summary>
/// <typeparam name="TData">The type of the data value of the result.</typeparam>
/// <typeparam name="TError">The type of the error value of the result.</typeparam>
public class ResultTask<TData, TError> : Task<Result<TData, TError>>
{
    public ResultTask(Func<Result<TData, TError>> function) : base(function)
    {

    }

    public ResultTask(Func<Result<TData, TError>> function, CancellationToken cancellationToken) : base(function, cancellationToken)
    {

    }

    public ResultTask(Func<Result<TData, TError>> function, TaskCreationOptions creationOptions) : base(function, creationOptions)
    {

    }

    public ResultTask(Func<Result<TData, TError>> function, CancellationToken cancellationToken, TaskCreationOptions creationOptions) : base(function, cancellationToken, creationOptions)
    {

    }

    public ResultTask(Func<object?, Result<TData, TError>> function, object? state) : base(function, state)
    {

    }

    public ResultTask(Func<object?, Result<TData, TError>> function, object? state, CancellationToken cancellationToken) : base(function, state, cancellationToken)
    {

    }

    public ResultTask(Func<object?, Result<TData, TError>> function, object? state, TaskCreationOptions creationOptions) : base(function, state, creationOptions)
    {

    }

    public ResultTask(Func<object?, Result<TData, TError>> function, object? state, CancellationToken cancellationToken, TaskCreationOptions creationOptions) : base(function, state, cancellationToken, creationOptions)
    {

    }
}
