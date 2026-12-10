using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("solicitudes_rma", Schema = "postventa")]
public partial class SolicitudesRma
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("folio_rma")]
    [StringLength(35)]
    public string FolioRma { get; set; } = null!;

    [Column("ID_orden")]
    public long IdOrden { get; set; }

    [Column("ID_motivo_rma")]
    public long IdMotivoRma { get; set; }

    [Column("estado_rma")]
    [StringLength(20)]
    public string EstadoRma { get; set; } = null!;

    [Column("fotografia_evidencia_url")]
    [StringLength(300)]
    public string FotografiaEvidenciaUrl { get; set; } = null!;

    [Column("descripcion_caso_cliente")]
    [StringLength(500)]
    public string DescripcionCasoCliente { get; set; } = null!;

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
    [InverseProperty("SolicitudesRmaLista")]
    public virtual Ordenes IdOrdenNavigation { get; set; } = null!;

    [ForeignKey("IdMotivoRma")]
    [InverseProperty("SolicitudesRmaLista")]
    public virtual MotivosDevolucionRma IdMotivoRmaNavigation { get; set; } = null!;

    [InverseProperty("IdSolicitudRmaNavigation")]
    public virtual ICollection<RmaDetalles> RmaDetallesLista { get; set; } = new List<RmaDetalles>();

}
