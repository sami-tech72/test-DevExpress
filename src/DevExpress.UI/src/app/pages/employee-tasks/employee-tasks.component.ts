import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Employee, SaveTaskRequest } from '../../models/employee.models';
import { EmployeeApiService } from '../../services/employee-api.service';

@Component({
  selector: 'app-employee-tasks',
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './employee-tasks.component.html',
  styleUrl: './employee-tasks.component.scss'
})
export class EmployeeTasksComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly employeeApi = inject(EmployeeApiService);
  private readonly dueDateMin = '2021-10-02';

  protected employee: Employee | null = null;
  protected isLoading = true;
  protected isSaving = false;
  protected successMessage = '';
  protected errorMessage = '';

  protected readonly taskForm = this.fb.nonNullable.group({
    tasks: this.fb.array([this.createTaskGroup()])
  });

  protected get tasks(): FormArray<FormGroup> {
    return this.taskForm.controls.tasks as FormArray<FormGroup>;
  }

  ngOnInit(): void {
    const employeeId = Number(this.route.snapshot.paramMap.get('id'));
    if (!employeeId) {
      this.errorMessage = 'Invalid employee id.';
      this.isLoading = false;
      return;
    }

    this.loadEmployee(employeeId);
  }

  protected addTaskRow(): void {
    this.tasks.push(this.createTaskGroup());
  }

  protected removeTaskRow(index: number): void {
    if (this.tasks.length === 1) {
      return;
    }

    this.tasks.removeAt(index);
  }

  protected submitTasks(): void {
    this.successMessage = '';
    this.errorMessage = '';

    if (!this.employee) {
      this.errorMessage = 'Employee is not loaded.';
      return;
    }

    if (this.taskForm.invalid) {
      this.taskForm.markAllAsTouched();
      return;
    }

    const tasks = this.tasks.controls.map(control => {
      const value = control.getRawValue() as { name: string; description: string; dueDate: string };
      return {
        name: value.name.trim(),
        description: value.description.trim(),
        dueDate: value.dueDate
      } satisfies SaveTaskRequest;
    });
    const invalidTaskIndex = tasks.findIndex(task => task.dueDate < this.dueDateMin);
    if (invalidTaskIndex >= 0) {
      this.errorMessage = `Task ${invalidTaskIndex + 1}: Due date must be after 2021-10-01.`;
      return;
    }

    this.isSaving = true;
    this.employeeApi
      .saveTaskByEmployee({
        employeeId: this.employee.employeeId,
        tasks
      })
      .subscribe({
        next: savedTasks => {
          this.isSaving = false;
          this.successMessage = `${savedTasks.length} task(s) saved for ${this.employee?.name}.`;
          this.taskForm.setControl('tasks', this.fb.array([this.createTaskGroup()]));
        },
        error: error => {
          this.isSaving = false;
          this.errorMessage = this.extractError(error);
        }
      });
  }

  protected hasTaskFieldError(index: number, field: 'name' | 'description' | 'dueDate'): boolean {
    const control = this.tasks.at(index)?.get(field);
    if (!control) {
      return false;
    }

    return control.invalid && (control.touched || control.dirty);
  }

  protected getMinDueDate(): string {
    return this.dueDateMin;
  }

  private loadEmployee(employeeId: number): void {
    this.employeeApi.getEmployee(employeeId).subscribe({
      next: employee => {
        this.employee = employee;
        this.isLoading = false;
      },
      error: error => {
        this.errorMessage = this.extractError(error);
        this.isLoading = false;
      }
    });
  }

  private createTaskGroup(): FormGroup {
    return this.fb.nonNullable.group({
      name: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(50)]],
      description: ['', [Validators.maxLength(150)]],
      dueDate: ['', Validators.required]
    });
  }

  private extractError(error: unknown): string {
    if (typeof error === 'object' && error !== null) {
      const payload = error as { error?: string };
      if (payload.error) {
        return payload.error;
      }
    }

    return 'Unable to complete the request at this time.';
  }
}
