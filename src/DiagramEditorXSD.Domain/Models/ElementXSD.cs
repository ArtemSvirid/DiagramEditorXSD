namespace DiagramEditorXSD.Domain.Models;

public class ElementXSD
{
    public string Name { get; set; } = string.Empty;
    public string? Namespace { get; set; }
    public TypeXSD Type { get; set; }
    public bool IsRequired { get; set; }
    public int? MinOccurs { get; set; }
    public string? MaxOccurs { get; set; }
    public List<AttributeXSD> Attributes { get; set; } = new();
    public List<ElementXSD> ChildElements { get; set; } = new();
    public ElementXSD? Parent { get; set; }
}