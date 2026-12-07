using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Enum;

namespace AmazonDataPipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetReportTaskRunnerHeartbeat>))]
public sealed class XAmzTargetReportTaskRunnerHeartbeat : OpenStringEnum<XAmzTargetReportTaskRunnerHeartbeat>
{
    private XAmzTargetReportTaskRunnerHeartbeat(string value) : base(value)
    {
    }

    public static readonly XAmzTargetReportTaskRunnerHeartbeat DataPipelineReportTaskRunnerHeartbeat = new(
        "DataPipeline.ReportTaskRunnerHeartbeat");

    public TResult Match<TResult>(Func<TResult> onDataPipelineReportTaskRunnerHeartbeat,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataPipelineReportTaskRunnerHeartbeat => onDataPipelineReportTaskRunnerHeartbeat(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataPipelineReportTaskRunnerHeartbeat, Action<string> otherwise)
    {
        if (this == DataPipelineReportTaskRunnerHeartbeat) onDataPipelineReportTaskRunnerHeartbeat();
        else otherwise(Value);
    }
}
