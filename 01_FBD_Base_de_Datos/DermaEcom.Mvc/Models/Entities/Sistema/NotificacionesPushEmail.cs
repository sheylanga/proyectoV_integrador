using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("notificaciones_push_email", Schema = "sistema")]
public partial class NotificacionesPushEmail
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_usuario_destinatario")]
    public long IdUsuarioDestinatario { get; set; }

    [Column("tipo_canal")]
    [StringLength(20)]
    public string TipoCanal { get; set; } = null!;

    [Column("titulo_asunto")]
    [StringLength(150)]
    public string TituloAsunto { get; set; } = null!;

    [Column("cuerpo_mensaje")]
    public string CuerpoMensaje { get; set; } = null!;

    [Column("enviada")]
    public bool Enviada { get; set; }

    [Column("fecha_envio", TypeName = "datetime2(3)")]
    public DateTime? FechaEnvio { get; set; }

    [Column("error_envio")]
    [StringLength(300)]
    public string? ErrorEnvio { get; set; }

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

    [ForeignKey("IdUsuarioDestinatario")]
    [InverseProperty("NotificacionesPushEmailLista")]
    public virtual Usuarios IdUsuarioDestinatarioNavigation { get; set; } = null!;

}
