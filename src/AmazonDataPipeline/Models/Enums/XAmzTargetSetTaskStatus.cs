using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Enum;

namespace AmazonDataPipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSetTaskStatus>))]
public sealed class XAmzTargetSetTaskStatus : OpenStringEnum<XAmzTargetSetTaskStatus>
{
    private XAmzTargetSetTaskStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSetTaskStatus DataPipelineSetTaskStatus = new("DataPipeline.SetTaskStatus");

    public TResult Match<TResult>(Func<TResult> onDataPipelineSetTaskStatus, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataPipelineSetTaskStatus => onDataPipelineSetTaskStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataPipelineSetTaskStatus, Action<string> otherwise)
    {
        if (this == DataPipelineSetTaskStatus) onDataPipelineSetTaskStatus();
        else otherwise(Value);
    }
}
