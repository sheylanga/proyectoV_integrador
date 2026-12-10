using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("billetera_electronica", Schema = "pagos")]
public partial class BilleteraElectronica
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_cliente")]
    public long IdCliente { get; set; }

    [Column("saldo_disponible", TypeName = "decimal(12, 2)")]
    public decimal SaldoDisponible { get; set; }

    [Column("saldo_bloqueado_retenido", TypeName = "decimal(12, 2)")]
    public decimal SaldoBloqueadoRetenido { get; set; }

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

    [ForeignKey("IdCliente")]
    [InverseProperty("BilleteraElectronicaLista")]
    public virtual Clientes IdClienteNavigation { get; set; } = null!;

    [InverseProperty("IdBilleteraNavigation")]
    public virtual ICollection<MovimientosBilletera> MovimientosBilleteraLista { get; set; } = new List<MovimientosBilletera>();

}
