using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("roles_permisos", Schema = "seguridad")]
public partial class RolesPermisos
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_rol")]
    public long IdRol { get; set; }

    [Column("ID_permiso")]
    public long IdPermiso { get; set; }

    [Column("permitir")]
    public bool Permitir { get; set; }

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

    [ForeignKey("IdRol")]
    [InverseProperty("RolesPermisosLista")]
    public virtual Roles IdRolNavigation { get; set; } = null!;

    [ForeignKey("IdPermiso")]
    [InverseProperty("RolesPermisosLista")]
    public virtual Permisos IdPermisoNavigation { get; set; } = null!;

}
