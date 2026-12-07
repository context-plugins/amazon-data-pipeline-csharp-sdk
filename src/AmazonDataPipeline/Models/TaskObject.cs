using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Extensions;
using AmazonDataPipeline.Core.Models;

namespace AmazonDataPipeline.Models;

public record TaskObject
{
    /// <summary>
    /// An internal identifier for the task. This ID is passed to the SetTaskStatus and ReportTaskProgress actions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskId")]
    public string? TaskId { get; init; }

    /// <summary>
    /// The ID of the pipeline that provided the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pipelineId")]
    public string? PipelineId { get; init; }

    /// <summary>
    /// The ID of the pipeline task attempt object. AWS Data Pipeline uses this value to track how many times a task is attempted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attemptId")]
    public string? AttemptId { get; init; }

    /// <summary>
    /// Connection information for the location where the task runner will publish the output of the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objects")]
    public IReadOnlyDictionary<string, PipelineObject>? Objects
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TaskObject? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TaskId.ValueEquals(other.TaskId)
            && PipelineId.ValueEquals(other.PipelineId)
            && AttemptId.ValueEquals(other.AttemptId)
            && Objects.ValueEquals(other.Objects)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TaskId);
        hash.AddValue(PipelineId);
        hash.AddValue(AttemptId);
        hash.AddValue(Objects);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
