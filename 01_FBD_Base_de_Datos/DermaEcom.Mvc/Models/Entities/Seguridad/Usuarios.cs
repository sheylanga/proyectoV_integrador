using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("usuarios", Schema = "seguridad")]
public partial class Usuarios
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("uuid_usuario")]
    public Guid UuidUsuario { get; set; }

    [Column("email")]
    [StringLength(150)]
    public string Email { get; set; } = null!;

    [Column("password_hash")]
    [StringLength(255)]
    public string PasswordHash { get; set; } = null!;

    [Column("password_salt")]
    [StringLength(128)]
    public string PasswordSalt { get; set; } = null!;

    [Column("telefono_movil")]
    [StringLength(20)]
    public string? TelefonoMovil { get; set; }

    [Column("email_verificado")]
    public bool EmailVerificado { get; set; }

    [Column("cuenta_bloqueada")]
    public bool CuentaBloqueada { get; set; }

    [Column("fecha_bloqueo", TypeName = "datetime2(3)")]
    public DateTime? FechaBloqueo { get; set; }

    [Column("intentos_fallidos_consecutivos")]
    public int IntentosFallidosConsecutivos { get; set; }

    [Column("mfa_habilitado")]
    public bool MfaHabilitado { get; set; }

    [Column("mfa_secreto")]
    [StringLength(128)]
    public string? MfaSecreto { get; set; }

    [Column("ultimo_login_exitoso", TypeName = "datetime2(3)")]
    public DateTime? UltimoLoginExitoso { get; set; }

    [Column("ultimo_cambio_password", TypeName = "datetime2(3)")]
    public DateTime UltimoCambioPassword { get; set; }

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

    [InverseProperty("IdUsuarioNavigation")]
    public virtual ICollection<UsuariosRoles> UsuariosRolesLista { get; set; } = new List<UsuariosRoles>();

    [InverseProperty("IdUsuarioNavigation")]
    public virtual ICollection<SesionesActivas> SesionesActivasLista { get; set; } = new List<SesionesActivas>();

    [InverseProperty("IdUsuarioNavigation")]
    public virtual ICollection<HistorialPasswords> HistorialPasswordsLista { get; set; } = new List<HistorialPasswords>();

    [InverseProperty("IdUsuarioNavigation")]
    public virtual ICollection<IntentosLogin> IntentosLoginLista { get; set; } = new List<IntentosLogin>();

    [InverseProperty("IdUsuarioNavigation")]
    public virtual ICollection<TokensRecuperacion> TokensRecuperacionLista { get; set; } = new List<TokensRecuperacion>();

    [InverseProperty("IdUsuarioNavigation")]
    public virtual ICollection<DispositivosConfianza> DispositivosConfianzaLista { get; set; } = new List<DispositivosConfianza>();

    [InverseProperty("IdUsuarioNavigation")]
    public virtual ICollection<Clientes> ClientesLista { get; set; } = new List<Clientes>();

    [InverseProperty("IdUsuarioNavigation")]
    public virtual ICollection<AfiliadosInfluencers> AfiliadosInfluencersLista { get; set; } = new List<AfiliadosInfluencers>();

    [InverseProperty("IdUsuarioEmisorNavigation")]
    public virtual ICollection<TicketsMensajes> TicketsMensajesLista { get; set; } = new List<TicketsMensajes>();

    [InverseProperty("IdUsuarioNavigation")]
    public virtual ICollection<BitacoraSeguridadGlobal> BitacoraSeguridadGlobalLista { get; set; } = new List<BitacoraSeguridadGlobal>();

    [InverseProperty("CreadoPorNavigation")]
    public virtual ICollection<BitacoraCambiosDatos> BitacoraCambiosDatosLista { get; set; } = new List<BitacoraCambiosDatos>();

    [InverseProperty("CreadoPorNavigation")]
    public virtual ICollection<ParametrosConfiguracion> ParametrosConfiguracionLista { get; set; } = new List<ParametrosConfiguracion>();

    [InverseProperty("IdUsuarioDestinatarioNavigation")]
    public virtual ICollection<NotificacionesPushEmail> NotificacionesPushEmailLista { get; set; } = new List<NotificacionesPushEmail>();

}
