using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Enum;

namespace AmazonDataPipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDataPipelinePipelinesApi>))]
public sealed class XAmzTargetAwsDataPipelinePipelinesApi : OpenStringEnum<XAmzTargetAwsDataPipelinePipelinesApi>
{
    private XAmzTargetAwsDataPipelinePipelinesApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDataPipelinePipelinesApi DataPipelineCreatePipeline = new(
        "DataPipeline.CreatePipeline");

    public TResult Match<TResult>(Func<TResult> onDataPipelineCreatePipeline, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataPipelineCreatePipeline => onDataPipelineCreatePipeline(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataPipelineCreatePipeline, Action<string> otherwise)
    {
        if (this == DataPipelineCreatePipeline) onDataPipelineCreatePipeline();
        else otherwise(Value);
    }
}
