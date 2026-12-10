using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("cancelaciones_cfdi", Schema = "fiscal")]
public partial class CancelacionesCfdi
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_factura")]
    public long IdFactura { get; set; }

    [Column("motivo_cancelacion_sat")]
    [StringLength(4)]
    [Unicode(false)]
    public string MotivoCancelacionSat { get; set; } = null!;

    [Column("uuid_sustitucion")]
    public Guid? UuidSustitucion { get; set; }

    [Column("acuse_cancelacion_sat")]
    public string AcuseCancelacionSat { get; set; } = null!;

    [Column("fecha_solicitud_cancelacion", TypeName = "datetime2(3)")]
    public DateTime FechaSolicitudCancelacion { get; set; }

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

    [ForeignKey("IdFactura")]
    [InverseProperty("CancelacionesCfdiLista")]
    public virtual FacturasCfdi IdFacturaNavigation { get; set; } = null!;

}
