using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("redenciones_giftcards", Schema = "pagos")]
public partial class RedencionesGiftcards
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_giftcard")]
    public long IdGiftcard { get; set; }

    [Column("ID_orden")]
    public long IdOrden { get; set; }

    [Column("monto_redimido", TypeName = "decimal(12, 2)")]
    public decimal MontoRedimido { get; set; }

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

    [ForeignKey("IdGiftcard")]
    [InverseProperty("RedencionesGiftcardsLista")]
    public virtual TarjetasRegaloGiftcards IdGiftcardNavigation { get; set; } = null!;

    [ForeignKey("IdOrden")]
    [InverseProperty("RedencionesGiftcardsLista")]
    public virtual Ordenes IdOrdenNavigation { get; set; } = null!;

}
