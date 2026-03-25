using Domain.Entities;
using Persistence.Base;
using Persistence.Context;

namespace Persistence.Repositories;

public sealed class DefenseRepository (AppDbContext db)
    : RepositoryGeneric<DefenseEntity>(db), Domain.Contracts.Persistence.IDefenseRepository
{
}
