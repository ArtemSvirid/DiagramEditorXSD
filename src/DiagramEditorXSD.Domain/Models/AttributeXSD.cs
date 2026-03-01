namespace DiagramEditorXSD.Domain.Models;

public class AttributeXSD
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = "string";
    public bool IsRequired { get; set; }
    public string? DefaultValue { get; set; }
    public string? FixedValue { get; set; }
}