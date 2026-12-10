using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("roles", Schema = "seguridad")]
public partial class Roles
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_rol")]
    [StringLength(30)]
    public string CodigoRol { get; set; } = null!;

    [Column("nombre_rol")]
    [StringLength(80)]
    public string NombreRol { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(255)]
    public string Descripcion { get; set; } = null!;

    [Column("nivel_jerarquico")]
    public int NivelJerarquico { get; set; }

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

    [InverseProperty("IdRolNavigation")]
    public virtual ICollection<RolesPermisos> RolesPermisosLista { get; set; } = new List<RolesPermisos>();

    [InverseProperty("IdRolNavigation")]
    public virtual ICollection<UsuariosRoles> UsuariosRolesLista { get; set; } = new List<UsuariosRoles>();

}
