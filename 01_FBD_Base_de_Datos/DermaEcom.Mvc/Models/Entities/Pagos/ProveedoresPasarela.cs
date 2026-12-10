using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("proveedores_pasarela", Schema = "pagos")]
public partial class ProveedoresPasarela
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_pasarela")]
    [StringLength(20)]
    public string CodigoPasarela { get; set; } = null!;

    [Column("nombre_comercial")]
    [StringLength(60)]
    public string NombreComercial { get; set; } = null!;

    [Column("url_webhook")]
    [StringLength(250)]
    public string UrlWebhook { get; set; } = null!;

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

    [InverseProperty("IdProveedorPasarelaNavigation")]
    public virtual ICollection<Transacciones> TransaccionesLista { get; set; } = new List<Transacciones>();

}
