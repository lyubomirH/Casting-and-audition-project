namespace CastingStars.Services.Common;

/// <summary>Резултат от операция в бизнес слоя: успех или съобщение за грешка.</summary>
public class ServiceResult
{
    protected ServiceResult(bool succeeded, string? error)
    {
        Succeeded = succeeded;
        Error = error;
    }

    public bool Succeeded { get; }
    public string? Error { get; }

    public static ServiceResult Success() => new(true, null);
    public static ServiceResult Failure(string error) => new(false, error);
}

/// <summary>Резултат от операция, който връща и стойност при успех.</summary>
public class ServiceResult<T> : ServiceResult
{
    private ServiceResult(bool succeeded, T? value, string? error) : base(succeeded, error)
    {
        Value = value;
    }

    public T? Value { get; }

    public static ServiceResult<T> Success(T value) => new(true, value, null);
    public static new ServiceResult<T> Failure(string error) => new(false, default, error);
}
