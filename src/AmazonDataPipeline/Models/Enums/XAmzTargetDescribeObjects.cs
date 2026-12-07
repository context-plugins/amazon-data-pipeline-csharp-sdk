using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Enum;

namespace AmazonDataPipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeObjects>))]
public sealed class XAmzTargetDescribeObjects : OpenStringEnum<XAmzTargetDescribeObjects>
{
    private XAmzTargetDescribeObjects(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeObjects DataPipelineDescribeObjects = new("DataPipeline.DescribeObjects");

    public TResult Match<TResult>(Func<TResult> onDataPipelineDescribeObjects, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataPipelineDescribeObjects => onDataPipelineDescribeObjects(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataPipelineDescribeObjects, Action<string> otherwise)
    {
        if (this == DataPipelineDescribeObjects) onDataPipelineDescribeObjects();
        else otherwise(Value);
    }
}
