using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("tipos_evento_sistema", Schema = "auditoria")]
public partial class TiposEventoSistema
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_evento")]
    [StringLength(30)]
    public string CodigoEvento { get; set; } = null!;

    [Column("nombre_evento")]
    [StringLength(80)]
    public string NombreEvento { get; set; } = null!;

    [Column("nivel_severidad")]
    [StringLength(20)]
    public string NivelSeveridad { get; set; } = null!;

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

    [InverseProperty("IdTipoEventoNavigation")]
    public virtual ICollection<BitacoraSeguridadGlobal> BitacoraSeguridadGlobalLista { get; set; } = new List<BitacoraSeguridadGlobal>();

}
