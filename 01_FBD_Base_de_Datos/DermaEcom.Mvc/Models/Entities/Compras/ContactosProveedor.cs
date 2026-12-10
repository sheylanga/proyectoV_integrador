using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("contactos_proveedor", Schema = "compras")]
public partial class ContactosProveedor
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_proveedor")]
    public long IdProveedor { get; set; }

    [Column("nombre_contacto")]
    [StringLength(100)]
    public string NombreContacto { get; set; } = null!;

    [Column("puesto_cargo")]
    [StringLength(80)]
    public string PuestoCargo { get; set; } = null!;

    [Column("email_contacto")]
    [StringLength(150)]
    public string EmailContacto { get; set; } = null!;

    [Column("telefono_directo")]
    [StringLength(20)]
    public string TelefonoDirecto { get; set; } = null!;

    [Column("es_contacto_principal")]
    public bool EsContactoPrincipal { get; set; }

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

    [ForeignKey("IdProveedor")]
    [InverseProperty("ContactosProveedorLista")]
    public virtual Proveedores IdProveedorNavigation { get; set; } = null!;

}
