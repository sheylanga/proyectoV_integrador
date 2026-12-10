using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("planes_suscripcion", Schema = "ventas")]
public partial class PlanesSuscripcion
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_plan")]
    [StringLength(30)]
    public string CodigoPlan { get; set; } = null!;

    [Column("nombre_plan")]
    [StringLength(100)]
    public string NombrePlan { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(300)]
    public string Descripcion { get; set; } = null!;

    [Column("precio_recurrente_base", TypeName = "decimal(12, 2)")]
    public decimal PrecioRecurrenteBase { get; set; }

    [Column("descuento_porcentual_fidelidad", TypeName = "decimal(5, 2)")]
    public decimal DescuentoPorcentualFidelidad { get; set; }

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

    [InverseProperty("IdPlanSuscripcionNavigation")]
    public virtual ICollection<SuscripcionesCliente> SuscripcionesClienteLista { get; set; } = new List<SuscripcionesCliente>();

}
