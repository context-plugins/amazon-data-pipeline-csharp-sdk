using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Enum;

namespace AmazonDataPipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListPipelines>))]
public sealed class XAmzTargetListPipelines : OpenStringEnum<XAmzTargetListPipelines>
{
    private XAmzTargetListPipelines(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListPipelines DataPipelineListPipelines = new("DataPipeline.ListPipelines");

    public TResult Match<TResult>(Func<TResult> onDataPipelineListPipelines, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataPipelineListPipelines => onDataPipelineListPipelines(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataPipelineListPipelines, Action<string> otherwise)
    {
        if (this == DataPipelineListPipelines) onDataPipelineListPipelines();
        else otherwise(Value);
    }
}
