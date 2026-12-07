using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Enum;

namespace AmazonDataPipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeletePipeline>))]
public sealed class XAmzTargetDeletePipeline : OpenStringEnum<XAmzTargetDeletePipeline>
{
    private XAmzTargetDeletePipeline(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeletePipeline DataPipelineDeletePipeline = new("DataPipeline.DeletePipeline");

    public TResult Match<TResult>(Func<TResult> onDataPipelineDeletePipeline, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataPipelineDeletePipeline => onDataPipelineDeletePipeline(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataPipelineDeletePipeline, Action<string> otherwise)
    {
        if (this == DataPipelineDeletePipeline) onDataPipelineDeletePipeline();
        else otherwise(Value);
    }
}
