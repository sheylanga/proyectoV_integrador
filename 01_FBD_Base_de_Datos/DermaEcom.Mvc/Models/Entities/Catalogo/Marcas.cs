using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("marcas", Schema = "catalogo")]
public partial class Marcas
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_marca")]
    [StringLength(30)]
    public string CodigoMarca { get; set; } = null!;

    [Column("nombre_marca")]
    [StringLength(100)]
    public string NombreMarca { get; set; } = null!;

    [Column("pais_origen")]
    [StringLength(60)]
    public string PaisOrigen { get; set; } = null!;

    [Column("sitio_web")]
    [StringLength(200)]
    public string? SitioWeb { get; set; }

    [Column("es_dermocosmetica")]
    public bool EsDermocosmetica { get; set; }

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

    [InverseProperty("IdMarcaNavigation")]
    public virtual ICollection<ProductosMaestros> ProductosMaestrosLista { get; set; } = new List<ProductosMaestros>();

}
