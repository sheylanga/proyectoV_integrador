using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("transacciones", Schema = "pagos")]
public partial class Transacciones
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("folio_transaccion")]
    [StringLength(45)]
    public string FolioTransaccion { get; set; } = null!;

    [Column("ID_orden")]
    public long IdOrden { get; set; }

    [Column("ID_proveedor_pasarela")]
    public long IdProveedorPasarela { get; set; }

    [Column("ID_metodo_pago")]
    public long IdMetodoPago { get; set; }

    [Column("id_transaccion_externa_pasarela")]
    [StringLength(100)]
    public string IdTransaccionExternaPasarela { get; set; } = null!;

    [Column("monto_transaccion", TypeName = "decimal(12, 2)")]
    public decimal MontoTransaccion { get; set; }

    [Column("moneda")]
    [StringLength(3)]
    [Unicode(false)]
    public string Moneda { get; set; } = null!;

    [Column("estado_pago")]
    [StringLength(20)]
    public string EstadoPago { get; set; } = null!;

    [Column("codigo_autorizacion_bancaria")]
    [StringLength(30)]
    public string? CodigoAutorizacionBancaria { get; set; }

    [Column("fecha_pago_efectuado", TypeName = "datetime2(3)")]
    public DateTime? FechaPagoEfectuado { get; set; }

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

    [ForeignKey("IdOrden")]
    [InverseProperty("TransaccionesLista")]
    public virtual Ordenes IdOrdenNavigation { get; set; } = null!;

    [ForeignKey("IdProveedorPasarela")]
    [InverseProperty("TransaccionesLista")]
    public virtual ProveedoresPasarela IdProveedorPasarelaNavigation { get; set; } = null!;

    [ForeignKey("IdMetodoPago")]
    [InverseProperty("TransaccionesLista")]
    public virtual MetodosPago IdMetodoPagoNavigation { get; set; } = null!;

    [InverseProperty("IdTransaccionNavigation")]
    public virtual ICollection<IntentosCobro> IntentosCobroLista { get; set; } = new List<IntentosCobro>();

    [InverseProperty("IdTransaccionNavigation")]
    public virtual ICollection<ContracargosChargebacks> ContracargosChargebacksLista { get; set; } = new List<ContracargosChargebacks>();

    [InverseProperty("IdTransaccionNavigation")]
    public virtual ICollection<ReembolsosTransaccion> ReembolsosTransaccionLista { get; set; } = new List<ReembolsosTransaccion>();

    [InverseProperty("IdTransaccionNavigation")]
    public virtual ICollection<ComplementosPago> ComplementosPagoLista { get; set; } = new List<ComplementosPago>();

}
