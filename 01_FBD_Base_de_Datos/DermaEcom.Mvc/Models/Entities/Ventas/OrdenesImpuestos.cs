using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("ordenes_impuestos", Schema = "ventas")]
public partial class OrdenesImpuestos
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_orden")]
    public long IdOrden { get; set; }

    [Column("tipo_impuesto")]
    [StringLength(10)]
    [Unicode(false)]
    public string TipoImpuesto { get; set; } = null!;

    [Column("tasa_o_cuota", TypeName = "decimal(6, 4)")]
    public decimal TasaOCuota { get; set; }

    [Column("base_gravable", TypeName = "decimal(12, 2)")]
    public decimal BaseGravable { get; set; }

    [Column("importe_impuesto", TypeName = "decimal(12, 2)")]
    public decimal ImporteImpuesto { get; set; }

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
    [InverseProperty("OrdenesImpuestosLista")]
    public virtual Ordenes IdOrdenNavigation { get; set; } = null!;

}
