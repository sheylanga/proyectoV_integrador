using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("evaluaciones_antifraude", Schema = "pagos")]
public partial class EvaluacionesAntifraude
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_orden")]
    public long IdOrden { get; set; }

    [Column("ID_regla_antifraude")]
    public long? IdReglaAntifraude { get; set; }

    [Column("score_riesgo_total")]
    public int ScoreRiesgoTotal { get; set; }

    [Column("nivel_riesgo")]
    [StringLength(20)]
    public string NivelRiesgo { get; set; } = null!;

    [Column("ip_origen")]
    [StringLength(45)]
    public string IpOrigen { get; set; } = null!;

    [Column("distancia_geografica_km")]
    public int? DistanciaGeograficaKm { get; set; }

    [Column("dispositivo_sospechoso")]
    public bool DispositivoSospechoso { get; set; }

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

    [ForeignKey("IdOrden")]
    [InverseProperty("EvaluacionesAntifraudeLista")]
    public virtual Ordenes IdOrdenNavigation { get; set; } = null!;

    [ForeignKey("IdReglaAntifraude")]
    [InverseProperty("EvaluacionesAntifraudeLista")]
    public virtual ReglasAntifraude? IdReglaAntifraudeNavigation { get; set; }

}
