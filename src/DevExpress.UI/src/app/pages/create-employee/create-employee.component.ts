import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { EmployeeApiService } from '../../services/employee-api.service';

@Component({
  selector: 'app-create-employee',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './create-employee.component.html',
  styleUrl: './create-employee.component.scss'
})
export class CreateEmployeeComponent {
  private readonly fb = inject(FormBuilder);
  private readonly employeeApi = inject(EmployeeApiService);
  private readonly dobMax = '1999-12-31';

  protected readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(30)]],
    dob: ['', Validators.required],
    address: ['', [Validators.required, Validators.maxLength(150)]]
  });

  protected isSubmitting = false;
  protected successMessage = '';
  protected errorMessage = '';

  protected submit(): void {
    this.successMessage = '';
    this.errorMessage = '';

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { name, dob, address } = this.form.getRawValue();
    if (dob > this.dobMax) {
      this.errorMessage = 'DOB must be before 2000-01-01.';
      return;
    }

    this.isSubmitting = true;
    this.employeeApi.saveEmployee({ name, dob, address }).subscribe({
      next: saved => {
        this.isSubmitting = false;
        this.successMessage = `Employee ${saved.name} saved successfully with ID ${saved.employeeId}.`;
        this.form.reset({ name: '', dob: '', address: '' });
      },
      error: error => {
        this.isSubmitting = false;
        this.errorMessage = this.extractError(error);
      }
    });
  }

  protected hasError(field: 'name' | 'dob' | 'address'): boolean {
    const control = this.form.controls[field];
    return control.invalid && (control.touched || control.dirty);
  }

  protected getMaxDob(): string {
    return this.dobMax;
  }

  private extractError(error: unknown): string {
    if (typeof error === 'object' && error !== null) {
      const payload = error as { error?: string };
      if (payload.error) {
        return payload.error;
      }
    }

    return 'Unable to save employee at this time.';
  }
}
