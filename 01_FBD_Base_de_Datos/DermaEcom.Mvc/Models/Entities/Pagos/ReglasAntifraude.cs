using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("reglas_antifraude", Schema = "pagos")]
public partial class ReglasAntifraude
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_regla")]
    [StringLength(30)]
    public string CodigoRegla { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(200)]
    public string Descripcion { get; set; } = null!;

    [Column("puntaje_riesgo_asignado")]
    public int PuntajeRiesgoAsignado { get; set; }

    [Column("bloqueo_automatico")]
    public bool BloqueoAutomatico { get; set; }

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

    [InverseProperty("IdReglaAntifraudeNavigation")]
    public virtual ICollection<EvaluacionesAntifraude> EvaluacionesAntifraudeLista { get; set; } = new List<EvaluacionesAntifraude>();

}
