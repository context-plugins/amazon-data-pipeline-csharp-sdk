using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Enum;

namespace AmazonDataPipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDataPipelineTagsApi>))]
public sealed class XAmzTargetAwsDataPipelineTagsApi : OpenStringEnum<XAmzTargetAwsDataPipelineTagsApi>
{
    private XAmzTargetAwsDataPipelineTagsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDataPipelineTagsApi DataPipelineAddTags = new("DataPipeline.AddTags");

    public TResult Match<TResult>(Func<TResult> onDataPipelineAddTags, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataPipelineAddTags => onDataPipelineAddTags(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataPipelineAddTags, Action<string> otherwise)
    {
        if (this == DataPipelineAddTags) onDataPipelineAddTags();
        else otherwise(Value);
    }
}
