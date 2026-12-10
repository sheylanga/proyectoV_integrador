using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("formula_ingredientes", Schema = "catalogo")]
public partial class FormulaIngredientes
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_producto")]
    public long IdProducto { get; set; }

    [Column("ID_ingrediente")]
    public long IdIngrediente { get; set; }

    [Column("orden_en_etiqueta")]
    public int OrdenEnEtiqueta { get; set; }

    [Column("porcentaje_concentracion", TypeName = "decimal(5, 2)")]
    public decimal? PorcentajeConcentracion { get; set; }

    [Column("es_principio_activo")]
    public bool EsPrincipioActivo { get; set; }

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

    [ForeignKey("IdProducto")]
    [InverseProperty("FormulaIngredientesLista")]
    public virtual ProductosMaestros IdProductoNavigation { get; set; } = null!;

    [ForeignKey("IdIngrediente")]
    [InverseProperty("FormulaIngredientesLista")]
    public virtual IngredientesInci IdIngredienteNavigation { get; set; } = null!;

}
