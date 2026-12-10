using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("complementos_pago", Schema = "fiscal")]
public partial class ComplementosPago
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_factura")]
    public long IdFactura { get; set; }

    [Column("ID_transaccion")]
    public long IdTransaccion { get; set; }

    [Column("uuid_sat_complemento")]
    public Guid UuidSatComplemento { get; set; }

    [Column("numero_parcialidad")]
    public int NumeroParcialidad { get; set; }

    [Column("saldo_anterior", TypeName = "decimal(12, 2)")]
    public decimal SaldoAnterior { get; set; }

    [Column("monto_pagado", TypeName = "decimal(12, 2)")]
    public decimal MontoPagado { get; set; }

    [Column("saldo_insoluto", TypeName = "decimal(12, 2)")]
    public decimal SaldoInsoluto { get; set; }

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

    [ForeignKey("IdFactura")]
    [InverseProperty("ComplementosPagoLista")]
    public virtual FacturasCfdi IdFacturaNavigation { get; set; } = null!;

    [ForeignKey("IdTransaccion")]
    [InverseProperty("ComplementosPagoLista")]
    public virtual Transacciones IdTransaccionNavigation { get; set; } = null!;

}
