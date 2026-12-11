import { Component } from '@angular/core';

@Component({
  selector: 'app-employee',
  imports: [],
  templateUrl: './employee.html',
  styleUrl: './employee.css',
})

  export class Employee {
    // employeeId = 101;
    // employeeName = 'Mythri Mutyapu';
    // designation = 'Software Architect';
    // experience = 18;
    // salary = 85000;
    // department = 'IT';
    

    // isDisabled = false;
    // website = 'https://angular.dev';


    
    salary=85000;
    increaseSalary(){
      this.salary=this.salary+5000
    }
    decreaseSalary(){
      this.salary=this.salary-5000
    }
    resetSalary(){
      this.salary=85000;
    }

}

