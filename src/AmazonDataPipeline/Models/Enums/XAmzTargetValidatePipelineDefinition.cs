using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Enum;

namespace AmazonDataPipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetValidatePipelineDefinition>))]
public sealed class XAmzTargetValidatePipelineDefinition : OpenStringEnum<XAmzTargetValidatePipelineDefinition>
{
    private XAmzTargetValidatePipelineDefinition(string value) : base(value)
    {
    }

    public static readonly XAmzTargetValidatePipelineDefinition DataPipelineValidatePipelineDefinition = new(
        "DataPipeline.ValidatePipelineDefinition");

    public TResult Match<TResult>(Func<TResult> onDataPipelineValidatePipelineDefinition,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataPipelineValidatePipelineDefinition => onDataPipelineValidatePipelineDefinition(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataPipelineValidatePipelineDefinition, Action<string> otherwise)
    {
        if (this == DataPipelineValidatePipelineDefinition) onDataPipelineValidatePipelineDefinition();
        else otherwise(Value);
    }
}
