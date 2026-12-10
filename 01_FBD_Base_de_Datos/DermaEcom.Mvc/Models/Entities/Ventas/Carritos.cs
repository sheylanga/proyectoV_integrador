using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("carritos", Schema = "ventas")]
public partial class Carritos
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_cliente")]
    public long IdCliente { get; set; }

    [Column("token_sesion_carrito")]
    [StringLength(128)]
    public string TokenSesionCarrito { get; set; } = null!;

    [Column("fecha_ultima_actividad", TypeName = "datetime2(3)")]
    public DateTime FechaUltimaActividad { get; set; }

    [Column("convertido_a_orden")]
    public bool ConvertidoAOrden { get; set; }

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
    [InverseProperty("CarritosLista")]
    public virtual Clientes IdClienteNavigation { get; set; } = null!;

    [InverseProperty("IdCarritoNavigation")]
    public virtual ICollection<ItemsCarrito> ItemsCarritoLista { get; set; } = new List<ItemsCarrito>();

    [InverseProperty("IdCarritoNavigation")]
    public virtual ICollection<CarritosAbandonadosSeguimiento> CarritosAbandonadosSeguimientoLista { get; set; } = new List<CarritosAbandonadosSeguimiento>();

    [InverseProperty("IdCarritoNavigation")]
    public virtual ICollection<ReservasTemporalesStock> ReservasTemporalesStockLista { get; set; } = new List<ReservasTemporalesStock>();

}
