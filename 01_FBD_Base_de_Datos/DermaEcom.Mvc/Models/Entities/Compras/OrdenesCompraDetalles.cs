using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("ordenes_compra_detalles", Schema = "compras")]
public partial class OrdenesCompraDetalles
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_orden_compra")]
    public long IdOrdenCompra { get; set; }

    [Column("ID_variante_sku")]
    public long IdVarianteSku { get; set; }

    [Column("cantidad_pedida")]
    public int CantidadPedida { get; set; }

    [Column("cantidad_recibida")]
    public int CantidadRecibida { get; set; }

    [Column("costo_unitario_compra", TypeName = "decimal(12, 2)")]
    public decimal CostoUnitarioCompra { get; set; }

    [Column("importe_total_linea", TypeName = "decimal(12, 2)")]
    public decimal ImporteTotalLinea { get; set; }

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

    [ForeignKey("IdOrdenCompra")]
    [InverseProperty("OrdenesCompraDetallesLista")]
    public virtual OrdenesCompra IdOrdenCompraNavigation { get; set; } = null!;

    [ForeignKey("IdVarianteSku")]
    [InverseProperty("OrdenesCompraDetallesLista")]
    public virtual VariantesSku IdVarianteSkuNavigation { get; set; } = null!;

}
