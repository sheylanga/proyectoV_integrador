using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("notas_credito", Schema = "fiscal")]
public partial class NotasCredito
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_factura")]
    public long IdFactura { get; set; }

    [Column("uuid_sat_nota_credito")]
    public Guid UuidSatNotaCredito { get; set; }

    [Column("motivo_devolucion_sat")]
    [StringLength(3)]
    [Unicode(false)]
    public string MotivoDevolucionSat { get; set; } = null!;

    [Column("subtotal_acreditado", TypeName = "decimal(12, 2)")]
    public decimal SubtotalAcreditado { get; set; }

    [Column("iva_acreditado", TypeName = "decimal(12, 2)")]
    public decimal IvaAcreditado { get; set; }

    [Column("total_acreditado", TypeName = "decimal(12, 2)")]
    public decimal TotalAcreditado { get; set; }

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
    [InverseProperty("NotasCreditoLista")]
    public virtual FacturasCfdi IdFacturaNavigation { get; set; } = null!;

}
