using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("ingredientes_inci", Schema = "catalogo")]
public partial class IngredientesInci
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_cas")]
    [StringLength(30)]
    [Unicode(false)]
    public string? CodigoCas { get; set; }

    [Column("nombre_inci")]
    [StringLength(120)]
    public string NombreInci { get; set; } = null!;

    [Column("nombre_comun")]
    [StringLength(120)]
    public string NombreComun { get; set; } = null!;

    [Column("funcion_principal")]
    [StringLength(150)]
    public string FuncionPrincipal { get; set; } = null!;

    [Column("es_comedogenico")]
    public bool EsComedogenico { get; set; }

    [Column("indice_comedogenico")]
    public int IndiceComedogenico { get; set; }

    [Column("es_alergeno_frecuente")]
    public bool EsAlergenoFrecuente { get; set; }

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

    [InverseProperty("IdIngredienteNavigation")]
    public virtual ICollection<AlergenosIngrediente> AlergenosIngredienteLista { get; set; } = new List<AlergenosIngrediente>();

    [InverseProperty("IdIngredienteNavigation")]
    public virtual ICollection<FormulaIngredientes> FormulaIngredientesLista { get; set; } = new List<FormulaIngredientes>();

}
