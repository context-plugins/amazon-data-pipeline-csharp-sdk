using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Enum;

namespace AmazonDataPipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSetStatus>))]
public sealed class XAmzTargetSetStatus : OpenStringEnum<XAmzTargetSetStatus>
{
    private XAmzTargetSetStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSetStatus DataPipelineSetStatus = new("DataPipeline.SetStatus");

    public TResult Match<TResult>(Func<TResult> onDataPipelineSetStatus, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataPipelineSetStatus => onDataPipelineSetStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataPipelineSetStatus, Action<string> otherwise)
    {
        if (this == DataPipelineSetStatus) onDataPipelineSetStatus();
        else otherwise(Value);
    }
}
