using System.Xml.Serialization;

namespace Calculator.Core.DTOs;

[XmlRoot("Maths")]
public class MathsDto
{
    [XmlElement("Operation")]
    public OperationDto? Operation { get; set; }
}
