using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("ordenes_splits_almacen", Schema = "ventas")]
public partial class OrdenesSplitsAlmacen
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_orden")]
    public long IdOrden { get; set; }

    [Column("sub_folio_split")]
    [StringLength(45)]
    public string SubFolioSplit { get; set; } = null!;

    [Column("estado_split")]
    [StringLength(30)]
    public string EstadoSplit { get; set; } = null!;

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
    [InverseProperty("OrdenesSplitsAlmacenLista")]
    public virtual Ordenes IdOrdenNavigation { get; set; } = null!;

    [InverseProperty("IdOrdenSplitNavigation")]
    public virtual ICollection<DespachosOrden> DespachosOrdenLista { get; set; } = new List<DespachosOrden>();

}
