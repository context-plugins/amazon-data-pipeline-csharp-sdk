<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonDataPipeline/Api/Operations.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ActivatePipeline

- **Auth**: `options.Sigv4`
- **Signature**: `ActivatePipeline(ActivatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ActivatePipelineError>> ActivatePipelineAsResult(ActivatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ActivatePipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActivatePipelineRequest` | `src/AmazonDataPipeline/Requests/Operations/ActivatePipelineRequest.cs` |
| `XAmzTarget` | `src/AmazonDataPipeline/Models/Enums/XAmzTarget.cs` |
| `ActivatePipelineError` | `src/AmazonDataPipeline/Errors/ActivatePipelineError.cs` |

### DeactivatePipeline

- **Auth**: `options.Sigv4`
- **Signature**: `DeactivatePipeline(DeactivatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeactivatePipelineError>> DeactivatePipelineAsResult(DeactivatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeactivatePipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeactivatePipelineRequest` | `src/AmazonDataPipeline/Requests/Operations/DeactivatePipelineRequest.cs` |
| `XAmzTargetDeactivatePipeline` | `src/AmazonDataPipeline/Models/Enums/XAmzTargetDeactivatePipeline.cs` |
| `DeactivatePipelineError` | `src/AmazonDataPipeline/Errors/DeactivatePipelineError.cs` |

### EvaluateExpression

- **Auth**: `options.Sigv4`
- **Signature**: `EvaluateExpression(EvaluateExpressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, EvaluateExpressionError>> EvaluateExpressionAsResult(EvaluateExpressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EvaluateExpressionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EvaluateExpressionRequest` | `src/AmazonDataPipeline/Requests/Operations/EvaluateExpressionRequest.cs` |
| `XAmzTargetEvaluateExpression` | `src/AmazonDataPipeline/Models/Enums/XAmzTargetEvaluateExpression.cs` |
| `EvaluateExpressionError` | `src/AmazonDataPipeline/Errors/EvaluateExpressionError.cs` |

### PollForTask

- **Auth**: `options.Sigv4`
- **Signature**: `PollForTask(PollForTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PollForTaskError>> PollForTaskAsResult(PollForTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PollForTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PollForTaskRequest` | `src/AmazonDataPipeline/Requests/Operations/PollForTaskRequest.cs` |
| `XAmzTargetPollForTask` | `src/AmazonDataPipeline/Models/Enums/XAmzTargetPollForTask.cs` |
| `PollForTaskError` | `src/AmazonDataPipeline/Errors/PollForTaskError.cs` |

### QueryObjects

- **Auth**: `options.Sigv4`
- **Signature**: `QueryObjects(QueryObjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, QueryObjectsError>> QueryObjectsAsResult(QueryObjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<QueryObjectsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `QueryObjectsRequest` | `src/AmazonDataPipeline/Requests/Operations/QueryObjectsRequest.cs` |
| `XAmzTargetQueryObjects` | `src/AmazonDataPipeline/Models/Enums/XAmzTargetQueryObjects.cs` |
| `QueryObjectsError` | `src/AmazonDataPipeline/Errors/QueryObjectsError.cs` |

### ReportTaskProgress

- **Auth**: `options.Sigv4`
- **Signature**: `ReportTaskProgress(ReportTaskProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ReportTaskProgressError>> ReportTaskProgressAsResult(ReportTaskProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReportTaskProgressError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReportTaskProgressRequest` | `src/AmazonDataPipeline/Requests/Operations/ReportTaskProgressRequest.cs` |
| `XAmzTargetReportTaskProgress` | `src/AmazonDataPipeline/Models/Enums/XAmzTargetReportTaskProgress.cs` |
| `ReportTaskProgressError` | `src/AmazonDataPipeline/Errors/ReportTaskProgressError.cs` |

### ReportTaskRunnerHeartbeat

- **Auth**: `options.Sigv4`
- **Signature**: `ReportTaskRunnerHeartbeat(ReportTaskRunnerHeartbeatRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ReportTaskRunnerHeartbeatError>> ReportTaskRunnerHeartbeatAsResult(ReportTaskRunnerHeartbeatRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReportTaskRunnerHeartbeatError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReportTaskRunnerHeartbeatRequest` | `src/AmazonDataPipeline/Requests/Operations/ReportTaskRunnerHeartbeatRequest.cs` |
| `XAmzTargetReportTaskRunnerHeartbeat` | `src/AmazonDataPipeline/Models/Enums/XAmzTargetReportTaskRunnerHeartbeat.cs` |
| `ReportTaskRunnerHeartbeatError` | `src/AmazonDataPipeline/Errors/ReportTaskRunnerHeartbeatError.cs` |

### SetStatus

- **Auth**: `options.Sigv4`
- **Signature**: `SetStatus(SetStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SetStatusError>> SetStatusAsResult(SetStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SetStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetStatusRequest` | `src/AmazonDataPipeline/Requests/Operations/SetStatusRequest.cs` |
| `XAmzTargetSetStatus` | `src/AmazonDataPipeline/Models/Enums/XAmzTargetSetStatus.cs` |
| `SetStatusError` | `src/AmazonDataPipeline/Errors/SetStatusError.cs` |

### SetTaskStatus

- **Auth**: `options.Sigv4`
- **Signature**: `SetTaskStatus(SetTaskStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SetTaskStatusError>> SetTaskStatusAsResult(SetTaskStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SetTaskStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetTaskStatusRequest` | `src/AmazonDataPipeline/Requests/Operations/SetTaskStatusRequest.cs` |
| `XAmzTargetSetTaskStatus` | `src/AmazonDataPipeline/Models/Enums/XAmzTargetSetTaskStatus.cs` |
| `SetTaskStatusError` | `src/AmazonDataPipeline/Errors/SetTaskStatusError.cs` |

