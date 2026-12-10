using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("facturas_partidas", Schema = "fiscal")]
public partial class FacturasPartidas
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_factura")]
    public long IdFactura { get; set; }

    [Column("clave_producto_servicio_sat")]
    [StringLength(10)]
    [Unicode(false)]
    public string ClaveProductoServicioSat { get; set; } = null!;

    [Column("clave_unidad_sat")]
    [StringLength(5)]
    [Unicode(false)]
    public string ClaveUnidadSat { get; set; } = null!;

    [Column("cantidad", TypeName = "decimal(12, 2)")]
    public decimal Cantidad { get; set; }

    [Column("valor_unitario", TypeName = "decimal(12, 2)")]
    public decimal ValorUnitario { get; set; }

    [Column("importe_neto", TypeName = "decimal(12, 2)")]
    public decimal ImporteNeto { get; set; }

    [Column("objeto_impuesto")]
    [StringLength(3)]
    [Unicode(false)]
    public string ObjetoImpuesto { get; set; } = null!;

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
    [InverseProperty("FacturasPartidasLista")]
    public virtual FacturasCfdi IdFacturaNavigation { get; set; } = null!;

}
