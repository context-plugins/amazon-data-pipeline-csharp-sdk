using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.PipelineObjects;

/// <summary>
/// The inputs of the PutPipelineDefinition operation.
/// </summary>
public sealed record PutPipelineDefinitionRequest
{
    public required XAmzTargetPutPipelineDefinition XAmzTarget { get; init; }
}
