using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("subcategorias", Schema = "catalogo")]
public partial class Subcategorias
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_categoria")]
    public long IdCategoria { get; set; }

    [Column("codigo_subcategoria")]
    [StringLength(30)]
    public string CodigoSubcategoria { get; set; } = null!;

    [Column("nombre_subcategoria")]
    [StringLength(80)]
    public string NombreSubcategoria { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(255)]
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

    [ForeignKey("IdCategoria")]
    [InverseProperty("SubcategoriasLista")]
    public virtual Categorias IdCategoriaNavigation { get; set; } = null!;

    [InverseProperty("IdSubcategoriaNavigation")]
    public virtual ICollection<ProductosMaestros> ProductosMaestrosLista { get; set; } = new List<ProductosMaestros>();

}
