export interface Employee {
  employeeId: number;
  name: string;
  dob: string;
  address: string;
}

export interface EmployeeTask {
  taskId: number;
  employeeId: number;
  name: string;
  description: string;
  dueDate: string;
}

export interface SaveEmployeeRequest {
  name: string;
  dob: string;
  address: string;
}

export interface SaveTaskRequest {
  name: string;
  description: string;
  dueDate: string;
}

export interface SaveTaskByEmployeeRequest {
  employeeId: number;
  tasks: SaveTaskRequest[];
}
