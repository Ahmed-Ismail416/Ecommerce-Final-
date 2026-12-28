using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos
{
    public class StandardResponse<TEntity>
    {
        public StandardResponse(int pageIndex, int pageSize, int count, IReadOnlyList<TEntity> data)
        {
            PageIndex = pageIndex;
            PageSize = pageSize;
            Count = count;
            Data = data;
        }

        public int  PageIndex { get; }
        public int PageSize { get;  }
        public int Count { get; }
        public IReadOnlyList<TEntity> Data { get; set; } = [];

    }
}
