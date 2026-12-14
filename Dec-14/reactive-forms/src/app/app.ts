import { Component } from '@angular/core';
import { EmployeeSkills } from './employee-skills/employee-skills';

@Component({
  selector: 'app-root',
  imports: [EmployeeSkills],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

}