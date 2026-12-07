using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Enum;

namespace AmazonDataPipeline.Models.Enums;

/// <summary>
/// The logical operation to be performed: equal (EQ), equal reference (REF_EQ), less than or equal (LE), greater than or equal (GE), or between (BETWEEN). Equal reference (REF_EQ) can be used only with reference fields. The other comparison types can be used only with String fields. The comparison types you can use apply only to certain object fields, as detailed below. The comparison operators EQ and REF_EQ act on the following fields: name @sphere parent @componentParent @instanceParent @status @scheduledStartTime @scheduledEndTime @actualStartTime @actualEndTime The comparison operators GE, LE
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Eq = new("EQ");

    public static readonly TypeEnum RefEq = new("REF_EQ");

    public static readonly TypeEnum Le = new("LE");

    public static readonly TypeEnum Ge = new("GE");

    public static readonly TypeEnum Between = new("BETWEEN");

    public TResult Match<TResult>(Func<TResult> onEq,
        Func<TResult> onRefEq,
        Func<TResult> onLe,
        Func<TResult> onGe,
        Func<TResult> onBetween,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Eq => onEq(),
            _ when this == RefEq => onRefEq(),
            _ when this == Le => onLe(),
            _ when this == Ge => onGe(),
            _ when this == Between => onBetween(),
            _ => otherwise(Value)
        };

    public void Match(Action onEq, Action onRefEq, Action onLe, Action onGe, Action onBetween, Action<string> otherwise)
    {
        if (this == Eq) onEq();
        else if (this == RefEq) onRefEq();
        else if (this == Le) onLe();
        else if (this == Ge) onGe();
        else if (this == Between) onBetween();
        else otherwise(Value);
    }
}
