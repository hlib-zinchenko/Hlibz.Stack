namespace Hlibz.Stack.Application.Validation;

/// <summary>
/// Checks that a string is one line: no line breaks. It describes itself (<see cref="IDescribedRule"/>)
/// as a <c>pattern</c> and a sentence, which Hlibz.OpenApi.UseCases writes into the OpenAPI
/// documents; DataAnnotations' own attributes need nothing of the kind.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.Field)]
public sealed class SingleLineAttribute : ValidationAttribute, IDescribedRule
{
    /// <summary>The <c>pattern</c> a single line matches: anything but a line break.</summary>
    public const string Pattern = "^[^\\r\\n]*$";

    /// <summary>The rule, as a sentence.</summary>
    public const string Text = "One line: no line breaks.";

    /// <summary>
    /// Initializes a new instance of the <see cref="SingleLineAttribute"/> class.
    /// </summary>
    public SingleLineAttribute()
        : base("The {0} field must be one line, with no line breaks.")
    {
    }

    /// <inheritdoc/>
    public override bool IsValid(object? value) =>
        value is not string text || text.AsSpan().IndexOfAny('\r', '\n') < 0;

    /// <inheritdoc/>
    public void Describe(RuleDescription rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        rule.Pattern = Pattern;
        rule.AddText(Text);
    }
}
