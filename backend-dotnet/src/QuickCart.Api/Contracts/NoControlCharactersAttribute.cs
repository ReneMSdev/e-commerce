using System.ComponentModel.DataAnnotations;

namespace QuickCart.Api.Contracts;

/// <summary>
/// Rejects control characters (NUL and the rest of C0/C1), which Postgres
/// can't store (NUL) or which have no place in names and addresses. Tab,
/// newline and carriage return are allowed when <see cref="AllowLineBreaks"/> is set.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class NoControlCharactersAttribute : ValidationAttribute
{
    public bool AllowLineBreaks { get; init; }

    public NoControlCharactersAttribute() : base("Contains characters that aren't allowed.")
    {
    }

    public override bool IsValid(object? value) =>
        value is not string text
        || !text.Any(c => char.IsControl(c) && !(AllowLineBreaks && c is '\t' or '\n' or '\r'));
}
