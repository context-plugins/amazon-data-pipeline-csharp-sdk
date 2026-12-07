using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Enum;

namespace AmazonDataPipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPollForTask>))]
public sealed class XAmzTargetPollForTask : OpenStringEnum<XAmzTargetPollForTask>
{
    private XAmzTargetPollForTask(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPollForTask DataPipelinePollForTask = new("DataPipeline.PollForTask");

    public TResult Match<TResult>(Func<TResult> onDataPipelinePollForTask, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataPipelinePollForTask => onDataPipelinePollForTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataPipelinePollForTask, Action<string> otherwise)
    {
        if (this == DataPipelinePollForTask) onDataPipelinePollForTask();
        else otherwise(Value);
    }
}
