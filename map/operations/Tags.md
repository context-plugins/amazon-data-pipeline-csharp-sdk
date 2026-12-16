<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonDataPipeline/Api/Tags.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddTags

- **Auth**: `options.Sigv4`
- **Signature**: `AddTags(AddTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AddTagsError>> AddTagsAsResult(AddTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddTagsRequest` | `src/AmazonDataPipeline/Requests/Tags/AddTagsRequest.cs` |
| `XAmzTargetAwsDataPipelineTagsApi` | `src/AmazonDataPipeline/Models/Enums/XAmzTargetAwsDataPipelineTagsApi.cs` |
| `AddTagsError` | `src/AmazonDataPipeline/Errors/AddTagsError.cs` |

### RemoveTags

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveTags(RemoveTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveTagsError>> RemoveTagsAsResult(RemoveTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveTagsRequest` | `src/AmazonDataPipeline/Requests/Tags/RemoveTagsRequest.cs` |
| `XAmzTargetRemoveTags` | `src/AmazonDataPipeline/Models/Enums/XAmzTargetRemoveTags.cs` |
| `RemoveTagsError` | `src/AmazonDataPipeline/Errors/RemoveTagsError.cs` |

