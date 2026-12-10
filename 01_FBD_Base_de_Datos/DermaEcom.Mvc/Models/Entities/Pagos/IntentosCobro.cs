using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("intentos_cobro", Schema = "pagos")]
public partial class IntentosCobro
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_transaccion")]
    public long IdTransaccion { get; set; }

    [Column("numero_intento")]
    public int NumeroIntento { get; set; }

    [Column("codigo_respuesta_http")]
    public int CodigoRespuestaHttp { get; set; }

    [Column("payload_solicitud_sanitizado")]
    public string PayloadSolicitudSanitizado { get; set; } = null!;

    [Column("payload_respuesta_pasarela")]
    public string PayloadRespuestaPasarela { get; set; } = null!;

    [Column("mensaje_error_banco")]
    [StringLength(250)]
    public string? MensajeErrorBanco { get; set; }

    [Column("fecha_intento", TypeName = "datetime2(3)")]
    public DateTime FechaIntento { get; set; }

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

    [ForeignKey("IdTransaccion")]
    [InverseProperty("IntentosCobroLista")]
    public virtual Transacciones IdTransaccionNavigation { get; set; } = null!;

}
