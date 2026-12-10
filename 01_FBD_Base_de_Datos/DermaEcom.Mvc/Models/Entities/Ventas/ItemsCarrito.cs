using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("items_carrito", Schema = "ventas")]
public partial class ItemsCarrito
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_carrito")]
    public long IdCarrito { get; set; }

    [Column("ID_variante_sku")]
    public long IdVarianteSku { get; set; }

    [Column("cantidad")]
    public int Cantidad { get; set; }

    [Column("precio_unitario_capturado", TypeName = "decimal(12, 2)")]
    public decimal PrecioUnitarioCapturado { get; set; }

    [Column("fecha_agregado", TypeName = "datetime2(3)")]
    public DateTime FechaAgregado { get; set; }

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

    [ForeignKey("IdCarrito")]
    [InverseProperty("ItemsCarritoLista")]
    public virtual Carritos IdCarritoNavigation { get; set; } = null!;

    [ForeignKey("IdVarianteSku")]
    [InverseProperty("ItemsCarritoLista")]
    public virtual VariantesSku IdVarianteSkuNavigation { get; set; } = null!;

}
