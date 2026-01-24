export interface Customer {
  id: string;
  name: string;
  industry: string;
  region: string;
  accountManager: string;
  activeProjects?: number;
  activeBudget?: number;
  customerSince?: string;
}

export interface Project {
  id: string;
  name: string;
  customerId: string;
  customerName: string;
  status: string;
  startDate: string;
  targetDate: string;
  budget: number;
  spent: number;
  progress: number;
  executiveSponsor: string;
}

export interface WorkItem {
  id: string;
  projectId: string;
  projectName: string;
  title: string;
  type: string;
  status: string;
  assignee: string;
  dueDate: string;
  priority: number;
  estimateHours: number;
}

export interface DashboardSummary {
  activeProjects: number;
  completedProjects: number;
  totalBudget: number;
  budgetSpent: number;
  openWorkItems: number;
  projectStatusBreakdown: StatusBreakdown[];
  customerRegions: RegionSummary[];
  deliveryTrend: DeliveryTrendPoint[];
  teamUtilization: TeamUtilization[];
  milestones: Milestone[];
  alerts: AlertItem[];
}

export interface StatusBreakdown {
  status: string;
  count: number;
  budget: number;
}

export interface RegionSummary {
  region: string;
  customerCount: number;
  activeBudget: number;
}

export interface DeliveryTrendPoint {
  month: string;
  planned: number;
  delivered: number;
}

export interface TeamUtilization {
  squad: string;
  utilization: number;
  capacity: number;
}

export interface Milestone {
  title: string;
  startDate: string;
  endDate: string;
  owner: string;
}

export interface AlertItem {
  title: string;
  severity: string;
  detail: string;
}
