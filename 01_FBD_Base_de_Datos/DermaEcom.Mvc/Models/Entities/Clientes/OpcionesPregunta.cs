using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("opciones_pregunta", Schema = "clientes")]
public partial class OpcionesPregunta
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_pregunta")]
    public long IdPregunta { get; set; }

    [Column("clave_opcion")]
    [StringLength(20)]
    public string ClaveOpcion { get; set; } = null!;

    [Column("texto_opcion")]
    [StringLength(150)]
    public string TextoOpcion { get; set; } = null!;

    [Column("peso_clinico_puntos")]
    public int PesoClinicoPuntos { get; set; }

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

    [ForeignKey("IdPregunta")]
    [InverseProperty("OpcionesPreguntaLista")]
    public virtual PreguntasDiagnostico IdPreguntaNavigation { get; set; } = null!;

    [InverseProperty("IdOpcionSeleccionadaNavigation")]
    public virtual ICollection<RespuestasEvaluacion> RespuestasEvaluacionLista { get; set; } = new List<RespuestasEvaluacion>();

}
