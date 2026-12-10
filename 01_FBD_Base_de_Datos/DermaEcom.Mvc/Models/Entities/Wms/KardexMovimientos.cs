using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("kardex_movimientos", Schema = "wms")]
public partial class KardexMovimientos
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_inventario_stock")]
    public long IdInventarioStock { get; set; }

    [Column("ID_tipo_movimiento")]
    public long IdTipoMovimiento { get; set; }

    [Column("cantidad_movimiento")]
    public int CantidadMovimiento { get; set; }

    [Column("saldo_anterior")]
    public int SaldoAnterior { get; set; }

    [Column("saldo_resultante")]
    public int SaldoResultante { get; set; }

    [Column("folio_documento_origen")]
    [StringLength(50)]
    public string FolioDocumentoOrigen { get; set; } = null!;

    [Column("costo_unitario_movimiento", TypeName = "decimal(12, 2)")]
    public decimal CostoUnitarioMovimiento { get; set; }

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

    [ForeignKey("IdInventarioStock")]
    [InverseProperty("KardexMovimientosLista")]
    public virtual InventarioLotesUbicacion IdInventarioStockNavigation { get; set; } = null!;

    [ForeignKey("IdTipoMovimiento")]
    [InverseProperty("KardexMovimientosLista")]
    public virtual TiposMovimientoInventario IdTipoMovimientoNavigation { get; set; } = null!;

}
