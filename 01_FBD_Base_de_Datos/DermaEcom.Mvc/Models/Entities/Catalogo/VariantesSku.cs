using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("variantes_sku", Schema = "catalogo")]
public partial class VariantesSku
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_producto")]
    public long IdProducto { get; set; }

    [Column("sku_codigo")]
    [StringLength(50)]
    [Unicode(false)]
    public string SkuCodigo { get; set; } = null!;

    [Column("codigo_barras_ean13")]
    [StringLength(14)]
    [Unicode(false)]
    public string CodigoBarrasEan13 { get; set; } = null!;

    [Column("nombre_presentacion")]
    [StringLength(100)]
    public string NombrePresentacion { get; set; } = null!;

    [Column("contenido_neto_gramos_ml", TypeName = "decimal(8, 2)")]
    public decimal ContenidoNetoGramosMl { get; set; }

    [Column("unidad_medida")]
    [StringLength(10)]
    [Unicode(false)]
    public string UnidadMedida { get; set; } = null!;

    [Column("precio_base_menudeo", TypeName = "decimal(12, 2)")]
    public decimal PrecioBaseMenudeo { get; set; }

    [Column("costo_estandar_compra", TypeName = "decimal(12, 2)")]
    public decimal CostoEstandarCompra { get; set; }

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

    [ForeignKey("IdProducto")]
    [InverseProperty("VariantesSkuLista")]
    public virtual ProductosMaestros IdProductoNavigation { get; set; } = null!;

    [InverseProperty("IdVarianteSkuNavigation")]
    public virtual ICollection<TonosVariante> TonosVarianteLista { get; set; } = new List<TonosVariante>();

    [InverseProperty("IdVarianteSkuNavigation")]
    public virtual ICollection<MultimediaVariantes> MultimediaVariantesLista { get; set; } = new List<MultimediaVariantes>();

    [InverseProperty("IdVarianteSkuNavigation")]
    public virtual ICollection<KitsItems> KitsItemsLista { get; set; } = new List<KitsItems>();

    [InverseProperty("IdVarianteSkuNavigation")]
    public virtual ICollection<HistorialPreciosBase> HistorialPreciosBaseLista { get; set; } = new List<HistorialPreciosBase>();

    [InverseProperty("IdVarianteSkuNavigation")]
    public virtual ICollection<RutinasProductos> RutinasProductosLista { get; set; } = new List<RutinasProductos>();

    [InverseProperty("IdVarianteSkuNavigation")]
    public virtual ICollection<ItemsCarrito> ItemsCarritoLista { get; set; } = new List<ItemsCarrito>();

    [InverseProperty("IdVarianteSkuNavigation")]
    public virtual ICollection<SuscripcionesItems> SuscripcionesItemsLista { get; set; } = new List<SuscripcionesItems>();

    [InverseProperty("IdVarianteSkuRegaloNavigation")]
    public virtual ICollection<RegalosPorCompraGwp> RegalosPorCompraGwpLista { get; set; } = new List<RegalosPorCompraGwp>();

    [InverseProperty("IdVarianteSkuNavigation")]
    public virtual ICollection<OrdenesDetalles> OrdenesDetallesLista { get; set; } = new List<OrdenesDetalles>();

    [InverseProperty("IdVarianteSkuNavigation")]
    public virtual ICollection<ReservasTemporalesStock> ReservasTemporalesStockLista { get; set; } = new List<ReservasTemporalesStock>();

    [InverseProperty("IdVarianteSkuNavigation")]
    public virtual ICollection<VentasFlashHorarias> VentasFlashHorariasLista { get; set; } = new List<VentasFlashHorarias>();

    [InverseProperty("IdVarianteSkuNavigation")]
    public virtual ICollection<ProveedorProductos> ProveedorProductosLista { get; set; } = new List<ProveedorProductos>();

    [InverseProperty("IdVarianteSkuNavigation")]
    public virtual ICollection<RequisicionesDetalles> RequisicionesDetallesLista { get; set; } = new List<RequisicionesDetalles>();

    [InverseProperty("IdVarianteSkuNavigation")]
    public virtual ICollection<OrdenesCompraDetalles> OrdenesCompraDetallesLista { get; set; } = new List<OrdenesCompraDetalles>();

    [InverseProperty("IdVarianteSkuNavigation")]
    public virtual ICollection<RecepcionesDetalles> RecepcionesDetallesLista { get; set; } = new List<RecepcionesDetalles>();

    [InverseProperty("IdVarianteSkuNavigation")]
    public virtual ICollection<LotesFabricacionSanitaria> LotesFabricacionSanitariaLista { get; set; } = new List<LotesFabricacionSanitaria>();

}
