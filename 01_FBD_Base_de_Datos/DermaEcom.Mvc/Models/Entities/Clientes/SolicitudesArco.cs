using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("solicitudes_arco", Schema = "clientes")]
public partial class SolicitudesArco
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("folio_solicitud")]
    [StringLength(35)]
    public string FolioSolicitud { get; set; } = null!;

    [Column("ID_cliente")]
    public long IdCliente { get; set; }

    [Column("tipo_derecho")]
    [StringLength(20)]
    public string TipoDerecho { get; set; } = null!;

    [Column("motivo_solicitud")]
    [StringLength(500)]
    public string MotivoSolicitud { get; set; } = null!;

    [Column("estado_tramite")]
    [StringLength(20)]
    public string EstadoTramite { get; set; } = null!;

    [Column("fecha_limite_respuesta", TypeName = "date")]
    public DateOnly FechaLimiteRespuesta { get; set; }

    [Column("resolucion_juridica")]
    [StringLength(1000)]
    public string? ResolucionJuridica { get; set; }

    [Column("fecha_resolucion", TypeName = "datetime2(3)")]
    public DateTime? FechaResolucion { get; set; }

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
    [InverseProperty("SolicitudesArcoLista")]
    public virtual Clientes IdClienteNavigation { get; set; } = null!;

}
