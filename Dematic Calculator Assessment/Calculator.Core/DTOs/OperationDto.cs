using System.Xml.Serialization;

namespace Calculator.Core.DTOs;

public class OperationDto
{
    [XmlAttribute("ID")]
    public string? ID { get; set; }

    [XmlElement("Value")]
    public List<double>? Value { get; set; }

    [XmlElement("Operation")]
    public OperationDto? Operation { get; set; }
}
