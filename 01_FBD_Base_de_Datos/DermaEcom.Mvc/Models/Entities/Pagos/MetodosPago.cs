using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("metodos_pago", Schema = "pagos")]
public partial class MetodosPago
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_metodo")]
    [StringLength(20)]
    public string CodigoMetodo { get; set; } = null!;

    [Column("nombre_metodo")]
    [StringLength(60)]
    public string NombreMetodo { get; set; } = null!;

    [Column("comision_porcentual_fija", TypeName = "decimal(5, 2)")]
    public decimal ComisionPorcentualFija { get; set; }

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

    [InverseProperty("IdMetodoPagoNavigation")]
    public virtual ICollection<Transacciones> TransaccionesLista { get; set; } = new List<Transacciones>();

    [InverseProperty("IdMetodoPagoNavigation")]
    public virtual ICollection<SplitMultipagos> SplitMultipagosLista { get; set; } = new List<SplitMultipagos>();

}
