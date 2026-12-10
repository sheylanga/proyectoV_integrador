using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("motivos_devolucion_rma", Schema = "postventa")]
public partial class MotivosDevolucionRma
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_motivo")]
    [StringLength(20)]
    public string CodigoMotivo { get; set; } = null!;

    [Column("descripcion_motivo")]
    [StringLength(150)]
    public string DescripcionMotivo { get; set; } = null!;

    [Column("requiere_dictamen_medico")]
    public bool RequiereDictamenMedico { get; set; }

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

    [InverseProperty("IdMotivoRmaNavigation")]
    public virtual ICollection<SolicitudesRma> SolicitudesRmaLista { get; set; } = new List<SolicitudesRma>();

}
