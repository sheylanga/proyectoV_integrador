using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("certificaciones_sanitarias", Schema = "catalogo")]
public partial class CertificacionesSanitarias
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_certificacion")]
    [StringLength(30)]
    public string CodigoCertificacion { get; set; } = null!;

    [Column("nombre_certificacion")]
    [StringLength(80)]
    public string NombreCertificacion { get; set; } = null!;

    [Column("organismo_certificador")]
    [StringLength(100)]
    public string OrganismoCertificador { get; set; } = null!;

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

    [InverseProperty("IdCertificacionSanitariaNavigation")]
    public virtual ICollection<ProductosMaestros> ProductosMaestrosLista { get; set; } = new List<ProductosMaestros>();

}
