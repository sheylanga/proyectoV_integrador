using DermaEcom.Mvc.Controllers.Base;
using DermaEcom.Mvc.Data;
using DermaEcom.Mvc.Models.Entities;
using DermaEcom.Mvc.Services;

namespace DermaEcom.Mvc.Controllers.Entities;

public sealed class PermisosController(DermaEcomDbContext db, AuditService audit)
    : EntityCrudControllerBase<Permisos>(db, audit);
