<!-- Generated file — do not edit; regenerated with the SDK. -->

# PipelineRuns — operations

Accessor: `client.PipelineRuns` · Source: `src/AmazonDataPipeline/Api/PipelineRuns.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ActivatePipeline2

- **Auth**: `options.Sigv4`
- **Signature**: `ActivatePipeline2(ActivatePipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ActivatePipeline2Error>> ActivatePipeline2AsResult(ActivatePipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ActivatePipeline2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActivatePipeline2Request` | `src/AmazonDataPipeline/Requests/PipelineRuns/ActivatePipeline2Request.cs` |
| `XAmzTarget` | `src/AmazonDataPipeline/Models/Enums/XAmzTarget.cs` |
| `ActivatePipeline2Error` | `src/AmazonDataPipeline/Errors/ActivatePipeline2Error.cs` |

### DeactivatePipeline2

- **Auth**: `options.Sigv4`
- **Signature**: `DeactivatePipeline2(DeactivatePipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeactivatePipeline2Error>> DeactivatePipeline2AsResult(DeactivatePipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeactivatePipeline2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeactivatePipeline2Request` | `src/AmazonDataPipeline/Requests/PipelineRuns/DeactivatePipeline2Request.cs` |
| `XAmzTargetDeactivatePipeline` | `src/AmazonDataPipeline/Models/Enums/XAmzTargetDeactivatePipeline.cs` |
| `DeactivatePipeline2Error` | `src/AmazonDataPipeline/Errors/DeactivatePipeline2Error.cs` |

### DescribeObjects

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeObjects(DescribeObjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeObjectsError>> DescribeObjectsAsResult(DescribeObjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeObjectsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeObjectsRequest` | `src/AmazonDataPipeline/Requests/PipelineRuns/DescribeObjectsRequest.cs` |
| `XAmzTargetDescribeObjects` | `src/AmazonDataPipeline/Models/Enums/XAmzTargetDescribeObjects.cs` |
| `DescribeObjectsError` | `src/AmazonDataPipeline/Errors/DescribeObjectsError.cs` |

### QueryObjects2

- **Auth**: `options.Sigv4`
- **Signature**: `QueryObjects2(QueryObjects2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, QueryObjects2Error>> QueryObjects2AsResult(QueryObjects2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<QueryObjects2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `QueryObjects2Request` | `src/AmazonDataPipeline/Requests/PipelineRuns/QueryObjects2Request.cs` |
| `XAmzTargetQueryObjects` | `src/AmazonDataPipeline/Models/Enums/XAmzTargetQueryObjects.cs` |
| `QueryObjects2Error` | `src/AmazonDataPipeline/Errors/QueryObjects2Error.cs` |

