using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("contracargos_chargebacks", Schema = "pagos")]
public partial class ContracargosChargebacks
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_transaccion")]
    public long IdTransaccion { get; set; }

    [Column("folio_disputa_pasarela")]
    [StringLength(60)]
    public string FolioDisputaPasarela { get; set; } = null!;

    [Column("motivo_disputa")]
    [StringLength(150)]
    public string MotivoDisputa { get; set; } = null!;

    [Column("monto_disputado", TypeName = "decimal(12, 2)")]
    public decimal MontoDisputado { get; set; }

    [Column("fecha_notificacion", TypeName = "datetime2(3)")]
    public DateTime FechaNotificacion { get; set; }

    [Column("fecha_limite_evidencia", TypeName = "date")]
    public DateOnly FechaLimiteEvidencia { get; set; }

    [Column("estatus_disputa")]
    [StringLength(20)]
    public string EstatusDisputa { get; set; } = null!;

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
    [InverseProperty("ContracargosChargebacksLista")]
    public virtual Transacciones IdTransaccionNavigation { get; set; } = null!;

}
