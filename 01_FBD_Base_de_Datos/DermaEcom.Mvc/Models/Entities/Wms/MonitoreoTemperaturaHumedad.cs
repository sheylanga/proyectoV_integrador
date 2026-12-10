using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("monitoreo_temperatura_humedad", Schema = "wms")]
public partial class MonitoreoTemperaturaHumedad
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_zona_almacen")]
    public long IdZonaAlmacen { get; set; }

    [Column("codigo_sensor_iot")]
    [StringLength(30)]
    public string CodigoSensorIot { get; set; } = null!;

    [Column("temperatura_registrada_celsius", TypeName = "decimal(4, 1)")]
    public decimal TemperaturaRegistradaCelsius { get; set; }

    [Column("humedad_relativa_porcentaje", TypeName = "decimal(4, 1)")]
    public decimal HumedadRelativaPorcentaje { get; set; }

    [Column("alerta_fuera_de_rango")]
    public bool AlertaFueraDeRango { get; set; }

    [Column("fecha_hora_lectura", TypeName = "datetime2(3)")]
    public DateTime FechaHoraLectura { get; set; }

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

    [ForeignKey("IdZonaAlmacen")]
    [InverseProperty("MonitoreoTemperaturaHumedadLista")]
    public virtual ZonasAlmacen IdZonaAlmacenNavigation { get; set; } = null!;

}
