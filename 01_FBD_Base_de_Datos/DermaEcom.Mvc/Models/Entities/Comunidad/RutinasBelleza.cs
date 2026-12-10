using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("rutinas_belleza", Schema = "comunidad")]
public partial class RutinasBelleza
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_cliente")]
    public long IdCliente { get; set; }

    [Column("nombre_rutina")]
    [StringLength(100)]
    public string NombreRutina { get; set; } = null!;

    [Column("momento_dia")]
    [StringLength(20)]
    public string MomentoDia { get; set; } = null!;

    [Column("es_publica")]
    public bool EsPublica { get; set; }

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
    [InverseProperty("RutinasBellezaLista")]
    public virtual Clientes IdClienteNavigation { get; set; } = null!;

    [InverseProperty("IdRutinaNavigation")]
    public virtual ICollection<RutinasPasos> RutinasPasosLista { get; set; } = new List<RutinasPasos>();

}
