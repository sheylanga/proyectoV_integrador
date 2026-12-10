using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("cuestionarios_diagnostico", Schema = "clientes")]
public partial class CuestionariosDiagnostico
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_cuestionario")]
    [StringLength(30)]
    public string CodigoCuestionario { get; set; } = null!;

    [Column("titulo")]
    [StringLength(120)]
    public string Titulo { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(255)]
    public string Descripcion { get; set; } = null!;

    [Column("version_clinica")]
    [StringLength(10)]
    public string VersionClinica { get; set; } = null!;

    [Column("vigente_desde", TypeName = "date")]
    public DateOnly VigenteDesde { get; set; }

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

    [InverseProperty("IdCuestionarioNavigation")]
    public virtual ICollection<PreguntasDiagnostico> PreguntasDiagnosticoLista { get; set; } = new List<PreguntasDiagnostico>();

    [InverseProperty("IdCuestionarioNavigation")]
    public virtual ICollection<EvaluacionesDiagnostico> EvaluacionesDiagnosticoLista { get; set; } = new List<EvaluacionesDiagnostico>();

}
