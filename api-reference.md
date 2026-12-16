# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonDataPipelineClient](src/AmazonDataPipeline/AmazonDataPipelineClient.cs)

## Operations

> Source: [Operations](src/AmazonDataPipeline/Api/Operations.cs)

<details>
<summary><code>Task ActivatePipeline(ActivatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Validates the specified pipeline and starts processing pipeline tasks. If the pipeline does not pass validation, activation fails. If you need to pause the pipeline to investigate an issue with a component, such as a data source or script, call DeactivatePipeline. To activate a finished pipeline, modify the end date for the pipeline and then activate it. POST / HTTP/1.1 Content-Type: application/x-amz-json-1.1 X-Amz-Target: DataPipeline.ActivatePipeline Content-Length: 39 Host: datapipeline.us-east-1.amazonaws.com X-Amz-Date: Mon, 12 Nov 2012 17:49:52 GMT Authorization: AuthParams {"pipelineId": "df-06372391ZG65EXAMPLE"} HTTP/1.1 200 x-amzn-RequestId: ee19d5bf-074e-11e2-af6f-6bc7a6be60d9 Content-Type: application/x-amz-json-1.1 Content-Length: 2 Date: Mon, 12 Nov 2012 17:50:53 GMT {}

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ActivatePipeline(new ActivatePipelineRequest
    {
        XAmzTarget = XAmzTarget.DataPipelineActivatePipeline,
    });
}
catch (ApiException<ActivatePipelineError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ActivatePipelineAsResult(new ActivatePipelineRequest
{
    XAmzTarget = XAmzTarget.DataPipelineActivatePipeline,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ActivatePipelineRequest](src/AmazonDataPipeline/Requests/Operations/ActivatePipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[ActivatePipelineError](src/AmazonDataPipeline/Errors/ActivatePipelineError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ActivatePipelineError&gt;&gt; ActivatePipelineAsResult(ActivatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeactivatePipeline(DeactivatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deactivates the specified running pipeline. The pipeline is set to the DEACTIVATING state until the deactivation process completes. To resume a deactivated pipeline, use ActivatePipeline. By default, the pipeline resumes from the last completed execution. Optionally, you can specify the date and time to resume the pipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeactivatePipeline(new DeactivatePipelineRequest
    {
        XAmzTarget = XAmzTargetDeactivatePipeline.DataPipelineDeactivatePipeline,
    });
}
catch (ApiException<DeactivatePipelineError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeactivatePipelineAsResult(new DeactivatePipelineRequest
{
    XAmzTarget = XAmzTargetDeactivatePipeline.DataPipelineDeactivatePipeline,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeactivatePipelineRequest](src/AmazonDataPipeline/Requests/Operations/DeactivatePipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[DeactivatePipelineError](src/AmazonDataPipeline/Errors/DeactivatePipelineError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeactivatePipelineError&gt;&gt; DeactivatePipelineAsResult(DeactivatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EvaluateExpression(EvaluateExpressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Task runners call EvaluateExpression to evaluate a string in the context of the specified object. For example, a task runner can evaluate SQL queries stored in Amazon S3. POST / HTTP/1.1 Content-Type: application/x-amz-json-1.1 X-Amz-Target: DataPipeline.DescribePipelines Content-Length: 164 Host: datapipeline.us-east-1.amazonaws.com X-Amz-Date: Mon, 12 Nov 2012 17:49:52 GMT Authorization: AuthParams {"pipelineId": "df-08785951KAKJEXAMPLE", "objectId": "Schedule", "expression": "Transform started at #{startDateTime} and finished at #{endDateTime}"} x-amzn-RequestId: 02870eb7-0736-11e2-af6f-6bc7a6be60d9 Content-Type: application/x-amz-json-1.1 Content-Length: 103 Date: Mon, 12 Nov 2012 17:50:53 GMT {"evaluatedExpression": "Transform started at 2012-12-12T00:00:00 and finished at 2012-12-21T18:00:00"}

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.EvaluateExpression(new EvaluateExpressionRequest
    {
        XAmzTarget = XAmzTargetEvaluateExpression.DataPipelineEvaluateExpression,
    });
}
catch (ApiException<EvaluateExpressionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.EvaluateExpressionAsResult(new EvaluateExpressionRequest
{
    XAmzTarget = XAmzTargetEvaluateExpression.DataPipelineEvaluateExpression,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EvaluateExpressionRequest](src/AmazonDataPipeline/Requests/Operations/EvaluateExpressionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[EvaluateExpressionError](src/AmazonDataPipeline/Errors/EvaluateExpressionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, EvaluateExpressionError&gt;&gt; EvaluateExpressionAsResult(EvaluateExpressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PollForTask(PollForTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Task runners call PollForTask to receive a task to perform from AWS Data Pipeline. The task runner specifies which tasks it can perform by setting a value for the workerGroup parameter. The task returned can come from any of the pipelines that match the workerGroup value passed in by the task runner and that was launched using the IAM user credentials specified by the task runner. If tasks are ready in the work queue, PollForTask returns a response immediately. If no tasks are available in the queue, PollForTask uses long-polling and holds on to a poll connection for up to a 90 seconds, during which time the first newly scheduled task is handed to the task runner. To accomodate this, set the socket timeout in your task runner to 90 seconds. The task runner should not call PollForTask again on the same workerGroup until it receives a response, and this can take up to 90 seconds. POST / HTTP/1.1 Content-Type: application/x-amz-json-1.1 X-Amz-Target: DataPipeline.PollForTask Content-Length: 59 Host: datapipeline.us-east-1.amazonaws.com X-Amz-Date: Mon, 12 Nov 2012 17:49:52 GMT Authorization: AuthParams {"workerGroup": "MyworkerGroup", "hostname": "example.com"} x-amzn-RequestId: 41c71

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PollForTask(new PollForTaskRequest
    {
        XAmzTarget = XAmzTargetPollForTask.DataPipelinePollForTask,
    });
}
catch (ApiException<PollForTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PollForTaskAsResult(new PollForTaskRequest
{
    XAmzTarget = XAmzTargetPollForTask.DataPipelinePollForTask,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PollForTaskRequest](src/AmazonDataPipeline/Requests/Operations/PollForTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[PollForTaskError](src/AmazonDataPipeline/Errors/PollForTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PollForTaskError&gt;&gt; PollForTaskAsResult(PollForTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task QueryObjects(QueryObjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Queries the specified pipeline for the names of objects that match the specified set of conditions. POST / HTTP/1.1 Content-Type: application/x-amz-json-1.1 X-Amz-Target: DataPipeline.QueryObjects Content-Length: 123 Host: datapipeline.us-east-1.amazonaws.com X-Amz-Date: Mon, 12 Nov 2012 17:49:52 GMT Authorization: AuthParams {"pipelineId": "df-06372391ZG65EXAMPLE", "query": {"selectors": [ ] }, "sphere": "INSTANCE", "marker": "", "limit": 10} x-amzn-RequestId: 14d704c1-0775-11e2-af6f-6bc7a6be60d9 Content-Type: application/x-amz-json-1.1 Content-Length: 72 Date: Mon, 12 Nov 2012 17:50:53 GMT {"hasMoreResults": false, "ids": ["@SayHello_1_2012-09-25T17:00:00"] }

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.QueryObjects(new QueryObjectsRequest
    {
        XAmzTarget = XAmzTargetQueryObjects.DataPipelineQueryObjects,
    });
}
catch (ApiException<QueryObjectsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.QueryObjectsAsResult(new QueryObjectsRequest
{
    XAmzTarget = XAmzTargetQueryObjects.DataPipelineQueryObjects,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[QueryObjectsRequest](src/AmazonDataPipeline/Requests/Operations/QueryObjectsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[QueryObjectsError](src/AmazonDataPipeline/Errors/QueryObjectsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, QueryObjectsError&gt;&gt; QueryObjectsAsResult(QueryObjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ReportTaskProgress(ReportTaskProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Task runners call ReportTaskProgress when assigned a task to acknowledge that it has the task. If the web service does not receive this acknowledgement within 2 minutes, it assigns the task in a subsequent PollForTask call. After this initial acknowledgement, the task runner only needs to report progress every 15 minutes to maintain its ownership of the task. You can change this reporting time from 15 minutes by specifying a reportProgressTimeout field in your pipeline. If a task runner does not report its status after 5 minutes, AWS Data Pipeline assumes that the task runner is unable to process the task and reassigns the task in a subsequent response to PollForTask. Task runners should call ReportTaskProgress every 60 seconds. POST / HTTP/1.1 Content-Type: application/x-amz-json-1.1 X-Amz-Target: DataPipeline.ReportTaskProgress Content-Length: 832 Host: datapipeline.us-east-1.amazonaws.com X-Amz-Date: Mon, 12 Nov 2012 17:49:52 GMT Authorization: AuthParams {"taskId": "aaGgHT4LuH0T0Y0oLrJRjas5qH0d8cDPADxqq3tn+zCWGELkCdV2JprLreXm1oxeP5EFZHFLJ69kjSsLYE0iYHYBYVGBrB+E/pYq7ANEEeGJFnSBMRiXZVA+8UJ3OzcInvXeinqBmBaKwii7hnnKb/AXjXiNTXyxgydX1KAyg1AxkwBYG4cfPYMZbuEbQJFJvv5C/2+GVXz1w94nKYTeUee

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ReportTaskProgress(new ReportTaskProgressRequest
    {
        XAmzTarget = XAmzTargetReportTaskProgress.DataPipelineReportTaskProgress,
    });
}
catch (ApiException<ReportTaskProgressError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ReportTaskProgressAsResult(new ReportTaskProgressRequest
{
    XAmzTarget = XAmzTargetReportTaskProgress.DataPipelineReportTaskProgress,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ReportTaskProgressRequest](src/AmazonDataPipeline/Requests/Operations/ReportTaskProgressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[ReportTaskProgressError](src/AmazonDataPipeline/Errors/ReportTaskProgressError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ReportTaskProgressError&gt;&gt; ReportTaskProgressAsResult(ReportTaskProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ReportTaskRunnerHeartbeat(ReportTaskRunnerHeartbeatRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Task runners call ReportTaskRunnerHeartbeat every 15 minutes to indicate that they are operational. If the AWS Data Pipeline Task Runner is launched on a resource managed by AWS Data Pipeline, the web service can use this call to detect when the task runner application has failed and restart a new instance. POST / HTTP/1.1 Content-Type: application/x-amz-json-1.1 X-Amz-Target: DataPipeline.ReportTaskRunnerHeartbeat Content-Length: 84 Host: datapipeline.us-east-1.amazonaws.com X-Amz-Date: Mon, 12 Nov 2012 17:49:52 GMT Authorization: AuthParams {"taskrunnerId": "1234567890", "workerGroup": "wg-12345", "hostname": "example.com"} Status: x-amzn-RequestId: b3104dc5-0734-11e2-af6f-6bc7a6be60d9 Content-Type: application/x-amz-json-1.1 Content-Length: 20 Date: Mon, 12 Nov 2012 17:50:53 GMT {"terminate": false}

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ReportTaskRunnerHeartbeat(new ReportTaskRunnerHeartbeatRequest
    {
        XAmzTarget = XAmzTargetReportTaskRunnerHeartbeat.DataPipelineReportTaskRunnerHeartbeat,
    });
}
catch (ApiException<ReportTaskRunnerHeartbeatError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ReportTaskRunnerHeartbeatAsResult(new ReportTaskRunnerHeartbeatRequest
{
    XAmzTarget = XAmzTargetReportTaskRunnerHeartbeat.DataPipelineReportTaskRunnerHeartbeat,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ReportTaskRunnerHeartbeatRequest](src/AmazonDataPipeline/Requests/Operations/ReportTaskRunnerHeartbeatRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[ReportTaskRunnerHeartbeatError](src/AmazonDataPipeline/Errors/ReportTaskRunnerHeartbeatError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ReportTaskRunnerHeartbeatError&gt;&gt; ReportTaskRunnerHeartbeatAsResult(ReportTaskRunnerHeartbeatRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetStatus(SetStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Requests that the status of the specified physical or logical pipeline objects be updated in the specified pipeline. This update might not occur immediately, but is eventually consistent. The status that can be set depends on the type of object (for example, DataNode or Activity). You cannot perform this operation on FINISHED pipelines and attempting to do so returns InvalidRequestException. POST / HTTP/1.1 Content-Type: application/x-amz-json-1.1 X-Amz-Target: DataPipeline.SetStatus Content-Length: 100 Host: datapipeline.us-east-1.amazonaws.com X-Amz-Date: Mon, 12 Nov 2012 17:49:52 GMT Authorization: AuthParams {"pipelineId": "df-0634701J7KEXAMPLE", "objectIds": ["o-08600941GHJWMBR9E2"], "status": "pause"} x-amzn-RequestId: e83b8ab7-076a-11e2-af6f-6bc7a6be60d9 Content-Type: application/x-amz-json-1.1 Content-Length: 0 Date: Mon, 12 Nov 2012 17:50:53 GMT Unexpected response: 200, OK, undefined

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SetStatus(new SetStatusRequest { XAmzTarget = XAmzTargetSetStatus.DataPipelineSetStatus });
}
catch (ApiException<SetStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SetStatusAsResult(new SetStatusRequest
{
    XAmzTarget = XAmzTargetSetStatus.DataPipelineSetStatus,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetStatusRequest](src/AmazonDataPipeline/Requests/Operations/SetStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[SetStatusError](src/AmazonDataPipeline/Errors/SetStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SetStatusError&gt;&gt; SetStatusAsResult(SetStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetTaskStatus(SetTaskStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Task runners call SetTaskStatus to notify AWS Data Pipeline that a task is completed and provide information about the final status. A task runner makes this call regardless of whether the task was sucessful. A task runner does not need to call SetTaskStatus for tasks that are canceled by the web service during a call to ReportTaskProgress. POST / HTTP/1.1 Content-Type: application/x-amz-json-1.1 X-Amz-Target: DataPipeline.SetTaskStatus Content-Length: 847 Host: datapipeline.us-east-1.amazonaws.com X-Amz-Date: Mon, 12 Nov 2012 17:49:52 GMT Authorization: AuthParams {"taskId": "aaGgHT4LuH0T0Y0oLrJRjas5qH0d8cDPADxqq3tn+zCWGELkCdV2JprLreXm1oxeP5EFZHFLJ69kjSsLYE0iYHYBYVGBrB+E/pYq7ANEEeGJFnSBMRiXZVA+8UJ3OzcInvXeinqBmBaKwii7hnnKb/AXjXiNTXyxgydX1KAyg1AxkwBYG4cfPYMZbuEbQJFJvv5C/2+GVXz1w94nKYTeUeepwUOFOuRLS6JVtZoYwpF56E+Yfk1IcGpFOvCZ01B4Bkuu7x3J+MD/j6kJgZLAgbCJQtI3eiW3kdGmX0p0I2BdY1ZsX6b4UiSvM3OMj6NEHJCJL4E0ZfitnhCoe24Kvjo6C2hFbZq+ei/HPgSXBQMSagkr4vS9c0ChzxH2+LNYvec6bY4kymkaZI1dvOzmpa0FcnGf5AjSK4GpsViZ/ujz6zxFv81qBXzjF0/4M1775rjV1VUdyKaixiA/sJiACNezqZqETidp8d24BDPRhGsj6pBCrnelqGFrk/gXEXUsJ+xwMifRC8UVwiKekpAvHUywVk7Ku4jH/n3i2VoLRP6FXwpUbelu34iiZ9czpXyLtyPKwxa87dlrnRVURwkcVjOt2Mcrcaqe+cbWHvNR

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SetTaskStatus(new SetTaskStatusRequest
    {
        XAmzTarget = XAmzTargetSetTaskStatus.DataPipelineSetTaskStatus,
    });
}
catch (ApiException<SetTaskStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SetTaskStatusAsResult(new SetTaskStatusRequest
{
    XAmzTarget = XAmzTargetSetTaskStatus.DataPipelineSetTaskStatus,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetTaskStatusRequest](src/AmazonDataPipeline/Requests/Operations/SetTaskStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[SetTaskStatusError](src/AmazonDataPipeline/Errors/SetTaskStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SetTaskStatusError&gt;&gt; SetTaskStatusAsResult(SetTaskStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PipelineObjects

> Source: [PipelineObjects](src/AmazonDataPipeline/Api/PipelineObjects.cs)

<details>
<summary><code>Task GetPipelineDefinition(GetPipelineDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the definition of the specified pipeline. You can call GetPipelineDefinition to retrieve the pipeline definition that you provided using PutPipelineDefinition. POST / HTTP/1.1 Content-Type: application/x-amz-json-1.1 X-Amz-Target: DataPipeline.GetPipelineDefinition Content-Length: 40 Host: datapipeline.us-east-1.amazonaws.com X-Amz-Date: Mon, 12 Nov 2012 17:49:52 GMT Authorization: AuthParams {"pipelineId": "df-06372391ZG65EXAMPLE"} x-amzn-RequestId: e28309e5-0776-11e2-8a14-21bb8a1f50ef Content-Type: application/x-amz-json-1.1 Content-Length: 890 Date: Mon, 12 Nov 2012 17:50:53 GMT {"pipelineObjects": [ {"fields": [ {"key": "workerGroup", "stringValue": "workerGroup"} ], "id": "Default", "name": "Default"}, {"fields": [ {"key": "startDateTime", "stringValue": "2012-09-25T17:00:00"}, {"key": "type", "stringValue": "Schedule"}, {"key": "period", "stringValue": "1 hour"}, {"key": "endDateTime", "stringValue": "2012-09-25T18:00:00"} ], "id": "Schedule", "name": "Schedule"}, {"fields": [ {"key": "schedule", "refValue": "Schedule"}, {"key": "command", "stringValue": "echo hello"}, {"key": "parent", "refValue": "Default"}, {"key": "type", "stringValue": "ShellCommandActivity"} ], "id

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PipelineObjects.GetPipelineDefinition(new GetPipelineDefinitionRequest
    {
        XAmzTarget = XAmzTargetAwsDataPipelinePipelineObjectsApi.DataPipelineGetPipelineDefinition,
    });
}
catch (ApiException<GetPipelineDefinitionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PipelineObjects.GetPipelineDefinitionAsResult(new GetPipelineDefinitionRequest
{
    XAmzTarget = XAmzTargetAwsDataPipelinePipelineObjectsApi.DataPipelineGetPipelineDefinition,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPipelineDefinitionRequest](src/AmazonDataPipeline/Requests/PipelineObjects/GetPipelineDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[GetPipelineDefinitionError](src/AmazonDataPipeline/Errors/GetPipelineDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetPipelineDefinitionError&gt;&gt; GetPipelineDefinitionAsResult(GetPipelineDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutPipelineDefinition(PutPipelineDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds tasks, schedules, and preconditions to the specified pipeline. You can use PutPipelineDefinition to populate a new pipeline. PutPipelineDefinition also validates the configuration as it adds it to the pipeline. Changes to the pipeline are saved unless one of the following three validation errors exists in the pipeline. An object is missing a name or identifier field. A string or reference field is empty. The number of objects in the pipeline exceeds the maximum allowed objects. The pipeline is in a FINISHED state. Pipeline object definitions are passed to the PutPipelineDefinition action and returned by the GetPipelineDefinition action. Example 1 This example sets an valid pipeline configuration and returns success. POST / HTTP/1.1 Content-Type: application/x-amz-json-1.1 X-Amz-Target: DataPipeline.PutPipelineDefinition Content-Length: 914 Host: datapipeline.us-east-1.amazonaws.com X-Amz-Date: Mon, 12 Nov 2012 17:49:52 GMT Authorization: AuthParams {"pipelineId": "df-0937003356ZJEXAMPLE", "pipelineObjects": [ {"id": "Default", "name": "Default", "fields": [ {"key": "workerGroup", "stringValue": "workerGroup"} ] }, {"id": "Schedule", "name": "Schedule", "fields": [ {"key": "sta

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PipelineObjects.PutPipelineDefinition(new PutPipelineDefinitionRequest
    {
        XAmzTarget = XAmzTargetPutPipelineDefinition.DataPipelinePutPipelineDefinition,
    });
}
catch (ApiException<PutPipelineDefinitionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PipelineObjects.PutPipelineDefinitionAsResult(new PutPipelineDefinitionRequest
{
    XAmzTarget = XAmzTargetPutPipelineDefinition.DataPipelinePutPipelineDefinition,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutPipelineDefinitionRequest](src/AmazonDataPipeline/Requests/PipelineObjects/PutPipelineDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[PutPipelineDefinitionError](src/AmazonDataPipeline/Errors/PutPipelineDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutPipelineDefinitionError&gt;&gt; PutPipelineDefinitionAsResult(PutPipelineDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ValidatePipelineDefinition(ValidatePipelineDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Validates the specified pipeline definition to ensure that it is well formed and can be run without error. Example 1 This example sets an valid pipeline configuration and returns success. POST / HTTP/1.1 Content-Type: application/x-amz-json-1.1 X-Amz-Target: DataPipeline.ValidatePipelineDefinition Content-Length: 936 Host: datapipeline.us-east-1.amazonaws.com X-Amz-Date: Mon, 12 Nov 2012 17:49:52 GMT Authorization: AuthParams {"pipelineId": "df-06372391ZG65EXAMPLE", "pipelineObjects": [ {"id": "Default", "name": "Default", "fields": [ {"key": "workerGroup", "stringValue": "MyworkerGroup"} ] }, {"id": "Schedule", "name": "Schedule", "fields": [ {"key": "startDateTime", "stringValue": "2012-09-25T17:00:00"}, {"key": "type", "stringValue": "Schedule"}, {"key": "period", "stringValue": "1 hour"}, {"key": "endDateTime", "stringValue": "2012-09-25T18:00:00"} ] }, {"id": "SayHello", "name": "SayHello", "fields": [ {"key": "type", "stringValue": "ShellCommandActivity"}, {"key": "command", "stringValue": "echo hello"}, {"key": "parent", "refValue": "Default"}, {"key": "schedule", "refValue": "Schedule"} ] } ] } x-amzn-RequestId: 92c9f347-0776-11e2-8a14-21bb8a1f50ef Content-Type: application

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PipelineObjects.ValidatePipelineDefinition(new ValidatePipelineDefinitionRequest
    {
        XAmzTarget = XAmzTargetValidatePipelineDefinition.DataPipelineValidatePipelineDefinition,
    });
}
catch (ApiException<ValidatePipelineDefinitionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PipelineObjects.ValidatePipelineDefinitionAsResult(new ValidatePipelineDefinitionRequest
{
    XAmzTarget = XAmzTargetValidatePipelineDefinition.DataPipelineValidatePipelineDefinition,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ValidatePipelineDefinitionRequest](src/AmazonDataPipeline/Requests/PipelineObjects/ValidatePipelineDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[ValidatePipelineDefinitionError](src/AmazonDataPipeline/Errors/ValidatePipelineDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ValidatePipelineDefinitionError&gt;&gt; ValidatePipelineDefinitionAsResult(ValidatePipelineDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PipelineRuns

> Source: [PipelineRuns](src/AmazonDataPipeline/Api/PipelineRuns.cs)

<details>
<summary><code>Task ActivatePipeline2(ActivatePipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Validates the specified pipeline and starts processing pipeline tasks. If the pipeline does not pass validation, activation fails. If you need to pause the pipeline to investigate an issue with a component, such as a data source or script, call DeactivatePipeline. To activate a finished pipeline, modify the end date for the pipeline and then activate it. POST / HTTP/1.1 Content-Type: application/x-amz-json-1.1 X-Amz-Target: DataPipeline.ActivatePipeline Content-Length: 39 Host: datapipeline.us-east-1.amazonaws.com X-Amz-Date: Mon, 12 Nov 2012 17:49:52 GMT Authorization: AuthParams {"pipelineId": "df-06372391ZG65EXAMPLE"} HTTP/1.1 200 x-amzn-RequestId: ee19d5bf-074e-11e2-af6f-6bc7a6be60d9 Content-Type: application/x-amz-json-1.1 Content-Length: 2 Date: Mon, 12 Nov 2012 17:50:53 GMT {}

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PipelineRuns.ActivatePipeline2(new ActivatePipeline2Request
    {
        XAmzTarget = XAmzTarget.DataPipelineActivatePipeline,
    });
}
catch (ApiException<ActivatePipeline2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PipelineRuns.ActivatePipeline2AsResult(new ActivatePipeline2Request
{
    XAmzTarget = XAmzTarget.DataPipelineActivatePipeline,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ActivatePipeline2Request](src/AmazonDataPipeline/Requests/PipelineRuns/ActivatePipeline2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[ActivatePipeline2Error](src/AmazonDataPipeline/Errors/ActivatePipeline2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ActivatePipeline2Error&gt;&gt; ActivatePipeline2AsResult(ActivatePipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeactivatePipeline2(DeactivatePipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deactivates the specified running pipeline. The pipeline is set to the DEACTIVATING state until the deactivation process completes. To resume a deactivated pipeline, use ActivatePipeline. By default, the pipeline resumes from the last completed execution. Optionally, you can specify the date and time to resume the pipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PipelineRuns.DeactivatePipeline2(new DeactivatePipeline2Request
    {
        XAmzTarget = XAmzTargetDeactivatePipeline.DataPipelineDeactivatePipeline,
    });
}
catch (ApiException<DeactivatePipeline2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PipelineRuns.DeactivatePipeline2AsResult(new DeactivatePipeline2Request
{
    XAmzTarget = XAmzTargetDeactivatePipeline.DataPipelineDeactivatePipeline,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeactivatePipeline2Request](src/AmazonDataPipeline/Requests/PipelineRuns/DeactivatePipeline2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[DeactivatePipeline2Error](src/AmazonDataPipeline/Errors/DeactivatePipeline2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeactivatePipeline2Error&gt;&gt; DeactivatePipeline2AsResult(DeactivatePipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeObjects(DescribeObjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the object definitions for a set of objects associated with the pipeline. Object definitions are composed of a set of fields that define the properties of the object. POST / HTTP/1.1 Content-Type: application/x-amz-json-1.1 X-Amz-Target: DataPipeline.DescribeObjects Content-Length: 98 Host: datapipeline.us-east-1.amazonaws.com X-Amz-Date: Mon, 12 Nov 2012 17:49:52 GMT Authorization: AuthParams {"pipelineId": "df-06372391ZG65EXAMPLE", "objectIds": ["Schedule"], "evaluateExpressions": true} x-amzn-RequestId: 4c18ea5d-0777-11e2-8a14-21bb8a1f50ef Content-Type: application/x-amz-json-1.1 Content-Length: 1488 Date: Mon, 12 Nov 2012 17:50:53 GMT {"hasMoreResults": false, "pipelineObjects": [ {"fields": [ {"key": "startDateTime", "stringValue": "2012-12-12T00:00:00"}, {"key": "parent", "refValue": "Default"}, {"key": "@sphere", "stringValue": "COMPONENT"}, {"key": "type", "stringValue": "Schedule"}, {"key": "period", "stringValue": "1 hour"}, {"key": "endDateTime", "stringValue": "2012-12-21T18:00:00"}, {"key": "@version", "stringValue": "1"}, {"key": "@status", "stringValue": "PENDING"}, {"key": "@pipelineId", "stringValue": "df-06372391ZG65EXAMPLE"} ], "id": "Schedule", "name": "Sch

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PipelineRuns.DescribeObjects(new DescribeObjectsRequest
    {
        XAmzTarget = XAmzTargetDescribeObjects.DataPipelineDescribeObjects,
    });
}
catch (ApiException<DescribeObjectsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PipelineRuns.DescribeObjectsAsResult(new DescribeObjectsRequest
{
    XAmzTarget = XAmzTargetDescribeObjects.DataPipelineDescribeObjects,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeObjectsRequest](src/AmazonDataPipeline/Requests/PipelineRuns/DescribeObjectsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[DescribeObjectsError](src/AmazonDataPipeline/Errors/DescribeObjectsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeObjectsError&gt;&gt; DescribeObjectsAsResult(DescribeObjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task QueryObjects2(QueryObjects2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Queries the specified pipeline for the names of objects that match the specified set of conditions. POST / HTTP/1.1 Content-Type: application/x-amz-json-1.1 X-Amz-Target: DataPipeline.QueryObjects Content-Length: 123 Host: datapipeline.us-east-1.amazonaws.com X-Amz-Date: Mon, 12 Nov 2012 17:49:52 GMT Authorization: AuthParams {"pipelineId": "df-06372391ZG65EXAMPLE", "query": {"selectors": [ ] }, "sphere": "INSTANCE", "marker": "", "limit": 10} x-amzn-RequestId: 14d704c1-0775-11e2-af6f-6bc7a6be60d9 Content-Type: application/x-amz-json-1.1 Content-Length: 72 Date: Mon, 12 Nov 2012 17:50:53 GMT {"hasMoreResults": false, "ids": ["@SayHello_1_2012-09-25T17:00:00"] }

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PipelineRuns.QueryObjects2(new QueryObjects2Request
    {
        XAmzTarget = XAmzTargetQueryObjects.DataPipelineQueryObjects,
    });
}
catch (ApiException<QueryObjects2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PipelineRuns.QueryObjects2AsResult(new QueryObjects2Request
{
    XAmzTarget = XAmzTargetQueryObjects.DataPipelineQueryObjects,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[QueryObjects2Request](src/AmazonDataPipeline/Requests/PipelineRuns/QueryObjects2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[QueryObjects2Error](src/AmazonDataPipeline/Errors/QueryObjects2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, QueryObjects2Error&gt;&gt; QueryObjects2AsResult(QueryObjects2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Pipelines

> Source: [Pipelines](src/AmazonDataPipeline/Api/Pipelines.cs)

<details>
<summary><code>Task CreatePipeline(CreatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new, empty pipeline. Use PutPipelineDefinition to populate the pipeline. POST / HTTP/1.1 Content-Type: application/x-amz-json-1.1 X-Amz-Target: DataPipeline.CreatePipeline Content-Length: 91 Host: datapipeline.us-east-1.amazonaws.com X-Amz-Date: Mon, 12 Nov 2012 17:49:52 GMT Authorization: AuthParams {"name": "myPipeline", "uniqueId": "123456789", "description": "This is my first pipeline"} HTTP/1.1 200 x-amzn-RequestId: b16911ce-0774-11e2-af6f-6bc7a6be60d9 Content-Type: application/x-amz-json-1.1 Content-Length: 40 Date: Mon, 12 Nov 2012 17:50:53 GMT {"pipelineId": "df-06372391ZG65EXAMPLE"}

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Pipelines.CreatePipeline(new CreatePipelineRequest
    {
        XAmzTarget = XAmzTargetAwsDataPipelinePipelinesApi.DataPipelineCreatePipeline,
    });
}
catch (ApiException<CreatePipelineError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Pipelines.CreatePipelineAsResult(new CreatePipelineRequest
{
    XAmzTarget = XAmzTargetAwsDataPipelinePipelinesApi.DataPipelineCreatePipeline,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePipelineRequest](src/AmazonDataPipeline/Requests/Pipelines/CreatePipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[CreatePipelineError](src/AmazonDataPipeline/Errors/CreatePipelineError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreatePipelineError&gt;&gt; CreatePipelineAsResult(CreatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeletePipeline(DeletePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a pipeline, its pipeline definition, and its run history. AWS Data Pipeline attempts to cancel instances associated with the pipeline that are currently being processed by task runners. Deleting a pipeline cannot be undone. You cannot query or restore a deleted pipeline. To temporarily pause a pipeline instead of deleting it, call SetStatus with the status set to PAUSE on individual components. Components that are paused by SetStatus can be resumed. POST / HTTP/1.1 Content-Type: application/x-amz-json-1.1 X-Amz-Target: DataPipeline.DeletePipeline Content-Length: 50 Host: datapipeline.us-east-1.amazonaws.com X-Amz-Date: Mon, 12 Nov 2012 17:49:52 GMT Authorization: AuthParams {"pipelineId": "df-06372391ZG65EXAMPLE"} x-amzn-RequestId: b7a88c81-0754-11e2-af6f-6bc7a6be60d9 Content-Type: application/x-amz-json-1.1 Content-Length: 0 Date: Mon, 12 Nov 2012 17:50:53 GMT Unexpected response: 200, OK, undefined

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Pipelines.DeletePipeline(new DeletePipelineRequest
    {
        XAmzTarget = XAmzTargetDeletePipeline.DataPipelineDeletePipeline,
    });
}
catch (ApiException<DeletePipelineError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Pipelines.DeletePipelineAsResult(new DeletePipelineRequest
{
    XAmzTarget = XAmzTargetDeletePipeline.DataPipelineDeletePipeline,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePipelineRequest](src/AmazonDataPipeline/Requests/Pipelines/DeletePipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[DeletePipelineError](src/AmazonDataPipeline/Errors/DeletePipelineError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeletePipelineError&gt;&gt; DeletePipelineAsResult(DeletePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribePipelines(DescribePipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves metadata about one or more pipelines. The information retrieved includes the name of the pipeline, the pipeline identifier, its current state, and the user account that owns the pipeline. Using account credentials, you can retrieve metadata about pipelines that you or your IAM users have created. If you are using an IAM user account, you can retrieve metadata about only those pipelines for which you have read permissions. To retrieve the full pipeline definition instead of metadata about the pipeline, call GetPipelineDefinition. POST / HTTP/1.1 Content-Type: application/x-amz-json-1.1 X-Amz-Target: DataPipeline.DescribePipelines Content-Length: 70 Host: datapipeline.us-east-1.amazonaws.com X-Amz-Date: Mon, 12 Nov 2012 17:49:52 GMT Authorization: AuthParams {"pipelineIds": ["df-08785951KAKJEXAMPLE"] } x-amzn-RequestId: 02870eb7-0736-11e2-af6f-6bc7a6be60d9 Content-Type: application/x-amz-json-1.1 Content-Length: 767 Date: Mon, 12 Nov 2012 17:50:53 GMT {"pipelineDescriptionList": [ {"description": "This is my first pipeline", "fields": [ {"key": "@pipelineState", "stringValue": "SCHEDULED"}, {"key": "description", "stringValue": "This is my first pipeline"}, {"key": "name",

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Pipelines.DescribePipelines(new DescribePipelinesRequest
    {
        XAmzTarget = XAmzTargetDescribePipelines.DataPipelineDescribePipelines,
    });
}
catch (ApiException<DescribePipelinesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Pipelines.DescribePipelinesAsResult(new DescribePipelinesRequest
{
    XAmzTarget = XAmzTargetDescribePipelines.DataPipelineDescribePipelines,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribePipelinesRequest](src/AmazonDataPipeline/Requests/Pipelines/DescribePipelinesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[DescribePipelinesError](src/AmazonDataPipeline/Errors/DescribePipelinesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribePipelinesError&gt;&gt; DescribePipelinesAsResult(DescribePipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPipelines(ListPipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the pipeline identifiers for all active pipelines that you have permission to access. POST / HTTP/1.1 Content-Type: application/x-amz-json-1.1 X-Amz-Target: DataPipeline.ListPipelines Content-Length: 14 Host: datapipeline.us-east-1.amazonaws.com X-Amz-Date: Mon, 12 Nov 2012 17:49:52 GMT Authorization: AuthParams {} Status: x-amzn-RequestId: b3104dc5-0734-11e2-af6f-6bc7a6be60d9 Content-Type: application/x-amz-json-1.1 Content-Length: 39 Date: Mon, 12 Nov 2012 17:50:53 GMT {"PipelineIdList": [ {"id": "df-08785951KAKJEXAMPLE", "name": "MyPipeline"}, {"id": "df-08662578ISYEXAMPLE", "name": "MySecondPipeline"} ] }

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Pipelines.ListPipelines(new ListPipelinesRequest
    {
        XAmzTarget = XAmzTargetListPipelines.DataPipelineListPipelines,
    });
}
catch (ApiException<ListPipelinesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Pipelines.ListPipelinesAsResult(new ListPipelinesRequest
{
    XAmzTarget = XAmzTargetListPipelines.DataPipelineListPipelines,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPipelinesRequest](src/AmazonDataPipeline/Requests/Pipelines/ListPipelinesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[ListPipelinesError](src/AmazonDataPipeline/Errors/ListPipelinesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListPipelinesError&gt;&gt; ListPipelinesAsResult(ListPipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonDataPipeline/Api/Tags.cs)

<details>
<summary><code>Task AddTags(AddTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds or modifies tags for the specified pipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tags.AddTags(new AddTagsRequest { XAmzTarget = XAmzTargetAwsDataPipelineTagsApi.DataPipelineAddTags });
}
catch (ApiException<AddTagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.AddTagsAsResult(new AddTagsRequest
{
    XAmzTarget = XAmzTargetAwsDataPipelineTagsApi.DataPipelineAddTags,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddTagsRequest](src/AmazonDataPipeline/Requests/Tags/AddTagsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[AddTagsError](src/AmazonDataPipeline/Errors/AddTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AddTagsError&gt;&gt; AddTagsAsResult(AddTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveTags(RemoveTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes existing tags from the specified pipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tags.RemoveTags(new RemoveTagsRequest { XAmzTarget = XAmzTargetRemoveTags.DataPipelineRemoveTags });
}
catch (ApiException<RemoveTagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.RemoveTagsAsResult(new RemoveTagsRequest
{
    XAmzTarget = XAmzTargetRemoveTags.DataPipelineRemoveTags,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveTagsRequest](src/AmazonDataPipeline/Requests/Tags/RemoveTagsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDataPipeline/Core/Exceptions/ApiException.cs)&lt;[RemoveTagsError](src/AmazonDataPipeline/Errors/RemoveTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RemoveTagsError&gt;&gt; RemoveTagsAsResult(RemoveTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

