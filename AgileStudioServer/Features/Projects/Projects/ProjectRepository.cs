using AgileStudioServer.Core.Hydrator;
using AgileStudioServer.Core.Pagination;
using AgileStudioServer.Core.Repositories;
using AgileStudioServer.Core.Services;
using AgileStudioServer.Data;
using AgileStudioServer.Features.Auth.Permissions;
using AgileStudioServer.Features.Auth.RoleGrants;
using AgileStudioServer.Features.Auth.Scopes;
using AgileStudioServer.Features.Resources.Resource;
using AgileStudioServer.Features.Resources.Resource.Exceptions;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AgileStudioServer.Features.Projects.Projects
{
    public class ProjectRepository : EntityRepository<DBContext, ProjectModel, Project, int>
    {
        private readonly ServiceContext _ServiceContext;

        public ProjectRepository(DBContext dbContext, Hydrator hydrator, ServiceContext serviceContext) : base(dbContext, hydrator)
        {
            _ServiceContext = serviceContext;
        }

        public override int GetIdentifier(ProjectModel model)
        {
            return model.ID;
        }

        public override PaginationResults<ProjectModel> GetCollection()
        {
            return GetProjectsForCurrentUser();
        }

        public override PaginationResults<ProjectModel> GetSubCollection(string parentType, object[] parentID)
        {
            switch (parentType)
            {
                case ResourceTypes.AccountsAccount:
                    if (parentID.Length != 1 || !(parentID[0] is int accountID))
                    {
                        throw new InvalidParentResourceIdentifierException(parentType, parentID);
                    }
                    return GetByAccountID(accountID);

                default:
                    throw new UnsupportedResourceTypeException(parentType);
            }
        }

        public virtual PaginationResults<ProjectModel> GetAll()
        {
            IQueryable<Project> query = _DBContext.Project;

            query = ApplySearchToQuery(query);

            // todo apply filters to query

            int total = query.Count();

            query = ApplySortToQuery(query);

            return GetPaginationResultsFromQuery(query, total);
        }

        public PaginationResults<ProjectModel> GetByAccountID(int accountId)
        {
            IQueryable<Project> query = _DBContext.Project.Where(p => p.AccountID == accountId);

            query = ApplySearchToQuery(query);

            // todo apply filters to query

            int total = query.Count();

            query = ApplySortToQuery(query);

            return GetPaginationResultsFromQuery(query, total);
        }

        /// <summary>
        /// Get projects readable by the current user.
        /// </summary>
        public virtual PaginationResults<ProjectModel> GetProjectsForCurrentUser()
        {
            var currentUserId = _ServiceContext.GetCurrentUserIdStrict();

            var query =
                (from project in _DBContext.Project
                 join grant in _DBContext.RoleGrant on project.ID.ToString() equals grant.ScopeID
                 join rolePerm in _DBContext.RolePermission on grant.RoleKey equals rolePerm.RoleKey
                 where grant.SubjectType == RoleSubjectTypes.USER
                     && grant.SubjectID == currentUserId.ToString()
                     && grant.Scope == Scopes.PROJECT
                     && rolePerm.PermissionKey == PermissionKeys.READ
                 select project)
                .Distinct();

            query = ApplySearchToQuery(query);

            // todo apply filters to query

            int total = query.Count();

            query = ApplySortToQuery(query);

            return GetPaginationResultsFromQuery(query, total);
        }

        protected override DbSet<Project> GetDbSet()
        {
            return _DBContext.Project;
        }

        private IQueryable<Project> ApplySearchToQuery(IQueryable<Project> query)
        {
            if (!string.IsNullOrWhiteSpace(_ServiceContext.SearchQuery)){
                string searchLower = _ServiceContext.SearchQuery.ToLower();
                query = query.Where(p => p.Title.ToLower().Contains(searchLower));
            }

            return query;
        }

        private IOrderedQueryable<Project> ApplySortToQuery(IQueryable<Project> query)
        {
            IOrderedQueryable<Project>? result = null;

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

                    Expression<Func<Project, string>> sortKeySelector = p => ((DateTimeOffset)p.CreatedOn).ToUnixTimeSeconds().ToString();
                    switch (sortField)
                    {
                        case "title":
                            sortKeySelector = p => p.Title;
                            break;
                        case "id":
                            sortKeySelector = p => p.ID.ToString();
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
                Expression<Func<Project, string>> sortKeySelector = p => p.ID.ToString();
                result = query.OrderByDescending(sortKeySelector);
            }

            return result;
        }

        private PaginationResults<ProjectModel> GetPaginationResultsFromQuery(IQueryable<Project> query, int total)
        {
            int page = _ServiceContext.Page;
            int pageSize = _ServiceContext.ItemsPerPage;
            query = query.Skip((page - 1) * pageSize).Take(pageSize);

            List<Project> entities = query.ToList();
            List<ProjectModel> models = HydrateModels(entities);
            return new PaginationResults<ProjectModel>(models, total, page, pageSize);
        }
    }
}
