using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("alergenos_ingrediente", Schema = "catalogo")]
public partial class AlergenosIngrediente
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_ingrediente")]
    public long IdIngrediente { get; set; }

    [Column("nombre_alergeno")]
    [StringLength(80)]
    public string NombreAlergeno { get; set; } = null!;

    [Column("clasificacion_riesgo")]
    [StringLength(30)]
    public string ClasificacionRiesgo { get; set; } = null!;

    [Column("advertencia_etiqueta")]
    [StringLength(255)]
    public string AdvertenciaEtiqueta { get; set; } = null!;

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

    [ForeignKey("IdIngrediente")]
    [InverseProperty("AlergenosIngredienteLista")]
    public virtual IngredientesInci IdIngredienteNavigation { get; set; } = null!;

}
