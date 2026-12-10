using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("categorias", Schema = "catalogo")]
public partial class Categorias
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_categoria")]
    [StringLength(30)]
    public string CodigoCategoria { get; set; } = null!;

    [Column("nombre_categoria")]
    [StringLength(80)]
    public string NombreCategoria { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(255)]
    public string Descripcion { get; set; } = null!;

    [Column("ID_categoria_padre")]
    public long? IdCategoriaPadre { get; set; }

    [Column("nivel_arbol")]
    public int NivelArbol { get; set; }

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

    [ForeignKey("IdCategoriaPadre")]
    [InverseProperty("CategoriasCategoriaPadre")]
    public virtual Categorias? IdCategoriaPadreNavigation { get; set; }

    [InverseProperty("IdCategoriaPadreNavigation")]
    public virtual ICollection<Categorias> CategoriasCategoriaPadre { get; set; } = new List<Categorias>();

    [InverseProperty("IdCategoriaNavigation")]
    public virtual ICollection<Subcategorias> SubcategoriasLista { get; set; } = new List<Subcategorias>();

    [InverseProperty("IdCategoriaNavigation")]
    public virtual ICollection<CuponesCategoriasExcluidas> CuponesCategoriasExcluidasLista { get; set; } = new List<CuponesCategoriasExcluidas>();

}
