using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("zonas_almacen", Schema = "wms")]
public partial class ZonasAlmacen
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_almacen")]
    public long IdAlmacen { get; set; }

    [Column("codigo_zona")]
    [StringLength(20)]
    public string CodigoZona { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(150)]
    public string Descripcion { get; set; } = null!;

    [Column("temperatura_min_celsius", TypeName = "decimal(4, 1)")]
    public decimal TemperaturaMinCelsius { get; set; }

    [Column("temperatura_max_celsius", TypeName = "decimal(4, 1)")]
    public decimal TemperaturaMaxCelsius { get; set; }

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

    [ForeignKey("IdAlmacen")]
    [InverseProperty("ZonasAlmacenLista")]
    public virtual AlmacenesCedis IdAlmacenNavigation { get; set; } = null!;

    [InverseProperty("IdZonaAlmacenNavigation")]
    public virtual ICollection<PasillosUbicaciones> PasillosUbicacionesLista { get; set; } = new List<PasillosUbicaciones>();

    [InverseProperty("IdZonaAlmacenNavigation")]
    public virtual ICollection<MonitoreoTemperaturaHumedad> MonitoreoTemperaturaHumedadLista { get; set; } = new List<MonitoreoTemperaturaHumedad>();

}
