namespace TrafficAccidents.Application.Common;

public sealed record Error(string Code, string Message);

public sealed class Result<T>
{
  public bool IsSuccess { get; }
  public T? Value { get; }
  public Error? Error { get; }

  private Result(bool isSuccess, T? value, Error? error)
  {
    IsSuccess = isSuccess;
    Value = value;
    Error = error;
  }

  public static Result<T> Ok(T value) => new(true, value, null);
  public static Result<T> Fail(string code, string message) =>
      new(false, default, new Error(code, message));
}
