using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("regimenes_sat", Schema = "fiscal")]
public partial class RegimenesSat
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("clave_regimen_sat")]
    [StringLength(4)]
    [Unicode(false)]
    public string ClaveRegimenSat { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(200)]
    public string Descripcion { get; set; } = null!;

    [Column("aplica_persona_fisica")]
    public bool AplicaPersonaFisica { get; set; }

    [Column("aplica_persona_moral")]
    public bool AplicaPersonaMoral { get; set; }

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

    [InverseProperty("IdRegimenSatNavigation")]
    public virtual ICollection<DatosFiscalesCliente> DatosFiscalesClienteLista { get; set; } = new List<DatosFiscalesCliente>();

}
