using DermaEcom.Mvc.Controllers.Base;
using DermaEcom.Mvc.Data;
using DermaEcom.Mvc.Models.Entities;
using DermaEcom.Mvc.Services;

namespace DermaEcom.Mvc.Controllers.Entities;

public sealed class TiposDescuentoController(DermaEcomDbContext db, AuditService audit)
    : EntityCrudControllerBase<TiposDescuento>(db, audit);
