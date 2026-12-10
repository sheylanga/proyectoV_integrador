using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("evaluaciones_diagnostico", Schema = "clientes")]
public partial class EvaluacionesDiagnostico
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_cliente")]
    public long IdCliente { get; set; }

    [Column("ID_cuestionario")]
    public long IdCuestionario { get; set; }

    [Column("fecha_realizacion", TypeName = "datetime2(3)")]
    public DateTime FechaRealizacion { get; set; }

    [Column("puntaje_total")]
    public int PuntajeTotal { get; set; }

    [Column("diagnostico_sugerido")]
    [StringLength(150)]
    public string DiagnosticoSugerido { get; set; } = null!;

    [Column("observaciones_dermoconsultor")]
    [StringLength(500)]
    public string? ObservacionesDermoconsultor { get; set; }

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

    [ForeignKey("IdCliente")]
    [InverseProperty("EvaluacionesDiagnosticoLista")]
    public virtual Clientes IdClienteNavigation { get; set; } = null!;

    [ForeignKey("IdCuestionario")]
    [InverseProperty("EvaluacionesDiagnosticoLista")]
    public virtual CuestionariosDiagnostico IdCuestionarioNavigation { get; set; } = null!;

    [InverseProperty("IdEvaluacionNavigation")]
    public virtual ICollection<RespuestasEvaluacion> RespuestasEvaluacionLista { get; set; } = new List<RespuestasEvaluacion>();

}
