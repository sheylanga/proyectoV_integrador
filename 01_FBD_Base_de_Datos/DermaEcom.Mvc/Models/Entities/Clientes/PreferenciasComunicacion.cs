using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("preferencias_comunicacion", Schema = "clientes")]
public partial class PreferenciasComunicacion
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_cliente")]
    public long IdCliente { get; set; }

    [Column("canal_email")]
    public bool CanalEmail { get; set; }

    [Column("canal_sms")]
    public bool CanalSms { get; set; }

    [Column("canal_whatsapp")]
    public bool CanalWhatsapp { get; set; }

    [Column("notificaciones_ofertas")]
    public bool NotificacionesOfertas { get; set; }

    [Column("alertas_reabastecimiento_rutina")]
    public bool AlertasReabastecimientoRutina { get; set; }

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
    [InverseProperty("PreferenciasComunicacionLista")]
    public virtual Clientes IdClienteNavigation { get; set; } = null!;

}
