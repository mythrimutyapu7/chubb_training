// import { Component, signal } from '@angular/core';
// import { Employee } from './employee/employee';

// @Component({
//   selector: 'app-root',
//   imports: [Employee],
//   templateUrl: './app.html',
//   styleUrl: './app.css'
// })
// export class App {

//   showEmployee = signal(false);

//   salary = signal(50000);

//   showComponent() {
//     this.showEmployee.set(true);
//   }

//   hideComponent() {
//     this.showEmployee.set(false);
//   }

//   increaseSalary() {
//     this.salary.update(value => value + 5000);
//   }
// }


// import { Component } from '@angular/core';
// import { Highlight } from './highlight';

// @Component({
//   selector: 'app-root',
//   imports: [Highlight],
//   templateUrl: './app.html',
//   styleUrl: './app.css'
// })
// export class App {

// }




import { Component } from '@angular/core';

import {
  UpperCasePipe,
  LowerCasePipe,
  TitleCasePipe,
  CurrencyPipe,
  DatePipe,
  DecimalPipe,
  PercentPipe,
  JsonPipe,
  SlicePipe
} from '@angular/common';

@Component({
  selector: 'app-root',
  imports: [
    UpperCasePipe,
    LowerCasePipe,
    TitleCasePipe,
    CurrencyPipe,
    DatePipe,
    DecimalPipe,
    PercentPipe,
    JsonPipe,
    SlicePipe
  ],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

  name = 'rahul sharma';

  salary = 50000;

  joiningDate = new Date(2026, 11, 17);

  performance = 0.85;

  rating = 4.56789;

  employee = {
    id: 101,
    name: 'Rahul Sharma',
    department: 'IT'
  };

}