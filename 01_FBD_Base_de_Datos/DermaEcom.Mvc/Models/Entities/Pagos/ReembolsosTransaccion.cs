using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("reembolsos_transaccion", Schema = "pagos")]
public partial class ReembolsosTransaccion
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_transaccion")]
    public long IdTransaccion { get; set; }

    [Column("folio_reembolso_pasarela")]
    [StringLength(80)]
    public string FolioReembolsoPasarela { get; set; } = null!;

    [Column("monto_reembolsado", TypeName = "decimal(12, 2)")]
    public decimal MontoReembolsado { get; set; }

    [Column("motivo_reembolso")]
    [StringLength(250)]
    public string MotivoReembolso { get; set; } = null!;

    [Column("fecha_reembolso", TypeName = "datetime2(3)")]
    public DateTime FechaReembolso { get; set; }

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

    [ForeignKey("IdTransaccion")]
    [InverseProperty("ReembolsosTransaccionLista")]
    public virtual Transacciones IdTransaccionNavigation { get; set; } = null!;

}
