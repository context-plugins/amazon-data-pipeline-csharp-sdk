using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Enum;

namespace AmazonDataPipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDataPipelinePipelineObjectsApi>))]
public sealed class XAmzTargetAwsDataPipelinePipelineObjectsApi : OpenStringEnum<XAmzTargetAwsDataPipelinePipelineObjectsApi>
{
    private XAmzTargetAwsDataPipelinePipelineObjectsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDataPipelinePipelineObjectsApi DataPipelineGetPipelineDefinition = new(
        "DataPipeline.GetPipelineDefinition");

    public TResult Match<TResult>(Func<TResult> onDataPipelineGetPipelineDefinition, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataPipelineGetPipelineDefinition => onDataPipelineGetPipelineDefinition(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataPipelineGetPipelineDefinition, Action<string> otherwise)
    {
        if (this == DataPipelineGetPipelineDefinition) onDataPipelineGetPipelineDefinition();
        else otherwise(Value);
    }
}
