using DevExpress.Domain.Entities;
using DevExpress.Domain.Enums;

namespace DevExpress.Infrastructure.Data;

public sealed class InMemoryDataStore
{
    private readonly object _syncRoot = new();
    private readonly List<Customer> _customers;
    private readonly List<Project> _projects;
    private readonly List<WorkItem> _workItems;

    public InMemoryDataStore()
    {
        _customers = SeedCustomers();
        _projects = SeedProjects(_customers);
        _workItems = SeedWorkItems(_projects);
    }

    public IReadOnlyList<Customer> Customers => _customers;
    public IReadOnlyList<Project> Projects => _projects;
    public IReadOnlyList<WorkItem> WorkItems => _workItems;

    public Customer AddCustomer(Customer customer)
    {
        lock (_syncRoot)
        {
            _customers.Add(customer);
        }

        return customer;
    }

    public bool UpdateCustomer(Customer customer)
    {
        lock (_syncRoot)
        {
            var index = _customers.FindIndex(item => item.Id == customer.Id);
            if (index < 0)
            {
                return false;
            }

            _customers[index] = customer;
            return true;
        }
    }

    public bool DeleteCustomer(Guid id)
    {
        lock (_syncRoot)
        {
            var customerRemoved = _customers.RemoveAll(customer => customer.Id == id) > 0;
            if (!customerRemoved)
            {
                return false;
            }

            var removedProjectIds = _projects
                .Where(project => project.CustomerId == id)
                .Select(project => project.Id)
                .ToHashSet();

            _projects.RemoveAll(project => project.CustomerId == id);
            _workItems.RemoveAll(workItem => removedProjectIds.Contains(workItem.ProjectId));

            return true;
        }
    }

    public Project AddProject(Project project)
    {
        lock (_syncRoot)
        {
            _projects.Add(project);
        }

        return project;
    }

    public bool UpdateProject(Project project)
    {
        lock (_syncRoot)
        {
            var index = _projects.FindIndex(item => item.Id == project.Id);
            if (index < 0)
            {
                return false;
            }

            _projects[index] = project;
            return true;
        }
    }

    public bool DeleteProject(Guid id)
    {
        lock (_syncRoot)
        {
            var projectRemoved = _projects.RemoveAll(project => project.Id == id) > 0;
            if (!projectRemoved)
            {
                return false;
            }

            _workItems.RemoveAll(workItem => workItem.ProjectId == id);
            return true;
        }
    }

    public WorkItem AddWorkItem(WorkItem workItem)
    {
        lock (_syncRoot)
        {
            _workItems.Add(workItem);
        }

        return workItem;
    }

    public bool UpdateWorkItem(WorkItem workItem)
    {
        lock (_syncRoot)
        {
            var index = _workItems.FindIndex(item => item.Id == workItem.Id);
            if (index < 0)
            {
                return false;
            }

            _workItems[index] = workItem;
            return true;
        }
    }

    public bool DeleteWorkItem(Guid id)
    {
        lock (_syncRoot)
        {
            return _workItems.RemoveAll(workItem => workItem.Id == id) > 0;
        }
    }

    private static List<Customer> SeedCustomers()
    {
        return new List<Customer>
        {
            new(Guid.NewGuid(), "Northwind Traders", "Retail", "North America", "Avery Lewis"),
            new(Guid.NewGuid(), "Fabrikam Industries", "Manufacturing", "EMEA", "Jordan Rivera"),
            new(Guid.NewGuid(), "Adventure Works", "Travel", "North America", "Casey Patel"),
            new(Guid.NewGuid(), "Blue Yonder Airlines", "Aviation", "APAC", "Morgan Chen"),
            new(Guid.NewGuid(), "Litware Logistics", "Logistics", "Latin America", "Skyler Nguyen")
        };
    }

    private static List<Project> SeedProjects(IReadOnlyList<Customer> customers)
    {
        return new List<Project>
        {
            new(Guid.NewGuid(), "Unified Commerce Platform", customers[0].Id, ProjectStatus.OnTrack, new DateOnly(2024, 11, 1), new DateOnly(2025, 5, 15), 1200000, 620000, 62, "Sasha Price"),
            new(Guid.NewGuid(), "Factory Digital Twin", customers[1].Id, ProjectStatus.AtRisk, new DateOnly(2024, 9, 15), new DateOnly(2025, 4, 30), 950000, 540000, 48, "Diego Morales"),
            new(Guid.NewGuid(), "Customer Experience Revamp", customers[2].Id, ProjectStatus.OnTrack, new DateOnly(2024, 10, 1), new DateOnly(2025, 3, 31), 780000, 410000, 55, "Priya Nair"),
            new(Guid.NewGuid(), "Flight Ops Control Center", customers[3].Id, ProjectStatus.Delayed, new DateOnly(2024, 8, 1), new DateOnly(2025, 2, 28), 680000, 510000, 41, "Riley Brooks"),
            new(Guid.NewGuid(), "Supply Chain Optimization", customers[4].Id, ProjectStatus.OnTrack, new DateOnly(2024, 12, 1), new DateOnly(2025, 6, 30), 890000, 330000, 36, "Jamie Ortega"),
            new(Guid.NewGuid(), "Loyalty Growth Engine", customers[0].Id, ProjectStatus.Completed, new DateOnly(2024, 3, 1), new DateOnly(2024, 9, 30), 420000, 418000, 100, "Sasha Price")
        };
    }

    private static List<WorkItem> SeedWorkItems(IReadOnlyList<Project> projects)
    {
        return new List<WorkItem>
        {
            new(Guid.NewGuid(), projects[0].Id, "Real-time inventory dashboard", WorkItemType.Feature, WorkItemStatus.InProgress, "Aria Hill", new DateOnly(2025, 1, 20), 1, 42),
            new(Guid.NewGuid(), projects[0].Id, "POS latency remediation", WorkItemType.Bug, WorkItemStatus.Blocked, "Zane Cole", new DateOnly(2025, 1, 8), 1, 18),
            new(Guid.NewGuid(), projects[1].Id, "PLC telemetry ingestion", WorkItemType.Improvement, WorkItemStatus.InProgress, "Quinn Ellis", new DateOnly(2025, 2, 5), 2, 36),
            new(Guid.NewGuid(), projects[2].Id, "Customer journey workshop", WorkItemType.Research, WorkItemStatus.New, "Avery Lewis", new DateOnly(2025, 1, 15), 3, 16),
            new(Guid.NewGuid(), projects[3].Id, "Ops command center prototype", WorkItemType.Feature, WorkItemStatus.InProgress, "Morgan Chen", new DateOnly(2025, 1, 28), 2, 48),
            new(Guid.NewGuid(), projects[4].Id, "Warehouse automation pilot", WorkItemType.Feature, WorkItemStatus.New, "Skyler Nguyen", new DateOnly(2025, 2, 12), 2, 52),
            new(Guid.NewGuid(), projects[5].Id, "Loyalty segmentation rules", WorkItemType.Improvement, WorkItemStatus.Done, "Casey Patel", new DateOnly(2024, 9, 10), 3, 24)
        };
    }
}
