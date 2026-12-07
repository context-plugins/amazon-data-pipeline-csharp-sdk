using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonDataPipeline.Core.ErrorResponse;
using AmazonDataPipeline.Core.Models;

namespace AmazonDataPipeline.Errors;

public sealed class ReportTaskRunnerHeartbeatError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReportTaskRunnerHeartbeatError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReportTaskRunnerHeartbeatError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReportTaskRunnerHeartbeatError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ReportTaskRunnerHeartbeatError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ReportTaskRunnerHeartbeatError)} holds no value.");
    }

    private static Task<ReportTaskRunnerHeartbeatError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 500 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ReportTaskRunnerHeartbeatError> Response { get; } = new(Create);
}
