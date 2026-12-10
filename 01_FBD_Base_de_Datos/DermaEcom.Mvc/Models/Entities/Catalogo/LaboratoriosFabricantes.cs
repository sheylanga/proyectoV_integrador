using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("laboratorios_fabricantes", Schema = "catalogo")]
public partial class LaboratoriosFabricantes
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("clave_laboratorio")]
    [StringLength(30)]
    public string ClaveLaboratorio { get; set; } = null!;

    [Column("razon_social")]
    [StringLength(150)]
    public string RazonSocial { get; set; } = null!;

    [Column("licencia_sanitaria")]
    [StringLength(80)]
    public string LicenciaSanitaria { get; set; } = null!;

    [Column("pais")]
    [StringLength(60)]
    public string Pais { get; set; } = null!;

    [Column("certificacion_gmp_vigente")]
    public bool CertificacionGmpVigente { get; set; }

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

    [InverseProperty("IdLaboratorioNavigation")]
    public virtual ICollection<ProductosMaestros> ProductosMaestrosLista { get; set; } = new List<ProductosMaestros>();

}
