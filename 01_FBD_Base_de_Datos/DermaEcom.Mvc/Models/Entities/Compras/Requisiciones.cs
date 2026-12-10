using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("requisiciones", Schema = "compras")]
public partial class Requisiciones
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("folio_requisicion")]
    [StringLength(35)]
    public string FolioRequisicion { get; set; } = null!;

    [Column("departamento_solicitante")]
    [StringLength(80)]
    public string DepartamentoSolicitante { get; set; } = null!;

    [Column("prioridad")]
    [StringLength(20)]
    public string Prioridad { get; set; } = null!;

    [Column("motivo_solicitud")]
    [StringLength(300)]
    public string MotivoSolicitud { get; set; } = null!;

    [Column("fecha_limite_requerida", TypeName = "date")]
    public DateOnly FechaLimiteRequerida { get; set; }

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

    [InverseProperty("IdRequisicionNavigation")]
    public virtual ICollection<RequisicionesDetalles> RequisicionesDetallesLista { get; set; } = new List<RequisicionesDetalles>();

}
