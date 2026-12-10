using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("proveedores", Schema = "compras")]
public partial class Proveedores
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_proveedor")]
    [StringLength(30)]
    public string CodigoProveedor { get; set; } = null!;

    [Column("razon_social")]
    [StringLength(150)]
    public string RazonSocial { get; set; } = null!;

    [Column("nombre_comercial")]
    [StringLength(120)]
    public string NombreComercial { get; set; } = null!;

    [Column("rfc_proveedor")]
    [StringLength(13)]
    [Unicode(false)]
    public string RfcProveedor { get; set; } = null!;

    [Column("pais_origen")]
    [StringLength(60)]
    public string PaisOrigen { get; set; } = null!;

    [Column("dias_credito_pago")]
    public int DiasCreditoPago { get; set; }

    [Column("calificacion_calidad_sanitaria", TypeName = "decimal(3, 2)")]
    public decimal CalificacionCalidadSanitaria { get; set; }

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

    [InverseProperty("IdProveedorNavigation")]
    public virtual ICollection<ContactosProveedor> ContactosProveedorLista { get; set; } = new List<ContactosProveedor>();

    [InverseProperty("IdProveedorNavigation")]
    public virtual ICollection<ProveedorSlas> ProveedorSlasLista { get; set; } = new List<ProveedorSlas>();

    [InverseProperty("IdProveedorNavigation")]
    public virtual ICollection<ProveedorProductos> ProveedorProductosLista { get; set; } = new List<ProveedorProductos>();

    [InverseProperty("IdProveedorNavigation")]
    public virtual ICollection<OrdenesCompra> OrdenesCompraLista { get; set; } = new List<OrdenesCompra>();

}
