using System;
using System.Collections.Generic;
using System.Linq;

namespace RssReader.Application.Services;

public sealed class Result
{
	public bool IsSuccess { get; }
	public IReadOnlyList<AppError> Errors { get; }

	private Result(bool isSuccess, IReadOnlyList<AppError> errors)
	{
		IsSuccess = isSuccess;
		Errors = errors;
	}

	public static Result Success()
	{
		return new Result(true, Array.Empty<AppError>());
	}

	public static Result Failure(params AppError[] errors)
	{
		return new Result(false, errors);
	}
}

public sealed class Result<T>
{
	public bool IsSuccess { get; }
	public T? Value { get; }
	public IReadOnlyList<AppError> Errors { get; }

	private Result(bool isSuccess, T? value, IReadOnlyList<AppError> errors)
	{
		IsSuccess = isSuccess;
		Value = value;
		Errors = errors;
	}

	public static Result<T> Success(T value)
	{
		return new Result<T>(true, value, Array.Empty<AppError>());
	}

	public static Result<T> Failure(params AppError[] errors)
	{
		return new Result<T>(false, default, errors);
	}
}
