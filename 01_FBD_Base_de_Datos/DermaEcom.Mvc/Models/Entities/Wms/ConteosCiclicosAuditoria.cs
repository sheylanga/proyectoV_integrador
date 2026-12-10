using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("conteos_ciclicos_auditoria", Schema = "wms")]
public partial class ConteosCiclicosAuditoria
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("folio_auditoria")]
    [StringLength(35)]
    public string FolioAuditoria { get; set; } = null!;

    [Column("ID_almacen")]
    public long IdAlmacen { get; set; }

    [Column("fecha_conteo", TypeName = "date")]
    public DateOnly FechaConteo { get; set; }

    [Column("tipo_conteo")]
    [StringLength(20)]
    public string TipoConteo { get; set; } = null!;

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

    [ForeignKey("IdAlmacen")]
    [InverseProperty("ConteosCiclicosAuditoriaLista")]
    public virtual AlmacenesCedis IdAlmacenNavigation { get; set; } = null!;

    [InverseProperty("IdConteoCiclicoNavigation")]
    public virtual ICollection<ConteosCiclicosDetalles> ConteosCiclicosDetallesLista { get; set; } = new List<ConteosCiclicosDetalles>();

}
