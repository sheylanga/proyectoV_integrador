using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("ordenes", Schema = "ventas")]
public partial class Ordenes
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("folio_orden")]
    [StringLength(40)]
    public string FolioOrden { get; set; } = null!;

    [Column("ID_cliente")]
    public long IdCliente { get; set; }

    [Column("ID_estado_orden")]
    public long IdEstadoOrden { get; set; }

    [Column("ID_motivo_cancelacion")]
    public long? IdMotivoCancelacion { get; set; }

    [Column("ID_direccion_envio")]
    public long IdDireccionEnvio { get; set; }

    [Column("ID_direccion_facturacion")]
    public long? IdDireccionFacturacion { get; set; }

    [Column("fecha_orden", TypeName = "datetime2(3)")]
    public DateTime FechaOrden { get; set; }

    [Column("subtotal_bruto", TypeName = "decimal(12, 2)")]
    public decimal SubtotalBruto { get; set; }

    [Column("total_descuentos", TypeName = "decimal(12, 2)")]
    public decimal TotalDescuentos { get; set; }

    [Column("total_impuestos_iva", TypeName = "decimal(12, 2)")]
    public decimal TotalImpuestosIva { get; set; }

    [Column("costo_envio", TypeName = "decimal(12, 2)")]
    public decimal CostoEnvio { get; set; }

    [Column("total_neto", TypeName = "decimal(12, 2)")]
    public decimal TotalNeto { get; set; }

    [Column("moneda")]
    [StringLength(3)]
    [Unicode(false)]
    public string Moneda { get; set; } = null!;

    [Column("requiere_factura")]
    public bool RequiereFactura { get; set; }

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
    [InverseProperty("OrdenesLista")]
    public virtual Clientes IdClienteNavigation { get; set; } = null!;

    [ForeignKey("IdEstadoOrden")]
    [InverseProperty("OrdenesLista")]
    public virtual EstadosOrden IdEstadoOrdenNavigation { get; set; } = null!;

    [ForeignKey("IdDireccionEnvio")]
    [InverseProperty("OrdenesDireccionEnvio")]
    public virtual Direcciones IdDireccionEnvioNavigation { get; set; } = null!;

    [ForeignKey("IdDireccionFacturacion")]
    [InverseProperty("OrdenesDireccionFacturacion")]
    public virtual Direcciones? IdDireccionFacturacionNavigation { get; set; }

    [ForeignKey("IdMotivoCancelacion")]
    [InverseProperty("OrdenesLista")]
    public virtual MotivosCancelacionOrden? IdMotivoCancelacionNavigation { get; set; }

    [InverseProperty("IdOrdenNavigation")]
    public virtual ICollection<OrdenesDetalles> OrdenesDetallesLista { get; set; } = new List<OrdenesDetalles>();

    [InverseProperty("IdOrdenNavigation")]
    public virtual ICollection<OrdenesHistorialEstados> OrdenesHistorialEstadosLista { get; set; } = new List<OrdenesHistorialEstados>();

    [InverseProperty("IdOrdenNavigation")]
    public virtual ICollection<OrdenesSplitsAlmacen> OrdenesSplitsAlmacenLista { get; set; } = new List<OrdenesSplitsAlmacen>();

    [InverseProperty("IdOrdenNavigation")]
    public virtual ICollection<OrdenesImpuestos> OrdenesImpuestosLista { get; set; } = new List<OrdenesImpuestos>();

    [InverseProperty("IdOrdenNavigation")]
    public virtual ICollection<OrdenesDescuentos> OrdenesDescuentosLista { get; set; } = new List<OrdenesDescuentos>();

    [InverseProperty("IdOrdenNavigation")]
    public virtual ICollection<OrdenesNotasInstrucciones> OrdenesNotasInstruccionesLista { get; set; } = new List<OrdenesNotasInstrucciones>();

    [InverseProperty("IdOrdenNavigation")]
    public virtual ICollection<ComisionesAfiliados> ComisionesAfiliadosLista { get; set; } = new List<ComisionesAfiliados>();

    [InverseProperty("IdOrdenNavigation")]
    public virtual ICollection<Transacciones> TransaccionesLista { get; set; } = new List<Transacciones>();

    [InverseProperty("IdOrdenNavigation")]
    public virtual ICollection<SplitMultipagos> SplitMultipagosLista { get; set; } = new List<SplitMultipagos>();

    [InverseProperty("IdOrdenNavigation")]
    public virtual ICollection<RedencionesGiftcards> RedencionesGiftcardsLista { get; set; } = new List<RedencionesGiftcards>();

    [InverseProperty("IdOrdenNavigation")]
    public virtual ICollection<EvaluacionesAntifraude> EvaluacionesAntifraudeLista { get; set; } = new List<EvaluacionesAntifraude>();

    [InverseProperty("IdOrdenNavigation")]
    public virtual ICollection<FacturasCfdi> FacturasCfdiLista { get; set; } = new List<FacturasCfdi>();

    [InverseProperty("IdOrdenNavigation")]
    public virtual ICollection<RedencionesCupones> RedencionesCuponesLista { get; set; } = new List<RedencionesCupones>();

    [InverseProperty("IdOrdenNavigation")]
    public virtual ICollection<SolicitudesRma> SolicitudesRmaLista { get; set; } = new List<SolicitudesRma>();

}
