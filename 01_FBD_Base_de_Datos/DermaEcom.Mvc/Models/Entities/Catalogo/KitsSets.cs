using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("kits_sets", Schema = "catalogo")]
public partial class KitsSets
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_kit")]
    [StringLength(40)]
    public string CodigoKit { get; set; } = null!;

    [Column("nombre_kit")]
    [StringLength(120)]
    public string NombreKit { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(300)]
    public string Descripcion { get; set; } = null!;

    [Column("descuento_porcentual_kit", TypeName = "decimal(5, 2)")]
    public decimal DescuentoPorcentualKit { get; set; }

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

    [InverseProperty("IdKitNavigation")]
    public virtual ICollection<KitsItems> KitsItemsLista { get; set; } = new List<KitsItems>();

}
