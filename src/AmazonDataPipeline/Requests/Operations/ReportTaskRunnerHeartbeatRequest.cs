using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.Operations;

/// <summary>
/// The inputs of the ReportTaskRunnerHeartbeat operation.
/// </summary>
public sealed record ReportTaskRunnerHeartbeatRequest
{
    public required XAmzTargetReportTaskRunnerHeartbeat XAmzTarget { get; init; }
}
