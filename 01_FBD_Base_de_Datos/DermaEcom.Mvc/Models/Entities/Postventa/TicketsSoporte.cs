using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("tickets_soporte", Schema = "postventa")]
public partial class TicketsSoporte
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("folio_ticket")]
    [StringLength(35)]
    public string FolioTicket { get; set; } = null!;

    [Column("ID_cliente")]
    public long IdCliente { get; set; }

    [Column("asunto")]
    [StringLength(120)]
    public string Asunto { get; set; } = null!;

    [Column("categoria_ticket")]
    [StringLength(30)]
    public string CategoriaTicket { get; set; } = null!;

    [Column("prioridad")]
    [StringLength(20)]
    public string Prioridad { get; set; } = null!;

    [Column("estado_ticket")]
    [StringLength(20)]
    public string EstadoTicket { get; set; } = null!;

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
    [InverseProperty("TicketsSoporteLista")]
    public virtual Clientes IdClienteNavigation { get; set; } = null!;

    [InverseProperty("IdTicketNavigation")]
    public virtual ICollection<TicketsMensajes> TicketsMensajesLista { get; set; } = new List<TicketsMensajes>();

}
