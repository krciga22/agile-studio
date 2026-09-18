using AgileStudioServer.Core.Hydrator;
using AgileStudioServer.Core.Pagination;
using AgileStudioServer.Core.Repositories;
using AgileStudioServer.Core.Services;
using AgileStudioServer.Data;
using AgileStudioServer.Features.Resources.Resource;
using AgileStudioServer.Features.Resources.Resource.Exceptions;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AgileStudioServer.Features.Accounts.WorkflowStates
{
    public class WorkflowStateRepository : EntityRepository<DBContext, WorkflowStateModel, WorkflowState, int>
    {
        private readonly ServiceContext _ServiceContext;

        public WorkflowStateRepository(DBContext dbContext, Hydrator hydrator, ServiceContext serviceContext) : base(dbContext, hydrator)
        {
            _ServiceContext = serviceContext;
        }

        public override int GetIdentifier(WorkflowStateModel model)
        {
            return model.ID;
        }

        public override PaginationResults<WorkflowStateModel> GetSubCollection(string parentType, object[] parentID)
        {
            switch (parentType)
            {
                case ResourceTypes.AccountsWorkflow:
                    if (parentID.Length != 1 || !(parentID[0] is int workflowID))
                    {
                        throw new InvalidParentResourceIdentifierException(parentType, parentID);
                    }
                    return GetByWorkflowId(workflowID);

                default:
                    throw new UnsupportedResourceTypeException(parentType);
            }
        }

        public virtual PaginationResults<WorkflowStateModel> GetByWorkflowId(int workflowId)
        {
            var query =
                (from workflow in _DBContext.Workflow
                 join workflowState in _DBContext.WorkflowState on workflow.ID equals workflowState.WorkflowID
                 where workflow.ID == workflowId
                 select workflowState)
                .Distinct();

            query = ApplySearchToQuery(query);

            int total = query.Count();

            query = ApplySortToQuery(query);

            return GetPaginationResultsFromQuery(query, total);
        }

        protected override DbSet<WorkflowState> GetDbSet()
        {
            return _DBContext.WorkflowState;
        }

        private IQueryable<WorkflowState> ApplySearchToQuery(IQueryable<WorkflowState> query)
        {
            if (!string.IsNullOrWhiteSpace(_ServiceContext.SearchQuery))
            {
                string searchLower = _ServiceContext.SearchQuery.ToLower();
                query = query.Where(workflowState => workflowState.Title.ToLower().Contains(searchLower));
            }

            return query;
        }

        private IOrderedQueryable<WorkflowState> ApplySortToQuery(
            IQueryable<WorkflowState> query)
        {
            IOrderedQueryable<WorkflowState>? result = null;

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

                    Expression<Func<WorkflowState, string>> sortKeySelector = item =>
                        ((DateTimeOffset)item.CreatedOn).ToUnixTimeSeconds().ToString();
                    switch (sortField)
                    {
                        case "title":
                            sortKeySelector = item => item.Title;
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
                Expression<Func<WorkflowState, string>> sortKeySelector = item => item.ID.ToString();
                result = query.OrderByDescending(sortKeySelector);
            }

            return result;
        }

        private PaginationResults<WorkflowStateModel> GetPaginationResultsFromQuery(
            IQueryable<WorkflowState> query, int total)
        {
            int page = _ServiceContext.Page;
            int pageSize = _ServiceContext.ItemsPerPage;
            query = query.Skip((page - 1) * pageSize).Take(pageSize);

            List<WorkflowState> entities = query.ToList();
            List<WorkflowStateModel> models = HydrateModels(entities);
            return new PaginationResults<WorkflowStateModel>(models, total, page, pageSize);
        }
    }
}
