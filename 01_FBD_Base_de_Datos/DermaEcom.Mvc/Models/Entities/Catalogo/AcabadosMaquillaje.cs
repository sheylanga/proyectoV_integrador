using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("acabados_maquillaje", Schema = "catalogo")]
public partial class AcabadosMaquillaje
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_acabado")]
    [StringLength(20)]
    public string CodigoAcabado { get; set; } = null!;

    [Column("nombre_acabado")]
    [StringLength(50)]
    public string NombreAcabado { get; set; } = null!;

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

    [InverseProperty("IdAcabadoNavigation")]
    public virtual ICollection<TonosVariante> TonosVarianteLista { get; set; } = new List<TonosVariante>();

}
