using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("tickets_mensajes", Schema = "postventa")]
public partial class TicketsMensajes
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_ticket")]
    public long IdTicket { get; set; }

    [Column("ID_usuario_emisor")]
    public long IdUsuarioEmisor { get; set; }

    [Column("mensaje_cuerpo")]
    public string MensajeCuerpo { get; set; } = null!;

    [Column("adjunto_url")]
    [StringLength(300)]
    public string? AdjuntoUrl { get; set; }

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

    [ForeignKey("IdTicket")]
    [InverseProperty("TicketsMensajesLista")]
    public virtual TicketsSoporte IdTicketNavigation { get; set; } = null!;

    [ForeignKey("IdUsuarioEmisor")]
    [InverseProperty("TicketsMensajesLista")]
    public virtual Usuarios IdUsuarioEmisorNavigation { get; set; } = null!;

}
