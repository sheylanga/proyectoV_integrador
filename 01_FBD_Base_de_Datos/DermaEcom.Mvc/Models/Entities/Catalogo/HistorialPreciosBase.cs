using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("historial_precios_base", Schema = "catalogo")]
public partial class HistorialPreciosBase
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_variante_sku")]
    public long IdVarianteSku { get; set; }

    [Column("precio_anterior", TypeName = "decimal(12, 2)")]
    public decimal PrecioAnterior { get; set; }

    [Column("precio_nuevo", TypeName = "decimal(12, 2)")]
    public decimal PrecioNuevo { get; set; }

    [Column("motivo_cambio")]
    [StringLength(200)]
    public string MotivoCambio { get; set; } = null!;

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

    [ForeignKey("IdVarianteSku")]
    [InverseProperty("HistorialPreciosBaseLista")]
    public virtual VariantesSku IdVarianteSkuNavigation { get; set; } = null!;

}
