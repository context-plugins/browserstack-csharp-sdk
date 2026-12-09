using System;
using System.Text.Json.Serialization;
using Browserstack.Core.Enum;

namespace Browserstack.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status1>))]
public sealed class Status1 : OpenStringEnum<Status1>
{
    private Status1(string value) : base(value)
    {
    }

    public static readonly Status1 Passed = new("passed");

    public static readonly Status1 Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onPassed, Func<TResult> onFailed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Passed => onPassed(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPassed, Action onFailed, Action<string> otherwise)
    {
        if (this == Passed) onPassed();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
