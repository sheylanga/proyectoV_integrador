using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("comisiones_afiliados", Schema = "ventas")]
public partial class ComisionesAfiliados
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_afiliado")]
    public long IdAfiliado { get; set; }

    [Column("ID_orden")]
    public long IdOrden { get; set; }

    [Column("monto_base_calculo", TypeName = "decimal(12, 2)")]
    public decimal MontoBaseCalculo { get; set; }

    [Column("monto_comision", TypeName = "decimal(12, 2)")]
    public decimal MontoComision { get; set; }

    [Column("estado_pago")]
    [StringLength(20)]
    public string EstadoPago { get; set; } = null!;

    [Column("fecha_dispersion_pago", TypeName = "datetime2(3)")]
    public DateTime? FechaDispersionPago { get; set; }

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

    [ForeignKey("IdAfiliado")]
    [InverseProperty("ComisionesAfiliadosLista")]
    public virtual AfiliadosInfluencers IdAfiliadoNavigation { get; set; } = null!;

    [ForeignKey("IdOrden")]
    [InverseProperty("ComisionesAfiliadosLista")]
    public virtual Ordenes IdOrdenNavigation { get; set; } = null!;

}
