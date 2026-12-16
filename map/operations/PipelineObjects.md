<!-- Generated file — do not edit; regenerated with the SDK. -->

# PipelineObjects — operations

Accessor: `client.PipelineObjects` · Source: `src/AmazonDataPipeline/Api/PipelineObjects.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetPipelineDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `GetPipelineDefinition(GetPipelineDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetPipelineDefinitionError>> GetPipelineDefinitionAsResult(GetPipelineDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPipelineDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPipelineDefinitionRequest` | `src/AmazonDataPipeline/Requests/PipelineObjects/GetPipelineDefinitionRequest.cs` |
| `XAmzTargetAwsDataPipelinePipelineObjectsApi` | `src/AmazonDataPipeline/Models/Enums/XAmzTargetAwsDataPipelinePipelineObjectsApi.cs` |
| `GetPipelineDefinitionError` | `src/AmazonDataPipeline/Errors/GetPipelineDefinitionError.cs` |

### PutPipelineDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `PutPipelineDefinition(PutPipelineDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutPipelineDefinitionError>> PutPipelineDefinitionAsResult(PutPipelineDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutPipelineDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutPipelineDefinitionRequest` | `src/AmazonDataPipeline/Requests/PipelineObjects/PutPipelineDefinitionRequest.cs` |
| `XAmzTargetPutPipelineDefinition` | `src/AmazonDataPipeline/Models/Enums/XAmzTargetPutPipelineDefinition.cs` |
| `PutPipelineDefinitionError` | `src/AmazonDataPipeline/Errors/PutPipelineDefinitionError.cs` |

### ValidatePipelineDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `ValidatePipelineDefinition(ValidatePipelineDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ValidatePipelineDefinitionError>> ValidatePipelineDefinitionAsResult(ValidatePipelineDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ValidatePipelineDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ValidatePipelineDefinitionRequest` | `src/AmazonDataPipeline/Requests/PipelineObjects/ValidatePipelineDefinitionRequest.cs` |
| `XAmzTargetValidatePipelineDefinition` | `src/AmazonDataPipeline/Models/Enums/XAmzTargetValidatePipelineDefinition.cs` |
| `ValidatePipelineDefinitionError` | `src/AmazonDataPipeline/Errors/ValidatePipelineDefinitionError.cs` |

