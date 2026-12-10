using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("split_multipagos", Schema = "pagos")]
public partial class SplitMultipagos
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_orden")]
    public long IdOrden { get; set; }

    [Column("ID_metodo_pago")]
    public long IdMetodoPago { get; set; }

    [Column("monto_asignado", TypeName = "decimal(12, 2)")]
    public decimal MontoAsignado { get; set; }

    [Column("referencia_comprobante")]
    [StringLength(80)]
    public string ReferenciaComprobante { get; set; } = null!;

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
    [InverseProperty("SplitMultipagosLista")]
    public virtual Ordenes IdOrdenNavigation { get; set; } = null!;

    [ForeignKey("IdMetodoPago")]
    [InverseProperty("SplitMultipagosLista")]
    public virtual MetodosPago IdMetodoPagoNavigation { get; set; } = null!;

}
