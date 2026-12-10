using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("cupones_categorias_excluidas", Schema = "promos")]
public partial class CuponesCategoriasExcluidas
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_cupon")]
    public long IdCupon { get; set; }

    [Column("ID_categoria")]
    public long IdCategoria { get; set; }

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

    [ForeignKey("IdCupon")]
    [InverseProperty("CuponesCategoriasExcluidasLista")]
    public virtual Cupones IdCuponNavigation { get; set; } = null!;

    [ForeignKey("IdCategoria")]
    [InverseProperty("CuponesCategoriasExcluidasLista")]
    public virtual Categorias IdCategoriaNavigation { get; set; } = null!;

}
