using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("ordenes_compra", Schema = "compras")]
public partial class OrdenesCompra
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("folio_orden_compra")]
    [StringLength(35)]
    public string FolioOrdenCompra { get; set; } = null!;

    [Column("ID_proveedor")]
    public long IdProveedor { get; set; }

    [Column("ID_estado_oc")]
    public long IdEstadoOc { get; set; }

    [Column("fecha_emision", TypeName = "datetime2(3)")]
    public DateTime FechaEmision { get; set; }

    [Column("fecha_entrega_esperada", TypeName = "date")]
    public DateOnly FechaEntregaEsperada { get; set; }

    [Column("subtotal", TypeName = "decimal(12, 2)")]
    public decimal Subtotal { get; set; }

    [Column("total_iva", TypeName = "decimal(12, 2)")]
    public decimal TotalIva { get; set; }

    [Column("total_orden_compra", TypeName = "decimal(12, 2)")]
    public decimal TotalOrdenCompra { get; set; }

    [Column("condiciones_pago")]
    [StringLength(150)]
    public string CondicionesPago { get; set; } = null!;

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

    [ForeignKey("IdProveedor")]
    [InverseProperty("OrdenesCompraLista")]
    public virtual Proveedores IdProveedorNavigation { get; set; } = null!;

    [ForeignKey("IdEstadoOc")]
    [InverseProperty("OrdenesCompraLista")]
    public virtual EstadosOrdenCompra IdEstadoOcNavigation { get; set; } = null!;

    [InverseProperty("IdOrdenCompraNavigation")]
    public virtual ICollection<OrdenesCompraDetalles> OrdenesCompraDetallesLista { get; set; } = new List<OrdenesCompraDetalles>();

    [InverseProperty("IdOrdenCompraNavigation")]
    public virtual ICollection<RecepcionesMercancia> RecepcionesMercanciaLista { get; set; } = new List<RecepcionesMercancia>();

}
