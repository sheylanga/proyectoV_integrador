using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("usuarios_roles", Schema = "seguridad")]
public partial class UsuariosRoles
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_usuario")]
    public long IdUsuario { get; set; }

    [Column("ID_rol")]
    public long IdRol { get; set; }

    [Column("fecha_asignacion", TypeName = "datetime2(3)")]
    public DateTime FechaAsignacion { get; set; }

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

    [ForeignKey("IdUsuario")]
    [InverseProperty("UsuariosRolesLista")]
    public virtual Usuarios IdUsuarioNavigation { get; set; } = null!;

    [ForeignKey("IdRol")]
    [InverseProperty("UsuariosRolesLista")]
    public virtual Roles IdRolNavigation { get; set; } = null!;

}
