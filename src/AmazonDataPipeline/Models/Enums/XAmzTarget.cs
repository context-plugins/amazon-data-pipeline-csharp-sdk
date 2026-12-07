using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Enum;

namespace AmazonDataPipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget DataPipelineActivatePipeline = new("DataPipeline.ActivatePipeline");

    public TResult Match<TResult>(Func<TResult> onDataPipelineActivatePipeline, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataPipelineActivatePipeline => onDataPipelineActivatePipeline(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataPipelineActivatePipeline, Action<string> otherwise)
    {
        if (this == DataPipelineActivatePipeline) onDataPipelineActivatePipeline();
        else otherwise(Value);
    }
}
