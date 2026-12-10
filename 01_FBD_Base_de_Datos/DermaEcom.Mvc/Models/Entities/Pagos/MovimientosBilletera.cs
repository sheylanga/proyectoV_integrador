using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("movimientos_billetera", Schema = "pagos")]
public partial class MovimientosBilletera
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_billetera")]
    public long IdBilletera { get; set; }

    [Column("tipo_movimiento")]
    [StringLength(20)]
    public string TipoMovimiento { get; set; } = null!;

    [Column("monto", TypeName = "decimal(12, 2)")]
    public decimal Monto { get; set; }

    [Column("saldo_anterior", TypeName = "decimal(12, 2)")]
    public decimal SaldoAnterior { get; set; }

    [Column("saldo_posterior", TypeName = "decimal(12, 2)")]
    public decimal SaldoPosterior { get; set; }

    [Column("descripcion_motivo")]
    [StringLength(200)]
    public string DescripcionMotivo { get; set; } = null!;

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

    [ForeignKey("IdBilletera")]
    [InverseProperty("MovimientosBilleteraLista")]
    public virtual BilleteraElectronica IdBilleteraNavigation { get; set; } = null!;

}
