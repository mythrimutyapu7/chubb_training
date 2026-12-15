import { Component } from '@angular/core';
import { OperatorsDemo } from './operators-demo/operators-demo';
import { SubjectDemo } from './subject-demo/subject-demo';

@Component({
  selector: 'app-root',
  imports: [OperatorsDemo, SubjectDemo],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
}