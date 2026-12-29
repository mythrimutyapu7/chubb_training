import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface EmployeeModel {
  id: number;
  name: string;
  department: string;
  salary: number;
}

@Injectable({
  providedIn: 'root'
})
export class Employee {

  private http = inject(HttpClient);

  private apiUrl = 'http://localhost:5009/api/Employees';

  getEmployees(): Observable<EmployeeModel[]> {
    return this.http.get<EmployeeModel[]>(this.apiUrl);
  }
}