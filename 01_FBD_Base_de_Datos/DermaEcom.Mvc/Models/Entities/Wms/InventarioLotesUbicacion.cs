using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("inventario_lotes_ubicacion", Schema = "wms")]
public partial class InventarioLotesUbicacion
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_lote")]
    public long IdLote { get; set; }

    [Column("ID_ubicacion")]
    public long IdUbicacion { get; set; }

    [Column("stock_disponible")]
    public int StockDisponible { get; set; }

    [Column("stock_apartado_pedidos")]
    public int StockApartadoPedidos { get; set; }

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

    [ForeignKey("IdLote")]
    [InverseProperty("InventarioLotesUbicacionLista")]
    public virtual LotesFabricacionSanitaria IdLoteNavigation { get; set; } = null!;

    [ForeignKey("IdUbicacion")]
    [InverseProperty("InventarioLotesUbicacionLista")]
    public virtual PasillosUbicaciones IdUbicacionNavigation { get; set; } = null!;

    [InverseProperty("IdInventarioStockNavigation")]
    public virtual ICollection<KardexMovimientos> KardexMovimientosLista { get; set; } = new List<KardexMovimientos>();

    [InverseProperty("IdInventarioStockNavigation")]
    public virtual ICollection<ConteosCiclicosDetalles> ConteosCiclicosDetallesLista { get; set; } = new List<ConteosCiclicosDetalles>();

}
