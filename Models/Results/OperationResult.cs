using System.Collections.Generic;
using System.Linq; 
public class OperationResult<T>
{
    public bool Success { get; private set; }

    public T Value { get; private set; }

    public IReadOnlyList<string> Errors { get; private set; }

    private OperationResult()
    {
    }

    public static OperationResult<T> Ok(T value)
    {
        return new OperationResult<T>
        {
            Success = true,
            Value = value,
            Errors = new List<string>()
        };
    }

    public static OperationResult<T> Fail(
        IEnumerable<string> errors)
    {
        return new OperationResult<T>
        {
            Success = false,
            Value = default(T),
            Errors = errors.ToList()
        };
    }
}