using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Enum;

namespace AmazonDataPipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetEvaluateExpression>))]
public sealed class XAmzTargetEvaluateExpression : OpenStringEnum<XAmzTargetEvaluateExpression>
{
    private XAmzTargetEvaluateExpression(string value) : base(value)
    {
    }

    public static readonly XAmzTargetEvaluateExpression DataPipelineEvaluateExpression = new(
        "DataPipeline.EvaluateExpression");

    public TResult Match<TResult>(Func<TResult> onDataPipelineEvaluateExpression, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataPipelineEvaluateExpression => onDataPipelineEvaluateExpression(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataPipelineEvaluateExpression, Action<string> otherwise)
    {
        if (this == DataPipelineEvaluateExpression) onDataPipelineEvaluateExpression();
        else otherwise(Value);
    }
}
