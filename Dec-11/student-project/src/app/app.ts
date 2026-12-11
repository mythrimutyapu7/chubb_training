import { Component } from '@angular/core';
import { Student } from './student/student';
import { EmployeeList } from './employee-list/employee-list';
import { ProductList } from './product-list/product-list';

@Component({
  selector: 'app-root',
  imports: [EmployeeList, ProductList],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  // studentName = 'Arjun Kumar';

  // maths = 75;
  // science = 80;
  // english = 85;

  // get totalMarks() {
  //   return this.maths + this.science + this.english;
  // }

  // get percentage() {
  //   return ((this.totalMarks / 300) * 100).toFixed(2);
  // }

  // get result() {
  //   if (this.maths >= 35 && this.science >= 35 && this.english >= 35) {
  //     return 'PASS';
  //   }
  //   return 'FAIL';
  // }

  // updateMarks(newMarks: number[]) {
  //   this.maths = newMarks[0];
  //   this.science = newMarks[1];
  //   this.english = newMarks[2];
  // }
}