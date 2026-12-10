using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("conteos_ciclicos_detalles", Schema = "wms")]
public partial class ConteosCiclicosDetalles
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_conteo_ciclico")]
    public long IdConteoCiclico { get; set; }

    [Column("ID_inventario_stock")]
    public long IdInventarioStock { get; set; }

    [Column("stock_sistema_teorico")]
    public int StockSistemaTeorico { get; set; }

    [Column("stock_conteo_fisico")]
    public int StockConteoFisico { get; set; }

    [Column("diferencia_piezas")]
    public int DiferenciaPiezas { get; set; }

    [Column("justificacion_ajuste")]
    [StringLength(250)]
    public string? JustificacionAjuste { get; set; }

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

    [ForeignKey("IdConteoCiclico")]
    [InverseProperty("ConteosCiclicosDetallesLista")]
    public virtual ConteosCiclicosAuditoria IdConteoCiclicoNavigation { get; set; } = null!;

    [ForeignKey("IdInventarioStock")]
    [InverseProperty("ConteosCiclicosDetallesLista")]
    public virtual InventarioLotesUbicacion IdInventarioStockNavigation { get; set; } = null!;

}
