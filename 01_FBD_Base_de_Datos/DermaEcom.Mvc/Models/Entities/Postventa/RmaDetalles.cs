using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("rma_detalles", Schema = "postventa")]
public partial class RmaDetalles
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_solicitud_rma")]
    public long IdSolicitudRma { get; set; }

    [Column("ID_orden_detalle")]
    public long IdOrdenDetalle { get; set; }

    [Column("cantidad_devuelta")]
    public int CantidadDevuelta { get; set; }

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

    [ForeignKey("IdSolicitudRma")]
    [InverseProperty("RmaDetallesLista")]
    public virtual SolicitudesRma IdSolicitudRmaNavigation { get; set; } = null!;

    [ForeignKey("IdOrdenDetalle")]
    [InverseProperty("RmaDetallesLista")]
    public virtual OrdenesDetalles IdOrdenDetalleNavigation { get; set; } = null!;

    [InverseProperty("IdRmaDetalleNavigation")]
    public virtual ICollection<InspeccionSanitariaRetorno> InspeccionSanitariaRetornoLista { get; set; } = new List<InspeccionSanitariaRetorno>();

}
