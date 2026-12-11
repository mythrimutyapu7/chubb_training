import { Component, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'app-employee',
  imports: [],
  templateUrl: './employee.html',
  styleUrl: './employee.css'
})
export class Employee {
  @Input() employeeName = '';
  @Input() salary = 0;
  @Input() department = '';

  @Output() salaryChanged = new EventEmitter<number>();

  increaseSalary() {
    this.salaryChanged.emit(this.salary + 5000);
  }
}