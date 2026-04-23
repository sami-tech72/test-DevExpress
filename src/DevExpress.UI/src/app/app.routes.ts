import { Routes } from '@angular/router';
import { CreateEmployeeComponent } from './pages/create-employee/create-employee.component';
import { EmployeeTasksComponent } from './pages/employee-tasks/employee-tasks.component';
import { ListEmployeesComponent } from './pages/list-employees/list-employees.component';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'employees' },
  { path: 'employees', component: ListEmployeesComponent },
  { path: 'employees/create', component: CreateEmployeeComponent },
  { path: 'employees/:id/tasks', component: EmployeeTasksComponent },
  { path: '**', redirectTo: 'employees' }
];
