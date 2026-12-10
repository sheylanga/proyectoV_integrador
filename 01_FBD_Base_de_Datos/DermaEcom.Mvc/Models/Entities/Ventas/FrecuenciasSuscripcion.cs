using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("frecuencias_suscripcion", Schema = "ventas")]
public partial class FrecuenciasSuscripcion
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_frecuencia")]
    [StringLength(20)]
    public string CodigoFrecuencia { get; set; } = null!;

    [Column("nombre")]
    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    [Column("intervalo_dias")]
    public int IntervaloDias { get; set; }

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

    [InverseProperty("IdFrecuenciaSuscripcionNavigation")]
    public virtual ICollection<SuscripcionesCliente> SuscripcionesClienteLista { get; set; } = new List<SuscripcionesCliente>();

}
