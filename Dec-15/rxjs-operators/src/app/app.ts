import { Component } from '@angular/core';
import { OperatorsDemo } from './operators-demo/operators-demo';
import { SubjectDemo } from './subject-demo/subject-demo';
import { BehaviorSubjectDemo } from './behavior-subject-demo/behavior-subject-demo';

@Component({
  selector: 'app-root',
  imports: [OperatorsDemo, SubjectDemo, BehaviorSubjectDemo],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
}