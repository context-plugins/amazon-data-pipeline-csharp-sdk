using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Enum;

namespace AmazonDataPipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribePipelines>))]
public sealed class XAmzTargetDescribePipelines : OpenStringEnum<XAmzTargetDescribePipelines>
{
    private XAmzTargetDescribePipelines(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribePipelines DataPipelineDescribePipelines = new(
        "DataPipeline.DescribePipelines");

    public TResult Match<TResult>(Func<TResult> onDataPipelineDescribePipelines, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataPipelineDescribePipelines => onDataPipelineDescribePipelines(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataPipelineDescribePipelines, Action<string> otherwise)
    {
        if (this == DataPipelineDescribePipelines) onDataPipelineDescribePipelines();
        else otherwise(Value);
    }
}
