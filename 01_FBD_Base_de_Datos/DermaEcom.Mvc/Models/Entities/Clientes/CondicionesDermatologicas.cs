using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("condiciones_dermatologicas", Schema = "clientes")]
public partial class CondicionesDermatologicas
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_condicion")]
    [StringLength(30)]
    public string CodigoCondicion { get; set; } = null!;

    [Column("nombre_condicion")]
    [StringLength(80)]
    public string NombreCondicion { get; set; } = null!;

    [Column("descripcion_patologica")]
    [StringLength(255)]
    public string DescripcionPatologica { get; set; } = null!;

    [Column("nivel_severidad_tipica")]
    [StringLength(20)]
    public string NivelSeveridadTipica { get; set; } = null!;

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

    [InverseProperty("IdCondicionDermatologicaNavigation")]
    public virtual ICollection<ClienteCondiciones> ClienteCondicionesLista { get; set; } = new List<ClienteCondiciones>();

}
