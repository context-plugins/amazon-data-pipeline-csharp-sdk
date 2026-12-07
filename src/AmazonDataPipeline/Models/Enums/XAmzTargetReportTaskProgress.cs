using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Enum;

namespace AmazonDataPipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetReportTaskProgress>))]
public sealed class XAmzTargetReportTaskProgress : OpenStringEnum<XAmzTargetReportTaskProgress>
{
    private XAmzTargetReportTaskProgress(string value) : base(value)
    {
    }

    public static readonly XAmzTargetReportTaskProgress DataPipelineReportTaskProgress = new(
        "DataPipeline.ReportTaskProgress");

    public TResult Match<TResult>(Func<TResult> onDataPipelineReportTaskProgress, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataPipelineReportTaskProgress => onDataPipelineReportTaskProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataPipelineReportTaskProgress, Action<string> otherwise)
    {
        if (this == DataPipelineReportTaskProgress) onDataPipelineReportTaskProgress();
        else otherwise(Value);
    }
}
