using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("permisos", Schema = "seguridad")]
public partial class Permisos
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("clave_permiso")]
    [StringLength(60)]
    public string ClavePermiso { get; set; } = null!;

    [Column("modulo_sistema")]
    [StringLength(50)]
    public string ModuloSistema { get; set; } = null!;

    [Column("accion")]
    [StringLength(30)]
    public string Accion { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(255)]
    public string Descripcion { get; set; } = null!;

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

    [InverseProperty("IdPermisoNavigation")]
    public virtual ICollection<RolesPermisos> RolesPermisosLista { get; set; } = new List<RolesPermisos>();

}
