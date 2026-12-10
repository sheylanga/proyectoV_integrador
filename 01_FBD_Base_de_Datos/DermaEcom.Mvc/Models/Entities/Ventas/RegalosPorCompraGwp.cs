using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("regalos_por_compra_gwp", Schema = "ventas")]
public partial class RegalosPorCompraGwp
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_promocion_gwp")]
    [StringLength(30)]
    public string CodigoPromocionGwp { get; set; } = null!;

    [Column("nombre_promocion")]
    [StringLength(100)]
    public string NombrePromocion { get; set; } = null!;

    [Column("monto_minimo_requerido", TypeName = "decimal(12, 2)")]
    public decimal MontoMinimoRequerido { get; set; }

    [Column("ID_variante_sku_regalo")]
    public long IdVarianteSkuRegalo { get; set; }

    [Column("fecha_inicio", TypeName = "datetime2(3)")]
    public DateTime FechaInicio { get; set; }

    [Column("fecha_fin", TypeName = "datetime2(3)")]
    public DateTime FechaFin { get; set; }

    [Column("stock_maximo_regalos")]
    public int StockMaximoRegalos { get; set; }

    [Column("regalos_entregados")]
    public int RegalosEntregados { get; set; }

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

    [ForeignKey("IdVarianteSkuRegalo")]
    [InverseProperty("RegalosPorCompraGwpLista")]
    public virtual VariantesSku IdVarianteSkuRegaloNavigation { get; set; } = null!;

}
