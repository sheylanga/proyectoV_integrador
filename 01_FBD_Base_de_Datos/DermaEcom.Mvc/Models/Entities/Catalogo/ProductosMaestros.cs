using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("productos_maestros", Schema = "catalogo")]
public partial class ProductosMaestros
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_marca")]
    public long IdMarca { get; set; }

    [Column("ID_subcategoria")]
    public long IdSubcategoria { get; set; }

    [Column("ID_laboratorio")]
    public long IdLaboratorio { get; set; }

    [Column("ID_tipo_aplicacion")]
    public long IdTipoAplicacion { get; set; }

    [Column("ID_certificacion_sanitaria")]
    public long? IdCertificacionSanitaria { get; set; }

    [Column("codigo_producto")]
    [StringLength(40)]
    public string CodigoProducto { get; set; } = null!;

    [Column("nombre_comercial")]
    [StringLength(150)]
    public string NombreComercial { get; set; } = null!;

    [Column("descripcion_corta")]
    [StringLength(300)]
    public string DescripcionCorta { get; set; } = null!;

    [Column("descripcion_detallada")]
    public string DescripcionDetallada { get; set; } = null!;

    [Column("modo_empleo")]
    [StringLength(1000)]
    public string ModoEmpleo { get; set; } = null!;

    [Column("requiere_prescripcion_medica")]
    public bool RequierePrescripcionMedica { get; set; }

    [Column("factor_proteccion_solar_fps")]
    public int? FactorProteccionSolarFps { get; set; }

    [Column("es_sensible_temperatura")]
    public bool EsSensibleTemperatura { get; set; }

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

    [ForeignKey("IdMarca")]
    [InverseProperty("ProductosMaestrosLista")]
    public virtual Marcas IdMarcaNavigation { get; set; } = null!;

    [ForeignKey("IdSubcategoria")]
    [InverseProperty("ProductosMaestrosLista")]
    public virtual Subcategorias IdSubcategoriaNavigation { get; set; } = null!;

    [ForeignKey("IdLaboratorio")]
    [InverseProperty("ProductosMaestrosLista")]
    public virtual LaboratoriosFabricantes IdLaboratorioNavigation { get; set; } = null!;

    [ForeignKey("IdTipoAplicacion")]
    [InverseProperty("ProductosMaestrosLista")]
    public virtual TiposAplicacion IdTipoAplicacionNavigation { get; set; } = null!;

    [ForeignKey("IdCertificacionSanitaria")]
    [InverseProperty("ProductosMaestrosLista")]
    public virtual CertificacionesSanitarias? IdCertificacionSanitariaNavigation { get; set; }

    [InverseProperty("IdProductoNavigation")]
    public virtual ICollection<VariantesSku> VariantesSkuLista { get; set; } = new List<VariantesSku>();

    [InverseProperty("IdProductoNavigation")]
    public virtual ICollection<FormulaIngredientes> FormulaIngredientesLista { get; set; } = new List<FormulaIngredientes>();

    [InverseProperty("IdProductoNavigation")]
    public virtual ICollection<RegistrosSanitariosCofepris> RegistrosSanitariosCofeprisLista { get; set; } = new List<RegistrosSanitariosCofepris>();

    [InverseProperty("IdProductoNavigation")]
    public virtual ICollection<AdvertenciasContraindicaciones> AdvertenciasContraindicacionesLista { get; set; } = new List<AdvertenciasContraindicaciones>();

    [InverseProperty("IdProductoOrigenNavigation")]
    public virtual ICollection<ProductosRelacionados> ProductosRelacionadosProductoOrigen { get; set; } = new List<ProductosRelacionados>();

    [InverseProperty("IdProductoDestinoNavigation")]
    public virtual ICollection<ProductosRelacionados> ProductosRelacionadosProductoDestino { get; set; } = new List<ProductosRelacionados>();

    [InverseProperty("IdProductoNavigation")]
    public virtual ICollection<ReportesFarmacovigilancia> ReportesFarmacovigilanciaLista { get; set; } = new List<ReportesFarmacovigilancia>();

}
