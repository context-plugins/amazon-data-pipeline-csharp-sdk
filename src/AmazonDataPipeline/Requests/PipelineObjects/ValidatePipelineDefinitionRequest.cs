using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.PipelineObjects;

/// <summary>
/// The inputs of the ValidatePipelineDefinition operation.
/// </summary>
public sealed record ValidatePipelineDefinitionRequest
{
    public required XAmzTargetValidatePipelineDefinition XAmzTarget { get; init; }
}
