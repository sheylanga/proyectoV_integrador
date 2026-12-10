using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("ordenes_detalles", Schema = "ventas")]
public partial class OrdenesDetalles
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_orden")]
    public long IdOrden { get; set; }

    [Column("ID_variante_sku")]
    public long IdVarianteSku { get; set; }

    [Column("numero_partida")]
    public int NumeroPartida { get; set; }

    [Column("cantidad_comprada")]
    public int CantidadComprada { get; set; }

    [Column("precio_unitario_venta", TypeName = "decimal(12, 2)")]
    public decimal PrecioUnitarioVenta { get; set; }

    [Column("costo_unitario_historico", TypeName = "decimal(12, 2)")]
    public decimal CostoUnitarioHistorico { get; set; }

    [Column("monto_descuento_aplicado", TypeName = "decimal(12, 2)")]
    public decimal MontoDescuentoAplicado { get; set; }

    [Column("subtotal_linea", TypeName = "decimal(12, 2)")]
    public decimal SubtotalLinea { get; set; }

    [Column("tasa_iva_porcentual", TypeName = "decimal(5, 2)")]
    public decimal TasaIvaPorcentual { get; set; }

    [Column("monto_iva_linea", TypeName = "decimal(12, 2)")]
    public decimal MontoIvaLinea { get; set; }

    [Column("total_linea", TypeName = "decimal(12, 2)")]
    public decimal TotalLinea { get; set; }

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
    [InverseProperty("OrdenesDetallesLista")]
    public virtual Ordenes IdOrdenNavigation { get; set; } = null!;

    [ForeignKey("IdVarianteSku")]
    [InverseProperty("OrdenesDetallesLista")]
    public virtual VariantesSku IdVarianteSkuNavigation { get; set; } = null!;

    [InverseProperty("IdOrdenDetalleNavigation")]
    public virtual ICollection<PaquetesContenidoLotes> PaquetesContenidoLotesLista { get; set; } = new List<PaquetesContenidoLotes>();

    [InverseProperty("IdOrdenDetalleNavigation")]
    public virtual ICollection<RmaDetalles> RmaDetallesLista { get; set; } = new List<RmaDetalles>();

}
