using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("estados_orden", Schema = "ventas")]
public partial class EstadosOrden
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_estado")]
    [StringLength(30)]
    public string CodigoEstado { get; set; } = null!;

    [Column("nombre_estado")]
    [StringLength(60)]
    public string NombreEstado { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(255)]
    public string Descripcion { get; set; } = null!;

    [Column("es_terminal")]
    public bool EsTerminal { get; set; }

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

    [InverseProperty("IdEstadoOrdenNavigation")]
    public virtual ICollection<Ordenes> OrdenesLista { get; set; } = new List<Ordenes>();

    [InverseProperty("IdEstadoOrdenNavigation")]
    public virtual ICollection<OrdenesHistorialEstados> OrdenesHistorialEstadosLista { get; set; } = new List<OrdenesHistorialEstados>();

}
