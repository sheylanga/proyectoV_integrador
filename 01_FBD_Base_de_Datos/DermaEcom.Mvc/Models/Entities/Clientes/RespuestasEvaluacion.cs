using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("respuestas_evaluacion", Schema = "clientes")]
public partial class RespuestasEvaluacion
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_evaluacion")]
    public long IdEvaluacion { get; set; }

    [Column("ID_pregunta")]
    public long IdPregunta { get; set; }

    [Column("ID_opcion_seleccionada")]
    public long IdOpcionSeleccionada { get; set; }

    [Column("valor_texto_adicional")]
    [StringLength(255)]
    public string? ValorTextoAdicional { get; set; }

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

    [ForeignKey("IdEvaluacion")]
    [InverseProperty("RespuestasEvaluacionLista")]
    public virtual EvaluacionesDiagnostico IdEvaluacionNavigation { get; set; } = null!;

    [ForeignKey("IdPregunta")]
    [InverseProperty("RespuestasEvaluacionLista")]
    public virtual PreguntasDiagnostico IdPreguntaNavigation { get; set; } = null!;

    [ForeignKey("IdOpcionSeleccionada")]
    [InverseProperty("RespuestasEvaluacionLista")]
    public virtual OpcionesPregunta IdOpcionSeleccionadaNavigation { get; set; } = null!;

}
