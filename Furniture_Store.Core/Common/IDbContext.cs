using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace Furniture_Store.Core.Common
{
    public interface IDbContext
    {
        public DbConnection Connection { get; }
    }
}
