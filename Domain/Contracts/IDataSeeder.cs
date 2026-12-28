using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Contracts
{
    public interface IDataSeeder
    {
        Task DataSeedingAsync(CancellationToken ct = default);
    }
}
