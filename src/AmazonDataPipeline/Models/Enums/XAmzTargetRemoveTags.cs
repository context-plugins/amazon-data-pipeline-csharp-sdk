using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Enum;

namespace AmazonDataPipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRemoveTags>))]
public sealed class XAmzTargetRemoveTags : OpenStringEnum<XAmzTargetRemoveTags>
{
    private XAmzTargetRemoveTags(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRemoveTags DataPipelineRemoveTags = new("DataPipeline.RemoveTags");

    public TResult Match<TResult>(Func<TResult> onDataPipelineRemoveTags, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataPipelineRemoveTags => onDataPipelineRemoveTags(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataPipelineRemoveTags, Action<string> otherwise)
    {
        if (this == DataPipelineRemoveTags) onDataPipelineRemoveTags();
        else otherwise(Value);
    }
}
