import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  Employee,
  EmployeeTask,
  SaveEmployeeRequest,
  SaveTaskByEmployeeRequest
} from '../models/employee.models';

@Injectable({ providedIn: 'root' })
export class EmployeeApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/employees';

  saveEmployee(request: SaveEmployeeRequest): Observable<Employee> {
    return this.http.post<Employee>(this.baseUrl, request);
  }

  getEmployees(): Observable<Employee[]> {
    return this.http.get<Employee[]>(this.baseUrl);
  }

  getEmployee(employeeId: number): Observable<Employee> {
    return this.http.get<Employee>(`${this.baseUrl}/${employeeId}`);
  }

  saveTaskByEmployee(request: SaveTaskByEmployeeRequest): Observable<EmployeeTask[]> {
    return this.http.post<EmployeeTask[]>(`${this.baseUrl}/tasks`, request);
  }
}
