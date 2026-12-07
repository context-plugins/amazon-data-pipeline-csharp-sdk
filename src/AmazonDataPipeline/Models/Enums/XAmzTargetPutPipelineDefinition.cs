using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Enum;

namespace AmazonDataPipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutPipelineDefinition>))]
public sealed class XAmzTargetPutPipelineDefinition : OpenStringEnum<XAmzTargetPutPipelineDefinition>
{
    private XAmzTargetPutPipelineDefinition(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutPipelineDefinition DataPipelinePutPipelineDefinition = new(
        "DataPipeline.PutPipelineDefinition");

    public TResult Match<TResult>(Func<TResult> onDataPipelinePutPipelineDefinition, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataPipelinePutPipelineDefinition => onDataPipelinePutPipelineDefinition(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataPipelinePutPipelineDefinition, Action<string> otherwise)
    {
        if (this == DataPipelinePutPipelineDefinition) onDataPipelinePutPipelineDefinition();
        else otherwise(Value);
    }
}
