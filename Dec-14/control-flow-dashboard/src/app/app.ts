import { Component } from '@angular/core';
import { StudentGrades } from './student-grades/student-grades';
import { ProductStock } from './product-stock/product-stock';
import { DaySelector } from './day-selector/day-selector';
import { CityManagement } from './city-management/city-management';

@Component({
  selector: 'app-root',
  imports: [
    StudentGrades,
    ProductStock,
    DaySelector,
    CityManagement
  ],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {}