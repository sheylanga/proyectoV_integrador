using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("ordenes_descuentos", Schema = "ventas")]
public partial class OrdenesDescuentos
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_orden")]
    public long IdOrden { get; set; }

    [Column("ID_tipo_descuento")]
    public long IdTipoDescuento { get; set; }

    [Column("codigo_promocion_aplicado")]
    [StringLength(40)]
    public string CodigoPromocionAplicado { get; set; } = null!;

    [Column("monto_descontado", TypeName = "decimal(12, 2)")]
    public decimal MontoDescontado { get; set; }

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
    [InverseProperty("OrdenesDescuentosLista")]
    public virtual Ordenes IdOrdenNavigation { get; set; } = null!;

    [ForeignKey("IdTipoDescuento")]
    [InverseProperty("OrdenesDescuentosLista")]
    public virtual TiposDescuento IdTipoDescuentoNavigation { get; set; } = null!;

}
