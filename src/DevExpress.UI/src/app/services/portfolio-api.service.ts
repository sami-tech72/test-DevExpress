import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  Customer,
  DashboardSummary,
  Project,
  WorkItem
} from '../models/portfolio.models';

@Injectable({ providedIn: 'root' })
export class PortfolioApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api';

  getDashboardSummary(): Observable<DashboardSummary> {
    return this.http.get<DashboardSummary>(`${this.baseUrl}/dashboard`);
  }

  getProjects(): Observable<Project[]> {
    return this.http.get<Project[]>(`${this.baseUrl}/projects`);
  }

  createProject(project: Omit<Project, 'id' | 'customerName'>): Observable<Project> {
    return this.http.post<Project>(`${this.baseUrl}/projects`, project);
  }

  updateProject(id: string, project: Omit<Project, 'id' | 'customerName'>): Observable<Project> {
    return this.http.put<Project>(`${this.baseUrl}/projects/${id}`, project);
  }

  deleteProject(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/projects/${id}`);
  }

  getCustomers(): Observable<Customer[]> {
    return this.http.get<Customer[]>(`${this.baseUrl}/customers`);
  }

  createCustomer(customer: Omit<Customer, 'id' | 'activeProjects' | 'activeBudget' | 'customerSince'>): Observable<Customer> {
    return this.http.post<Customer>(`${this.baseUrl}/customers`, customer);
  }

  updateCustomer(
    id: string,
    customer: Omit<Customer, 'id' | 'activeProjects' | 'activeBudget' | 'customerSince'>
  ): Observable<Customer> {
    return this.http.put<Customer>(`${this.baseUrl}/customers/${id}`, customer);
  }

  deleteCustomer(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/customers/${id}`);
  }

  getWorkItems(): Observable<WorkItem[]> {
    return this.http.get<WorkItem[]>(`${this.baseUrl}/workitems`);
  }

  createWorkItem(workItem: Omit<WorkItem, 'id' | 'projectName'>): Observable<WorkItem> {
    return this.http.post<WorkItem>(`${this.baseUrl}/workitems`, workItem);
  }

  updateWorkItem(id: string, workItem: Omit<WorkItem, 'id' | 'projectName'>): Observable<WorkItem> {
    return this.http.put<WorkItem>(`${this.baseUrl}/workitems/${id}`, workItem);
  }

  deleteWorkItem(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/workitems/${id}`);
  }

  exportDataset(
    dataset: 'dashboard' | 'projects' | 'customers' | 'workitems',
    format: 'csv' | 'xlsx' | 'pdf'
  ): Observable<Blob> {
    return this.http.get(`${this.baseUrl}/exports/${dataset}/${format}`, {
      responseType: 'blob'
    });
  }
}
