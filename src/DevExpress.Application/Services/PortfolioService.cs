using DevExpress.Application.Dto;
using DevExpress.Application.Interfaces;
using DevExpress.Domain.Entities;
using DevExpress.Domain.Enums;
using System.Globalization;

namespace DevExpress.Application.Services;

public sealed class PortfolioService(
    ICustomerRepository customerRepository,
    IProjectRepository projectRepository,
    IWorkItemRepository workItemRepository)
{
    private readonly ICustomerRepository _customerRepository = customerRepository;
    private readonly IProjectRepository _projectRepository = projectRepository;
    private readonly IWorkItemRepository _workItemRepository = workItemRepository;
    private const string DateFormat = "yyyy-MM-dd";

    public async Task<IReadOnlyList<ProjectDto>> GetProjectsAsync(CancellationToken cancellationToken)
    {
        var customers = await _customerRepository.GetCustomersAsync(cancellationToken);
        var projects = await _projectRepository.GetProjectsAsync(cancellationToken);

        return projects
            .Select(project => MapProject(project, customers))
            .OrderBy(project => project.TargetDate)
            .ToList();
    }

    public async Task<ProjectDto?> GetProjectAsync(Guid id, CancellationToken cancellationToken)
    {
        var project = await _projectRepository.GetByIdAsync(id, cancellationToken);
        if (project is null)
        {
            return null;
        }

        var customers = await _customerRepository.GetCustomersAsync(cancellationToken);
        return MapProject(project, customers);
    }

    public async Task<ServiceResult<ProjectDto>> CreateProjectAsync(
        CreateProjectRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryParseProjectStatus(request.Status, out var status))
        {
            return ServiceResult<ProjectDto>.ValidationFailed("Project status is invalid.");
        }

        if (!TryParseDate(request.StartDate, out var startDate)
            || !TryParseDate(request.TargetDate, out var targetDate))
        {
            return ServiceResult<ProjectDto>.ValidationFailed("Project dates must use yyyy-MM-dd format.");
        }

        var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken);
        if (customer is null)
        {
            return ServiceResult<ProjectDto>.ValidationFailed("Customer does not exist.");
        }

        var project = new Project(
            Guid.NewGuid(),
            request.Name,
            request.CustomerId,
            status,
            startDate,
            targetDate,
            request.Budget,
            request.Spent,
            request.Progress,
            request.ExecutiveSponsor);

        var savedProject = await _projectRepository.CreateAsync(project, cancellationToken);
        var projectDto = MapProject(savedProject, new[] { customer });
        return ServiceResult<ProjectDto>.Success(projectDto);
    }

    public async Task<ServiceResult<ProjectDto>> UpdateProjectAsync(
        Guid id,
        UpdateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var existingProject = await _projectRepository.GetByIdAsync(id, cancellationToken);
        if (existingProject is null)
        {
            return ServiceResult<ProjectDto>.NotFound("Project not found.");
        }

        if (!TryParseProjectStatus(request.Status, out var status))
        {
            return ServiceResult<ProjectDto>.ValidationFailed("Project status is invalid.");
        }

        if (!TryParseDate(request.StartDate, out var startDate)
            || !TryParseDate(request.TargetDate, out var targetDate))
        {
            return ServiceResult<ProjectDto>.ValidationFailed("Project dates must use yyyy-MM-dd format.");
        }

        var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken);
        if (customer is null)
        {
            return ServiceResult<ProjectDto>.ValidationFailed("Customer does not exist.");
        }

        var updatedProject = new Project(
            existingProject.Id,
            request.Name,
            request.CustomerId,
            status,
            startDate,
            targetDate,
            request.Budget,
            request.Spent,
            request.Progress,
            request.ExecutiveSponsor);

        var updated = await _projectRepository.UpdateAsync(updatedProject, cancellationToken);
        if (!updated)
        {
            return ServiceResult<ProjectDto>.NotFound("Project not found.");
        }

        var projectDto = MapProject(updatedProject, new[] { customer });
        return ServiceResult<ProjectDto>.Success(projectDto);
    }

    public async Task<ServiceResult<bool>> DeleteProjectAsync(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _projectRepository.DeleteAsync(id, cancellationToken);
        return deleted
            ? ServiceResult<bool>.Success(true)
            : ServiceResult<bool>.NotFound("Project not found.");
    }

    public async Task<IReadOnlyList<CustomerDto>> GetCustomersAsync(CancellationToken cancellationToken)
    {
        var customers = await _customerRepository.GetCustomersAsync(cancellationToken);
        var projects = await _projectRepository.GetProjectsAsync(cancellationToken);

        return customers
            .Select(customer =>
            {
                var customerProjects = projects
                    .Where(project => project.CustomerId == customer.Id)
                    .ToList();

                var activeProjects = customerProjects.Count(project => project.Status is not ProjectStatus.Completed);
                var activeBudget = customerProjects
                    .Where(project => project.Status is not ProjectStatus.Completed)
                    .Sum(project => project.Budget);

                var customerSince = customerProjects
                    .OrderBy(project => project.StartDate)
                    .Select(project => project.StartDate.ToString(DateFormat, CultureInfo.InvariantCulture))
                    .FirstOrDefault()
                    ?? "N/A";

                return new CustomerDto(
                    customer.Id,
                    customer.Name,
                    customer.Industry,
                    customer.Region,
                    customer.AccountManager,
                    activeProjects,
                    activeBudget,
                    customerSince);
            })
            .OrderBy(customer => customer.Name)
            .ToList();
    }

    public async Task<CustomerDto?> GetCustomerAsync(Guid id, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(id, cancellationToken);
        if (customer is null)
        {
            return null;
        }

        var projects = await _projectRepository.GetProjectsAsync(cancellationToken);
        return MapCustomer(customer, projects);
    }

    public async Task<ServiceResult<CustomerDto>> CreateCustomerAsync(
        CreateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var customer = new Customer(
            Guid.NewGuid(),
            request.Name,
            request.Industry,
            request.Region,
            request.AccountManager);

        var savedCustomer = await _customerRepository.CreateAsync(customer, cancellationToken);
        var customerDto = MapCustomer(savedCustomer, Array.Empty<Project>());
        return ServiceResult<CustomerDto>.Success(customerDto);
    }

    public async Task<ServiceResult<CustomerDto>> UpdateCustomerAsync(
        Guid id,
        UpdateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var existingCustomer = await _customerRepository.GetByIdAsync(id, cancellationToken);
        if (existingCustomer is null)
        {
            return ServiceResult<CustomerDto>.NotFound("Customer not found.");
        }

        var updatedCustomer = new Customer(
            existingCustomer.Id,
            request.Name,
            request.Industry,
            request.Region,
            request.AccountManager);

        var updated = await _customerRepository.UpdateAsync(updatedCustomer, cancellationToken);
        if (!updated)
        {
            return ServiceResult<CustomerDto>.NotFound("Customer not found.");
        }

        var projects = await _projectRepository.GetProjectsAsync(cancellationToken);
        var customerDto = MapCustomer(updatedCustomer, projects);
        return ServiceResult<CustomerDto>.Success(customerDto);
    }

    public async Task<ServiceResult<bool>> DeleteCustomerAsync(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _customerRepository.DeleteAsync(id, cancellationToken);
        return deleted
            ? ServiceResult<bool>.Success(true)
            : ServiceResult<bool>.NotFound("Customer not found.");
    }

    public async Task<IReadOnlyList<WorkItemDto>> GetWorkItemsAsync(CancellationToken cancellationToken)
    {
        var projects = await _projectRepository.GetProjectsAsync(cancellationToken);
        var workItems = await _workItemRepository.GetWorkItemsAsync(cancellationToken);

        return workItems
            .Select(item => MapWorkItem(item, projects))
            .OrderBy(item => item.DueDate)
            .ToList();
    }

    public async Task<WorkItemDto?> GetWorkItemAsync(Guid id, CancellationToken cancellationToken)
    {
        var workItem = await _workItemRepository.GetByIdAsync(id, cancellationToken);
        if (workItem is null)
        {
            return null;
        }

        var projects = await _projectRepository.GetProjectsAsync(cancellationToken);
        return MapWorkItem(workItem, projects);
    }

    public async Task<ServiceResult<WorkItemDto>> CreateWorkItemAsync(
        CreateWorkItemRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryParseWorkItemType(request.Type, out var type))
        {
            return ServiceResult<WorkItemDto>.ValidationFailed("Work item type is invalid.");
        }

        if (!TryParseWorkItemStatus(request.Status, out var status))
        {
            return ServiceResult<WorkItemDto>.ValidationFailed("Work item status is invalid.");
        }

        if (!TryParseDate(request.DueDate, out var dueDate))
        {
            return ServiceResult<WorkItemDto>.ValidationFailed("Work item due date must use yyyy-MM-dd format.");
        }

        var project = await _projectRepository.GetByIdAsync(request.ProjectId, cancellationToken);
        if (project is null)
        {
            return ServiceResult<WorkItemDto>.ValidationFailed("Project does not exist.");
        }

        var workItem = new WorkItem(
            Guid.NewGuid(),
            request.ProjectId,
            request.Title,
            type,
            status,
            request.Assignee,
            dueDate,
            request.Priority,
            request.EstimateHours);

        var savedItem = await _workItemRepository.CreateAsync(workItem, cancellationToken);
        var workItemDto = MapWorkItem(savedItem, new[] { project });
        return ServiceResult<WorkItemDto>.Success(workItemDto);
    }

    public async Task<ServiceResult<WorkItemDto>> UpdateWorkItemAsync(
        Guid id,
        UpdateWorkItemRequest request,
        CancellationToken cancellationToken)
    {
        var existingItem = await _workItemRepository.GetByIdAsync(id, cancellationToken);
        if (existingItem is null)
        {
            return ServiceResult<WorkItemDto>.NotFound("Work item not found.");
        }

        if (!TryParseWorkItemType(request.Type, out var type))
        {
            return ServiceResult<WorkItemDto>.ValidationFailed("Work item type is invalid.");
        }

        if (!TryParseWorkItemStatus(request.Status, out var status))
        {
            return ServiceResult<WorkItemDto>.ValidationFailed("Work item status is invalid.");
        }

        if (!TryParseDate(request.DueDate, out var dueDate))
        {
            return ServiceResult<WorkItemDto>.ValidationFailed("Work item due date must use yyyy-MM-dd format.");
        }

        var project = await _projectRepository.GetByIdAsync(request.ProjectId, cancellationToken);
        if (project is null)
        {
            return ServiceResult<WorkItemDto>.ValidationFailed("Project does not exist.");
        }

        var updatedItem = new WorkItem(
            existingItem.Id,
            request.ProjectId,
            request.Title,
            type,
            status,
            request.Assignee,
            dueDate,
            request.Priority,
            request.EstimateHours);

        var updated = await _workItemRepository.UpdateAsync(updatedItem, cancellationToken);
        if (!updated)
        {
            return ServiceResult<WorkItemDto>.NotFound("Work item not found.");
        }

        var workItemDto = MapWorkItem(updatedItem, new[] { project });
        return ServiceResult<WorkItemDto>.Success(workItemDto);
    }

    public async Task<ServiceResult<bool>> DeleteWorkItemAsync(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _workItemRepository.DeleteAsync(id, cancellationToken);
        return deleted
            ? ServiceResult<bool>.Success(true)
            : ServiceResult<bool>.NotFound("Work item not found.");
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync(CancellationToken cancellationToken)
    {
        var customers = await _customerRepository.GetCustomersAsync(cancellationToken);
        var projects = await _projectRepository.GetProjectsAsync(cancellationToken);
        var workItems = await _workItemRepository.GetWorkItemsAsync(cancellationToken);

        var activeProjects = projects.Count(project => project.Status is not ProjectStatus.Completed);
        var completedProjects = projects.Count(project => project.Status is ProjectStatus.Completed);
        var totalBudget = projects.Sum(project => project.Budget);
        var budgetSpent = projects.Sum(project => project.Spent);
        var openWorkItems = workItems.Count(item => item.Status is not WorkItemStatus.Done);

        var statusBreakdown = projects
            .GroupBy(project => project.Status)
            .Select(group => new StatusBreakdownDto(
                group.Key.ToString(),
                group.Count(),
                group.Sum(project => project.Budget)))
            .OrderByDescending(item => item.Count)
            .ToList();

        var regionSummaries = customers
            .GroupBy(customer => customer.Region)
            .Select(group =>
            {
                var activeBudget = projects
                    .Where(project => customers.Any(customer => customer.Id == project.CustomerId && customer.Region == group.Key))
                    .Sum(project => project.Budget);

                return new RegionSummaryDto(group.Key, group.Count(), activeBudget);
            })
            .OrderByDescending(item => item.ActiveBudget)
            .ToList();

        var deliveryTrend = new List<DeliveryTrendPointDto>
        {
            new("Jan", 8, 7),
            new("Feb", 10, 9),
            new("Mar", 12, 11),
            new("Apr", 14, 13),
            new("May", 16, 15),
            new("Jun", 18, 16)
        };

        var teamUtilization = new List<TeamUtilizationDto>
        {
            new("Data Platform", 84, 100),
            new("UX Studio", 72, 90),
            new("Integration", 91, 100),
            new("Mobile", 68, 85)
        };

        var milestones = projects
            .OrderBy(project => project.TargetDate)
            .Take(6)
            .Select(project => new MilestoneDto(
                project.Name,
                project.StartDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                project.TargetDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                project.ExecutiveSponsor))
            .ToList();

        var alerts = new List<AlertDto>
        {
            new("Security review pending", "High", "Identity upgrade requires a security review sign-off."),
            new("Scope change request", "Medium", "Northwind mobility pilot is requesting 3 new workflows."),
            new("Resource gap", "Low", "Analytics squad needs one additional QA engineer.")
        };

        return new DashboardSummaryDto(
            activeProjects,
            completedProjects,
            totalBudget,
            budgetSpent,
            openWorkItems,
            statusBreakdown,
            regionSummaries,
            deliveryTrend,
            teamUtilization,
            milestones,
            alerts);
    }

    private static ProjectDto MapProject(Project project, IReadOnlyList<Customer> customers)
    {
        var customerName = customers.FirstOrDefault(customer => customer.Id == project.CustomerId)?.Name
            ?? "Unassigned";

        return new ProjectDto(
            project.Id,
            project.Name,
            project.CustomerId,
            customerName,
            project.Status.ToString(),
            project.StartDate.ToString(DateFormat, CultureInfo.InvariantCulture),
            project.TargetDate.ToString(DateFormat, CultureInfo.InvariantCulture),
            project.Budget,
            project.Spent,
            project.Progress,
            project.ExecutiveSponsor);
    }

    private static CustomerDto MapCustomer(Customer customer, IReadOnlyList<Project> projects)
    {
        var customerProjects = projects
            .Where(project => project.CustomerId == customer.Id)
            .ToList();

        var activeProjects = customerProjects.Count(project => project.Status is not ProjectStatus.Completed);
        var activeBudget = customerProjects
            .Where(project => project.Status is not ProjectStatus.Completed)
            .Sum(project => project.Budget);

        var customerSince = customerProjects
            .OrderBy(project => project.StartDate)
            .Select(project => project.StartDate.ToString(DateFormat, CultureInfo.InvariantCulture))
            .FirstOrDefault()
            ?? "N/A";

        return new CustomerDto(
            customer.Id,
            customer.Name,
            customer.Industry,
            customer.Region,
            customer.AccountManager,
            activeProjects,
            activeBudget,
            customerSince);
    }

    private static WorkItemDto MapWorkItem(WorkItem item, IReadOnlyList<Project> projects)
    {
        var projectName = projects.FirstOrDefault(project => project.Id == item.ProjectId)?.Name
            ?? "Unknown";

        return new WorkItemDto(
            item.Id,
            item.ProjectId,
            projectName,
            item.Title,
            item.Type.ToString(),
            item.Status.ToString(),
            item.Assignee,
            item.DueDate.ToString(DateFormat, CultureInfo.InvariantCulture),
            item.Priority,
            item.EstimateHours);
    }

    private static bool TryParseDate(string value, out DateOnly parsedDate)
    {
        return DateOnly.TryParseExact(
            value,
            DateFormat,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out parsedDate);
    }

    private static bool TryParseProjectStatus(string value, out ProjectStatus status)
    {
        return Enum.TryParse(value, true, out status);
    }

    private static bool TryParseWorkItemStatus(string value, out WorkItemStatus status)
    {
        return Enum.TryParse(value, true, out status);
    }

    private static bool TryParseWorkItemType(string value, out WorkItemType type)
    {
        return Enum.TryParse(value, true, out type);
    }
}
