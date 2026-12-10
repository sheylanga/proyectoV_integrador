using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("ventas_flash_horarias", Schema = "promos")]
public partial class VentasFlashHorarias
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_variante_sku")]
    public long IdVarianteSku { get; set; }

    [Column("precio_oferta_flash", TypeName = "decimal(12, 2)")]
    public decimal PrecioOfertaFlash { get; set; }

    [Column("stock_destinado_flash")]
    public int StockDestinadoFlash { get; set; }

    [Column("stock_vendido_flash")]
    public int StockVendidoFlash { get; set; }

    [Column("fecha_hora_inicio", TypeName = "datetime2(3)")]
    public DateTime FechaHoraInicio { get; set; }

    [Column("fecha_hora_fin", TypeName = "datetime2(3)")]
    public DateTime FechaHoraFin { get; set; }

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
    [InverseProperty("VentasFlashHorariasLista")]
    public virtual VariantesSku IdVarianteSkuNavigation { get; set; } = null!;

}
