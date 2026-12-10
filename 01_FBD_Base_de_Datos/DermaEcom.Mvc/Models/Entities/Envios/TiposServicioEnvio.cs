using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("tipos_servicio_envio", Schema = "envios")]
public partial class TiposServicioEnvio
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_servicio")]
    [StringLength(20)]
    public string CodigoServicio { get; set; } = null!;

    [Column("nombre_servicio")]
    [StringLength(60)]
    public string NombreServicio { get; set; } = null!;

    [Column("tiempo_garantizado_horas")]
    public int TiempoGarantizadoHoras { get; set; }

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

    [InverseProperty("IdServicioEnvioNavigation")]
    public virtual ICollection<TarifasZonasPostales> TarifasZonasPostalesLista { get; set; } = new List<TarifasZonasPostales>();

    [InverseProperty("IdServicioEnvioNavigation")]
    public virtual ICollection<DespachosOrden> DespachosOrdenLista { get; set; } = new List<DespachosOrden>();

}
