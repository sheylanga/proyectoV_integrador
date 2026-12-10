using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("proveedor_productos", Schema = "compras")]
public partial class ProveedorProductos
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_proveedor")]
    public long IdProveedor { get; set; }

    [Column("ID_variante_sku")]
    public long IdVarianteSku { get; set; }

    [Column("codigo_articulo_proveedor")]
    [StringLength(50)]
    public string CodigoArticuloProveedor { get; set; } = null!;

    [Column("costo_negociado_unitario", TypeName = "decimal(12, 2)")]
    public decimal CostoNegociadoUnitario { get; set; }

    [Column("lote_minimo_compra")]
    public int LoteMinimoCompra { get; set; }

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

    [ForeignKey("IdProveedor")]
    [InverseProperty("ProveedorProductosLista")]
    public virtual Proveedores IdProveedorNavigation { get; set; } = null!;

    [ForeignKey("IdVarianteSku")]
    [InverseProperty("ProveedorProductosLista")]
    public virtual VariantesSku IdVarianteSkuNavigation { get; set; } = null!;

}
