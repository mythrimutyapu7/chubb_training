import { Routes } from '@angular/router';
import { Employees } from './employees/employees';
import { EmployeeList } from './employee-list/employee-list';
import { AddEmployee } from './add-employee/add-employee';
import { EmployeeReports } from './employee-reports/employee-reports';

export const routes: Routes = [

  {
    path: 'employees',
    component: Employees,

    children: [
      { path: 'list', component: EmployeeList },
      { path: 'add', component: AddEmployee },
      { path: 'reports', component: EmployeeReports },
      { path: '', redirectTo: 'list', pathMatch: 'full' }
    ]
  },

  { path: '', redirectTo: 'employees', pathMatch: 'full' }

];