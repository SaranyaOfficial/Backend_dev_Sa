using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.Utilities
{
    public class PagedList<T> : List<T>
    {
        public int TotalCount { get; private set; }
        public int PageNumber { get; private set; }
        public int PageSize { get; private set; }
        public int TotalPages { get; private set; }
        public bool HasPrevious => PageNumber > 1;
        public bool HasNext => PageNumber < TotalPages;

        public PagedList(IEnumerable<T> items, int totalCount, int pageNumber, int pageSize)
        {
            TotalCount = totalCount;
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalPages = (int)Math.Ceiling((double)TotalCount / PageSize);
            AddRange(items);
        }

        public static PagedList<T> ToPagedList(IEnumerable<T> source, int pageNumber, int pageSize)
        {
            var totalCount = source.Count();
            if (pageSize == -1) // if Page size is -1 then return all records
                pageSize = totalCount;
            var items = source.Skip((pageNumber - 1) * pageSize).Take(pageSize);

            return new PagedList<T>(items, totalCount, pageNumber, pageSize);
        }

        public static PagedList<T> ToPagedQueryable(IQueryable<T> source, int pageNumber, int pageSize)
        {
            var totalCount = source.Count();
            if (pageSize == -1) // if Page size is -1 then return all records
                pageSize = totalCount;
            var items = source.Skip((pageNumber - 1) * pageSize).Take(pageSize);

            return new PagedList<T>(items, totalCount, pageNumber, pageSize);
        }
    }
}
