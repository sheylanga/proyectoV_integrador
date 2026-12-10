using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("proveedor_slas", Schema = "compras")]
public partial class ProveedorSlas
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_proveedor")]
    public long IdProveedor { get; set; }

    [Column("tiempo_promedio_entrega_dias")]
    public int TiempoPromedioEntregaDias { get; set; }

    [Column("porcentaje_tolerancia_mermas", TypeName = "decimal(4, 2)")]
    public decimal PorcentajeToleranciaMermas { get; set; }

    [Column("penalizacion_por_dia_retraso_porc", TypeName = "decimal(4, 2)")]
    public decimal PenalizacionPorDiaRetrasoPorc { get; set; }

    [Column("vigencia_acuerdo_fin", TypeName = "date")]
    public DateOnly VigenciaAcuerdoFin { get; set; }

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
    [InverseProperty("ProveedorSlasLista")]
    public virtual Proveedores IdProveedorNavigation { get; set; } = null!;

}
