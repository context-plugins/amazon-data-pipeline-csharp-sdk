using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Enum;

namespace AmazonDataPipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetQueryObjects>))]
public sealed class XAmzTargetQueryObjects : OpenStringEnum<XAmzTargetQueryObjects>
{
    private XAmzTargetQueryObjects(string value) : base(value)
    {
    }

    public static readonly XAmzTargetQueryObjects DataPipelineQueryObjects = new("DataPipeline.QueryObjects");

    public TResult Match<TResult>(Func<TResult> onDataPipelineQueryObjects, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataPipelineQueryObjects => onDataPipelineQueryObjects(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataPipelineQueryObjects, Action<string> otherwise)
    {
        if (this == DataPipelineQueryObjects) onDataPipelineQueryObjects();
        else otherwise(Value);
    }
}
