using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Enum;

namespace AmazonDataPipeline.Models.Enums;

/// <summary>
/// If FINISHED, the task successfully completed. If FAILED, the task ended unsuccessfully. Preconditions use false.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TaskStatusEnum>))]
public sealed class TaskStatusEnum : OpenStringEnum<TaskStatusEnum>
{
    private TaskStatusEnum(string value) : base(value)
    {
    }

    public static readonly TaskStatusEnum Finished = new("FINISHED");

    public static readonly TaskStatusEnum Failed = new("FAILED");

    public static readonly TaskStatusEnum False = new("FALSE");

    public TResult Match<TResult>(Func<TResult> onFinished,
        Func<TResult> onFailed,
        Func<TResult> onFalse,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Finished => onFinished(),
            _ when this == Failed => onFailed(),
            _ when this == False => onFalse(),
            _ => otherwise(Value)
        };

    public void Match(Action onFinished, Action onFailed, Action onFalse, Action<string> otherwise)
    {
        if (this == Finished) onFinished();
        else if (this == Failed) onFailed();
        else if (this == False) onFalse();
        else otherwise(Value);
    }
}
