using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Enum;

namespace AmazonDataPipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeactivatePipeline>))]
public sealed class XAmzTargetDeactivatePipeline : OpenStringEnum<XAmzTargetDeactivatePipeline>
{
    private XAmzTargetDeactivatePipeline(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeactivatePipeline DataPipelineDeactivatePipeline = new(
        "DataPipeline.DeactivatePipeline");

    public TResult Match<TResult>(Func<TResult> onDataPipelineDeactivatePipeline, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataPipelineDeactivatePipeline => onDataPipelineDeactivatePipeline(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataPipelineDeactivatePipeline, Action<string> otherwise)
    {
        if (this == DataPipelineDeactivatePipeline) onDataPipelineDeactivatePipeline();
        else otherwise(Value);
    }
}
