using System.Xml.Serialization;

namespace Parcilaes.Models;

/// <summary>Respuesta del cobro de Declaraguate.</summary>
[XmlRoot("RESCOBRODECLARAGUATE")]
public class ResCobroDeclaraGuate
{
    [XmlElement("CODIGO_RESPUESTA")]
    public int CodigoRespuesta { get; set; }

    [XmlElement("DESCRIPCION_RESPUESTA")]
    public string DescripcionRespuesta { get; set; } = string.Empty;

    /// <summary>Formato yyyyMMdd.</summary>
    [XmlElement("FECHA_TRANSACCION")]
    public string FechaTransaccion { get; set; } = string.Empty;

    /// <summary>Formato HHmmss (texto, para conservar ceros a la izquierda).</summary>
    [XmlElement("HORA_TRANSACCION")]
    public string HoraTransaccion { get; set; } = string.Empty;
}
