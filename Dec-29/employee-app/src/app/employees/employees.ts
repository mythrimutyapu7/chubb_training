import { Component, inject, OnInit, signal } from '@angular/core';
import { Employee, EmployeeModel } from '../services/employee';

@Component({
  selector: 'app-employees',
  imports: [],
  templateUrl: './employees.html',
  styleUrl: './employees.css'
})
export class Employees implements OnInit {

  private employeeService = inject(Employee);

  employees = signal<EmployeeModel[]>([]);
  error = signal('');

  ngOnInit() {
    this.employeeService.getEmployees().subscribe({
      next: (data) => {
        this.employees.set(data);
      },
      error: (err) => {
        this.error.set('Unable to fetch employees');
        console.error(err);
      }
    });
  }
}