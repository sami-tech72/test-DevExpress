import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import {
  DxButtonModule,
  DxChartModule,
  DxDataGridModule,
  DxDropDownButtonModule,
  DxFormModule,
  DxListModule,
  DxPieChartModule,
  DxProgressBarModule,
  DxSchedulerModule,
  DxSelectBoxModule,
  DxTileViewModule,
  DxToolbarModule
} from 'devextreme-angular';
import CustomStore from 'devextreme/data/custom_store';
import { BehaviorSubject, firstValueFrom } from 'rxjs';
import { map, shareReplay, switchMap } from 'rxjs/operators';
import { PortfolioApiService } from './services/portfolio-api.service';
import { Customer, Project, WorkItem } from './models/portfolio.models';

@Component({
  selector: 'app-root',
  imports: [
    CommonModule,
    DxButtonModule,
    DxChartModule,
    DxDataGridModule,
    DxDropDownButtonModule,
    DxFormModule,
    DxListModule,
    DxPieChartModule,
    DxProgressBarModule,
    DxSchedulerModule,
    DxSelectBoxModule,
    DxTileViewModule,
    DxToolbarModule
  ],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent {
  private readonly portfolioService = inject(PortfolioApiService);
  private readonly refresh$ = new BehaviorSubject<void>(undefined);
  private readonly customerCache = new Map<string, Customer>();
  private readonly projectCache = new Map<string, Project>();
  private readonly workItemCache = new Map<string, WorkItem>();

  readonly exportOptions: Array<{ text: string; dataset: string; format: string }> = [
    { text: 'Portfolio overview (PDF)', dataset: 'dashboard', format: 'pdf' },
    { text: 'Portfolio overview (Excel)', dataset: 'dashboard', format: 'xlsx' },
    { text: 'Portfolio overview (CSV)', dataset: 'dashboard', format: 'csv' },
    { text: 'Projects (PDF)', dataset: 'projects', format: 'pdf' },
    { text: 'Projects (Excel)', dataset: 'projects', format: 'xlsx' },
    { text: 'Projects (CSV)', dataset: 'projects', format: 'csv' },
    { text: 'Customers (PDF)', dataset: 'customers', format: 'pdf' },
    { text: 'Customers (Excel)', dataset: 'customers', format: 'xlsx' },
    { text: 'Customers (CSV)', dataset: 'customers', format: 'csv' },
    { text: 'Work items (PDF)', dataset: 'workitems', format: 'pdf' },
    { text: 'Work items (Excel)', dataset: 'workitems', format: 'xlsx' },
    { text: 'Work items (CSV)', dataset: 'workitems', format: 'csv' }
  ];

  readonly dashboardSummary$ = this.refresh$.pipe(
    switchMap(() => this.portfolioService.getDashboardSummary()),
    shareReplay(1)
  );
  readonly projects$ = this.refresh$.pipe(
    switchMap(() => this.portfolioService.getProjects()),
    map(projects => this.updateProjectCache(projects)),
    shareReplay(1)
  );
  readonly customers$ = this.refresh$.pipe(
    switchMap(() => this.portfolioService.getCustomers()),
    map(customers => this.updateCustomerCache(customers)),
    shareReplay(1)
  );
  readonly workItems$ = this.refresh$.pipe(
    switchMap(() => this.portfolioService.getWorkItems()),
    map(workItems => this.updateWorkItemCache(workItems)),
    shareReplay(1)
  );

  readonly projectStatusOptions = ['OnTrack', 'AtRisk', 'Delayed', 'Completed'];
  readonly workItemStatusOptions = ['New', 'InProgress', 'Blocked', 'Done'];
  readonly workItemTypeOptions = ['Feature', 'Bug', 'Improvement', 'Research'];

  readonly projectStore = new CustomStore<Project, string>({
    key: 'id',
    load: async () => {
      const projects = await firstValueFrom(this.portfolioService.getProjects());
      return this.updateProjectCache(projects);
    },
    insert: async values => {
      const payload = this.toProjectPayload(values);
      const response = await firstValueFrom(this.portfolioService.createProject(payload));
      this.triggerRefresh();
      return response;
    },
    update: async (key, values) => {
      const current = this.projectCache.get(key as string);
      const payload = this.toProjectPayload({ ...current, ...values });
      const response = await firstValueFrom(this.portfolioService.updateProject(key as string, payload));
      this.triggerRefresh();
      return response;
    },
    remove: async key => {
      await firstValueFrom(this.portfolioService.deleteProject(key as string));
      this.triggerRefresh();
    }
  });

  readonly customerStore = new CustomStore<Customer, string>({
    key: 'id',
    load: async () => {
      const customers = await firstValueFrom(this.portfolioService.getCustomers());
      return this.updateCustomerCache(customers);
    },
    insert: async values => {
      const response = await firstValueFrom(
        this.portfolioService.createCustomer(this.toCustomerPayload(values))
      );
      this.triggerRefresh();
      return response;
    },
    update: async (key, values) => {
      const current = this.customerCache.get(key as string);
      const response = await firstValueFrom(
        this.portfolioService.updateCustomer(
          key as string,
          this.toCustomerPayload({ ...current, ...values })
        )
      );
      this.triggerRefresh();
      return response;
    },
    remove: async key => {
      await firstValueFrom(this.portfolioService.deleteCustomer(key as string));
      this.triggerRefresh();
    }
  });

  readonly workItemStore = new CustomStore<WorkItem, string>({
    key: 'id',
    load: async () => {
      const workItems = await firstValueFrom(this.portfolioService.getWorkItems());
      return this.updateWorkItemCache(workItems);
    },
    insert: async values => {
      const payload = this.toWorkItemPayload(values);
      const response = await firstValueFrom(this.portfolioService.createWorkItem(payload));
      this.triggerRefresh();
      return response;
    },
    update: async (key, values) => {
      const current = this.workItemCache.get(key as string);
      const payload = this.toWorkItemPayload({ ...current, ...values });
      const response = await firstValueFrom(this.portfolioService.updateWorkItem(key as string, payload));
      this.triggerRefresh();
      return response;
    },
    remove: async key => {
      await firstValueFrom(this.portfolioService.deleteWorkItem(key as string));
      this.triggerRefresh();
    }
  });

  readonly kpiTiles$ = this.dashboardSummary$.pipe(
    map(summary => [
      {
        label: 'Active projects',
        value: summary.activeProjects,
        meta: `${summary.completedProjects} completed`
      },
      {
        label: 'Total budget',
        value: `$${(summary.totalBudget / 1000000).toFixed(2)}M`,
        meta: `$${(summary.budgetSpent / 1000000).toFixed(2)}M spent`
      },
      {
        label: 'Open work items',
        value: summary.openWorkItems,
        meta: 'Across active programs'
      },
      {
        label: 'Delivery health',
        value: '88%',
        meta: 'On-track milestones'
      }
    ])
  );

  readonly statusBreakdown$ = this.dashboardSummary$.pipe(
    map(summary => summary.projectStatusBreakdown)
  );

  readonly regionMix$ = this.dashboardSummary$.pipe(
    map(summary => summary.customerRegions)
  );

  readonly deliveryTrend$ = this.dashboardSummary$.pipe(
    map(summary => summary.deliveryTrend)
  );

  readonly teamUtilization$ = this.dashboardSummary$.pipe(
    map(summary => summary.teamUtilization)
  );

  readonly milestones$ = this.dashboardSummary$.pipe(
    map(summary =>
      summary.milestones.map(milestone => ({
        text: milestone.title,
        startDate: milestone.startDate,
        endDate: milestone.endDate,
        owner: milestone.owner
      }))
    )
  );

  readonly alerts$ = this.dashboardSummary$.pipe(
    map(summary => summary.alerts)
  );

  readonly focusProject$ = this.projects$.pipe(
    map(projects => projects[0] ?? null)
  );

  onExportSelection(event: { itemData?: { dataset: string; format: string } }): void {
    const selection = event.itemData;
    if (!selection) {
      return;
    }

    const timestamp = new Date().toISOString().slice(0, 10);
    const filename = `${selection.dataset}-export-${timestamp}.${selection.format}`;

    this.portfolioService
      .exportDataset(
        selection.dataset as 'dashboard' | 'projects' | 'customers' | 'workitems',
        selection.format as 'csv' | 'xlsx' | 'pdf'
      )
      .subscribe(blob => {
        const url = URL.createObjectURL(blob);
        const anchor = document.createElement('a');
        anchor.href = url;
        anchor.download = filename;
        anchor.click();
        URL.revokeObjectURL(url);
      });
  }

  private triggerRefresh(): void {
    this.refresh$.next();
  }

  private updateCustomerCache(customers: Customer[]): Customer[] {
    this.customerCache.clear();
    customers.forEach(customer => this.customerCache.set(customer.id, customer));
    return customers;
  }

  private updateProjectCache(projects: Project[]): Project[] {
    this.projectCache.clear();
    projects.forEach(project => this.projectCache.set(project.id, project));
    return projects;
  }

  private updateWorkItemCache(workItems: WorkItem[]): WorkItem[] {
    this.workItemCache.clear();
    workItems.forEach(workItem => this.workItemCache.set(workItem.id, workItem));
    return workItems;
  }

  private toCustomerPayload(input: Partial<Customer> = {}): Omit<Customer, 'id'> {
    return {
      name: input.name ?? '',
      industry: input.industry ?? '',
      region: input.region ?? '',
      accountManager: input.accountManager ?? ''
    };
  }

  private toProjectPayload(input: Partial<Project> = {}): Omit<Project, 'id' | 'customerName'> {
    return {
      name: input.name ?? '',
      customerId: input.customerId ?? '',
      status: input.status ?? 'OnTrack',
      startDate: this.toDateString(input.startDate),
      targetDate: this.toDateString(input.targetDate),
      budget: Number(input.budget ?? 0),
      spent: Number(input.spent ?? 0),
      progress: Number(input.progress ?? 0),
      executiveSponsor: input.executiveSponsor ?? ''
    };
  }

  private toWorkItemPayload(input: Partial<WorkItem> = {}): Omit<WorkItem, 'id' | 'projectName'> {
    return {
      projectId: input.projectId ?? '',
      title: input.title ?? '',
      type: input.type ?? 'Feature',
      status: input.status ?? 'New',
      assignee: input.assignee ?? '',
      dueDate: this.toDateString(input.dueDate),
      priority: Number(input.priority ?? 0),
      estimateHours: Number(input.estimateHours ?? 0)
    };
  }

  private toDateString(value?: string | Date): string {
    if (!value) {
      return '';
    }

    if (value instanceof Date) {
      return value.toISOString().slice(0, 10);
    }

    return value;
  }
}
