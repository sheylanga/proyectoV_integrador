using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("preguntas_diagnostico", Schema = "clientes")]
public partial class PreguntasDiagnostico
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_cuestionario")]
    public long IdCuestionario { get; set; }

    [Column("numero_orden")]
    public int NumeroOrden { get; set; }

    [Column("enunciado_pregunta")]
    [StringLength(255)]
    public string EnunciadoPregunta { get; set; } = null!;

    [Column("tipo_respuesta")]
    [StringLength(30)]
    public string TipoRespuesta { get; set; } = null!;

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

    [ForeignKey("IdCuestionario")]
    [InverseProperty("PreguntasDiagnosticoLista")]
    public virtual CuestionariosDiagnostico IdCuestionarioNavigation { get; set; } = null!;

    [InverseProperty("IdPreguntaNavigation")]
    public virtual ICollection<OpcionesPregunta> OpcionesPreguntaLista { get; set; } = new List<OpcionesPregunta>();

    [InverseProperty("IdPreguntaNavigation")]
    public virtual ICollection<RespuestasEvaluacion> RespuestasEvaluacionLista { get; set; } = new List<RespuestasEvaluacion>();

}
