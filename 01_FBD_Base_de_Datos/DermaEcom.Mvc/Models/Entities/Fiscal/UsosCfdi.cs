using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("usos_cfdi", Schema = "fiscal")]
public partial class UsosCfdi
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("clave_uso_cfdi")]
    [StringLength(5)]
    [Unicode(false)]
    public string ClaveUsoCfdi { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(150)]
    public string Descripcion { get; set; } = null!;

    [Column("aplica_fisica")]
    public bool AplicaFisica { get; set; }

    [Column("aplica_moral")]
    public bool AplicaMoral { get; set; }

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

    [InverseProperty("IdUsoCfdiPredeterminadoNavigation")]
    public virtual ICollection<DatosFiscalesCliente> DatosFiscalesClienteLista { get; set; } = new List<DatosFiscalesCliente>();

}
