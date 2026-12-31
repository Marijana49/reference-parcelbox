namespace ParcelBox.Api.Contracts;

public sealed class RevokeDelegationRequestDto
{
    public string OperatorName { get; set; } = string.Empty;
    public string? Note { get; set; }

    public RevokeDelegationRequestDto()
    {
    }

    public RevokeDelegationRequestDto(string operatorName, string? note)
    {
        OperatorName = operatorName;
        Note = note;
    }
}
