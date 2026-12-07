using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.Operations;

/// <summary>
/// The inputs of the ReportTaskProgress operation.
/// </summary>
public sealed record ReportTaskProgressRequest
{
    public required XAmzTargetReportTaskProgress XAmzTarget { get; init; }
}
