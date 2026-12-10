using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("facturas_cfdi", Schema = "fiscal")]
public partial class FacturasCfdi
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_orden")]
    public long IdOrden { get; set; }

    [Column("ID_dato_fiscal")]
    public long IdDatoFiscal { get; set; }

    [Column("serie_factura")]
    [StringLength(10)]
    [Unicode(false)]
    public string SerieFactura { get; set; } = null!;

    [Column("folio_factura")]
    [StringLength(20)]
    [Unicode(false)]
    public string FolioFactura { get; set; } = null!;

    [Column("uuid_sat_fiscal")]
    public Guid UuidSatFiscal { get; set; }

    [Column("sello_digital_cfdi")]
    public string SelloDigitalCfdi { get; set; } = null!;

    [Column("sello_sat")]
    public string SelloSat { get; set; } = null!;

    [Column("cadena_original_timbre")]
    public string CadenaOriginalTimbre { get; set; } = null!;

    [Column("numero_certificado_sat")]
    [StringLength(20)]
    [Unicode(false)]
    public string NumeroCertificadoSat { get; set; } = null!;

    [Column("fecha_timbrado", TypeName = "datetime2(3)")]
    public DateTime FechaTimbrado { get; set; }

    [Column("monto_total_facturado", TypeName = "decimal(12, 2)")]
    public decimal MontoTotalFacturado { get; set; }

    [Column("estado_cfdi")]
    [StringLength(20)]
    public string EstadoCfdi { get; set; } = null!;

    [Column("xml_comprobante_url")]
    [StringLength(300)]
    public string XmlComprobanteUrl { get; set; } = null!;

    [Column("pdf_representacion_url")]
    [StringLength(300)]
    public string PdfRepresentacionUrl { get; set; } = null!;

    [Column("activo")]
    public bool Activo { get; set; }

    [Column("fecha_creacion", TypeName = "datetime2(3)")]
    public DateTime FechaCreacion { get; set; }

    [Column("creado_por")]
    public long CreadoPor { get; set; }

    [Column("fecha_modificacion", TypeName = "datetime2(3)")]
    public DateTime? FechaModificacion { get; set; }

    [Column("modificado_por")]
    public long? ModificadoPor { get; set; }

    [Column("fecha_baja", TypeName = "datetime2(3)")]
    public DateTime? FechaBaja { get; set; }

    [Column("eliminado_por")]
    public long? EliminadoPor { get; set; }

    [ForeignKey("IdOrden")]
    [InverseProperty("FacturasCfdiLista")]
    public virtual Ordenes IdOrdenNavigation { get; set; } = null!;

    [ForeignKey("IdDatoFiscal")]
    [InverseProperty("FacturasCfdiLista")]
    public virtual DatosFiscalesCliente IdDatoFiscalNavigation { get; set; } = null!;

    [InverseProperty("IdFacturaNavigation")]
    public virtual ICollection<FacturasPartidas> FacturasPartidasLista { get; set; } = new List<FacturasPartidas>();

    [InverseProperty("IdFacturaNavigation")]
    public virtual ICollection<ComplementosPago> ComplementosPagoLista { get; set; } = new List<ComplementosPago>();

    [InverseProperty("IdFacturaNavigation")]
    public virtual ICollection<NotasCredito> NotasCreditoLista { get; set; } = new List<NotasCredito>();

    [InverseProperty("IdFacturaNavigation")]
    public virtual ICollection<CancelacionesCfdi> CancelacionesCfdiLista { get; set; } = new List<CancelacionesCfdi>();

}
