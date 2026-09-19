using AgileStudioServer.Core.Hydrator;
using AgileStudioServer.Core.Pagination;
using AgileStudioServer.Core.Repositories;
using AgileStudioServer.Core.Services;
using AgileStudioServer.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AgileStudioServer.Features.Accounts.AccountTypes
{
    public class AccountTypeRepository : EntityRepository<DBContext, AccountTypeModel, AccountType, int>
    {
        private readonly ServiceContext _ServiceContext;

        public AccountTypeRepository(
            DBContext dbContext,
            Hydrator hydrator,
            ServiceContext serviceContext) : base(dbContext, hydrator)
        {
            this._ServiceContext = serviceContext;
        }

        public override int GetIdentifier(AccountTypeModel model)
        {
            return model.ID;
        }

        public override PaginationResults<AccountTypeModel> GetCollection()
        {
            return GetAll();
        }

        protected override DbSet<AccountType> GetDbSet()
        {
            return _DBContext.AccountType;
        }

        public virtual PaginationResults<AccountTypeModel> GetAll()
        {
            var query =
                (from accountType in _DBContext.AccountType
                 select accountType);

            query = ApplySearchToQuery(query);

            int total = query.Count();

            query = ApplySortToQuery(query);

            return GetPaginationResultsFromQuery(query, total);
        }

        private IQueryable<AccountType> ApplySearchToQuery(IQueryable<AccountType> query)
        {
            if (!string.IsNullOrWhiteSpace(_ServiceContext.SearchQuery))
            {
                string searchLower = _ServiceContext.SearchQuery.ToLower();
                query = query.Where(a =>
                    a.ID.ToString().Equals(searchLower) ||
                    a.Title.ToString().Equals(searchLower));
            }

            return query;
        }

        private IOrderedQueryable<AccountType> ApplySortToQuery(IQueryable<AccountType> query)
        {
            IOrderedQueryable<AccountType>? result = null;

            int sortedFieldsCount = 0;
            if (!string.IsNullOrWhiteSpace(_ServiceContext.Sort))
            {
                string[] sorts = _ServiceContext.Sort.Split(',', StringSplitOptions.RemoveEmptyEntries);
                foreach (string sort in sorts)
                {
                    sortedFieldsCount++;

                    string[] sortParts = sort.Split(':', StringSplitOptions.RemoveEmptyEntries);
                    string sortField = sortParts[0];
                    bool descending = sortParts.Length > 1 && sortParts[1].Equals("desc", StringComparison.OrdinalIgnoreCase);

                    Expression<Func<AccountType, string>> sortKeySelector = a => ((DateTimeOffset)a.CreatedOn).ToUnixTimeSeconds().ToString();
                    switch (sortField)
                    {
                        case "title":
                            sortKeySelector = a => a.Title;
                            break;
                        case "id":
                            sortKeySelector = a => a.ID.ToString();
                            break;
                        case "createdOn":
                            sortKeySelector = a => ((DateTimeOffset)a.CreatedOn).ToUnixTimeSeconds().ToString();
                            break;
                        default:
                            sortedFieldsCount--;
                            break;
                    }

                    result = descending ?
                        query.OrderByDescending(sortKeySelector) :
                        query.OrderBy(sortKeySelector);
                }
            }

            if (result == null)
            {
                Expression<Func<AccountType, string>> sortKeySelector = a => a.ID.ToString();
                result = query.OrderByDescending(sortKeySelector);
            }

            return result;
        }

        private PaginationResults<AccountTypeModel> GetPaginationResultsFromQuery(IQueryable<AccountType> query, int total)
        {
            int page = _ServiceContext.Page;
            int pageSize = _ServiceContext.ItemsPerPage;
            query = query.Skip((page - 1) * pageSize).Take(pageSize);

            List<AccountType> entities = query.ToList();
            List<AccountTypeModel> models = HydrateModels(entities);
            return new PaginationResults<AccountTypeModel>(models, total, page, pageSize);
        }
    }
}