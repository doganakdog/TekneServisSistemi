namespace TeknikServisSistemi.Application.Services;

public enum ServiceErrorKind
{
    None = 0,
    Validation,
    NotFound,
    Conflict
}

public sealed record ServiceResult<T>(
    bool IsSuccess,
    T? Value,
    ServiceErrorKind ErrorKind,
    IDictionary<string, string[]>? Errors = null)
{
    public static ServiceResult<T> Success(T value) =>
        new(true, value, ServiceErrorKind.None);

    public static ServiceResult<T> NotFound(string message = "Kayıt bulunamadı.") =>
        new(false, default, ServiceErrorKind.NotFound, new Dictionary<string, string[]> { ["id"] = [message] });

    public static ServiceResult<T> Conflict(string field, string message) =>
        new(false, default, ServiceErrorKind.Conflict, new Dictionary<string, string[]> { [field] = [message] });

    public static ServiceResult<T> ValidationError(IDictionary<string, string[]> errors) =>
        new(false, default, ServiceErrorKind.Validation, errors);
}
