using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("tipos_descuento", Schema = "ventas")]
public partial class TiposDescuento
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_descuento")]
    [StringLength(20)]
    public string CodigoDescuento { get; set; } = null!;

    [Column("nombre")]
    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(200)]
    public string Descripcion { get; set; } = null!;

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

    [InverseProperty("IdTipoDescuentoNavigation")]
    public virtual ICollection<OrdenesDescuentos> OrdenesDescuentosLista { get; set; } = new List<OrdenesDescuentos>();

    [InverseProperty("IdTipoDescuentoNavigation")]
    public virtual ICollection<Cupones> CuponesLista { get; set; } = new List<Cupones>();

}
