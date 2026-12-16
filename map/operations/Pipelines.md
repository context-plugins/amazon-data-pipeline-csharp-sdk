<!-- Generated file — do not edit; regenerated with the SDK. -->

# Pipelines — operations

Accessor: `client.Pipelines` · Source: `src/AmazonDataPipeline/Api/Pipelines.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePipeline

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePipeline(CreatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreatePipelineError>> CreatePipelineAsResult(CreatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePipelineRequest` | `src/AmazonDataPipeline/Requests/Pipelines/CreatePipelineRequest.cs` |
| `XAmzTargetAwsDataPipelinePipelinesApi` | `src/AmazonDataPipeline/Models/Enums/XAmzTargetAwsDataPipelinePipelinesApi.cs` |
| `CreatePipelineError` | `src/AmazonDataPipeline/Errors/CreatePipelineError.cs` |

### DeletePipeline

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePipeline(DeletePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeletePipelineError>> DeletePipelineAsResult(DeletePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePipelineRequest` | `src/AmazonDataPipeline/Requests/Pipelines/DeletePipelineRequest.cs` |
| `XAmzTargetDeletePipeline` | `src/AmazonDataPipeline/Models/Enums/XAmzTargetDeletePipeline.cs` |
| `DeletePipelineError` | `src/AmazonDataPipeline/Errors/DeletePipelineError.cs` |

### DescribePipelines

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePipelines(DescribePipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribePipelinesError>> DescribePipelinesAsResult(DescribePipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribePipelinesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePipelinesRequest` | `src/AmazonDataPipeline/Requests/Pipelines/DescribePipelinesRequest.cs` |
| `XAmzTargetDescribePipelines` | `src/AmazonDataPipeline/Models/Enums/XAmzTargetDescribePipelines.cs` |
| `DescribePipelinesError` | `src/AmazonDataPipeline/Errors/DescribePipelinesError.cs` |

### ListPipelines

- **Auth**: `options.Sigv4`
- **Signature**: `ListPipelines(ListPipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListPipelinesError>> ListPipelinesAsResult(ListPipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPipelinesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPipelinesRequest` | `src/AmazonDataPipeline/Requests/Pipelines/ListPipelinesRequest.cs` |
| `XAmzTargetListPipelines` | `src/AmazonDataPipeline/Models/Enums/XAmzTargetListPipelines.cs` |
| `ListPipelinesError` | `src/AmazonDataPipeline/Errors/ListPipelinesError.cs` |

