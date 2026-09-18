using AgileStudioServer.Core.Hydrator;
using AgileStudioServer.Core.Pagination;
using AgileStudioServer.Core.Repositories;
using AgileStudioServer.Core.Services;
using AgileStudioServer.Data;
using AgileStudioServer.Features.Resources.Resource;
using AgileStudioServer.Features.Resources.Resource.Exceptions;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AgileStudioServer.Features.Projects.Sprints
{
    public class SprintRepository : EntityRepository<DBContext, SprintModel, Sprint, int>
    {
        private readonly ServiceContext _ServiceContext;

        public SprintRepository(
            DBContext dbContext,
            Hydrator hydrator,
            ServiceContext serviceContext) : base(dbContext, hydrator)
        {
            _ServiceContext = serviceContext;
        }

        public override int GetIdentifier(SprintModel model)
        {
            return model.ID;
        }

        public override PaginationResults<SprintModel> GetSubCollection(string parentType, object[] parentID)
        {
            switch (parentType)
            {
                case ResourceTypes.ProjectsProject:
                    if (parentID.Length != 1 || !(parentID[0] is int projectID))
                    {
                        throw new InvalidParentResourceIdentifierException(parentType, parentID);
                    }
                    return GetByProjectId(projectID);

                default:
                    throw new UnsupportedResourceTypeException(parentType);
            }
        }

        public virtual PaginationResults<SprintModel> GetByProjectId(int projectId)
        {
            var query =
                (from project in _DBContext.Project
                 join sprint in _DBContext.Sprint on project.ID equals sprint.ProjectID
                 where project.ID == projectId
                 select sprint)
                .Distinct();

            query = ApplySearchToQuery(query);

            int total = query.Count();

            query = ApplySortToQuery(query);

            return GetPaginationResultsFromQuery(query, total);
        }

        public int GetNextSprintNumber()
        {
            return GetLastSprintNumber() + 1;
        }

        protected override DbSet<Sprint> GetDbSet()
        {
            return _DBContext.Sprint;
        }

        private int GetLastSprintNumber()
        {
            var lastSprint = _DBContext.Sprint
                .OrderByDescending(sprint => sprint.SprintNumber)
                .FirstOrDefault();

            return lastSprint?.SprintNumber ?? 0;
        }

        private IQueryable<Sprint> ApplySearchToQuery(IQueryable<Sprint> query)
        {
            if (!string.IsNullOrWhiteSpace(_ServiceContext.SearchQuery))
            {
                string searchLower = _ServiceContext.SearchQuery.ToLower();
                query = query.Where(sprint => sprint.SprintNumber.ToString().Equals(searchLower));
            }

            return query;
        }

        private IOrderedQueryable<Sprint> ApplySortToQuery(IQueryable<Sprint> query)
        {
            IOrderedQueryable<Sprint>? result = null;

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

                    Expression<Func<Sprint, dynamic>> sortKeySelector = item =>
                        ((DateTimeOffset)item.CreatedOn).ToUnixTimeSeconds().ToString();
                    switch (sortField)
                    {
                        case "number":
                            sortKeySelector = item => item.SprintNumber;
                            break;
                        case "id":
                            sortKeySelector = item => item.ID.ToString();
                            break;
                        default:
                            sortedFieldsCount--;
                            break;
                    }

                    if (result == null)
                    {
                        result = descending ?
                            query.OrderByDescending(sortKeySelector) :
                            query.OrderBy(sortKeySelector);
                    }
                    else
                    {
                        result = descending ?
                            result.ThenByDescending(sortKeySelector) :
                            result.ThenBy(sortKeySelector);
                    }
                }
            }

            if (result == null)
            {
                Expression<Func<Sprint, string>> sortKeySelector = item => item.ID.ToString();
                result = query.OrderByDescending(sortKeySelector);
            }

            return result;
        }

        private PaginationResults<SprintModel> GetPaginationResultsFromQuery(IQueryable<Sprint> query, int total)
        {
            int page = _ServiceContext.Page;
            int pageSize = _ServiceContext.ItemsPerPage;
            query = query.Skip((page - 1) * pageSize).Take(pageSize);

            List<Sprint> entities = query.ToList();
            List<SprintModel> models = HydrateModels(entities);
            return new PaginationResults<SprintModel>(models, total, page, pageSize);
        }
    }
}
