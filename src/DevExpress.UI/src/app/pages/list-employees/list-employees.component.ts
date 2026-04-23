import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Employee } from '../../models/employee.models';
import { EmployeeApiService } from '../../services/employee-api.service';

@Component({
  selector: 'app-list-employees',
  imports: [CommonModule, RouterLink],
  templateUrl: './list-employees.component.html',
  styleUrl: './list-employees.component.scss'
})
export class ListEmployeesComponent implements OnInit {
  private readonly employeeApi = inject(EmployeeApiService);

  protected employees: Employee[] = [];
  protected isLoading = true;
  protected errorMessage = '';

  ngOnInit(): void {
    this.loadEmployees();
  }

  protected refresh(): void {
    this.loadEmployees();
  }

  private loadEmployees(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.employeeApi.getEmployees().subscribe({
      next: employees => {
        this.employees = employees;
        this.isLoading = false;
      },
      error: error => {
        this.errorMessage = this.extractError(error);
        this.isLoading = false;
      }
    });
  }

  private extractError(error: unknown): string {
    if (typeof error === 'object' && error !== null) {
      const payload = error as { error?: string };
      if (payload.error) {
        return payload.error;
      }
    }

    return 'Unable to load employees at this time.';
  }
}
