using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("tipos_movimiento_inventario", Schema = "wms")]
public partial class TiposMovimientoInventario
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_movimiento")]
    [StringLength(20)]
    public string CodigoMovimiento { get; set; } = null!;

    [Column("nombre_movimiento")]
    [StringLength(60)]
    public string NombreMovimiento { get; set; } = null!;

    [Column("signo_afectacion")]
    public int SignoAfectacion { get; set; }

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

    [InverseProperty("IdTipoMovimientoNavigation")]
    public virtual ICollection<KardexMovimientos> KardexMovimientosLista { get; set; } = new List<KardexMovimientos>();

}
