import { Component } from '@angular/core';
import { OperatorsDemo } from './operators-demo/operators-demo';
import { SubjectDemo } from './subject-demo/subject-demo';
import { BehaviorSubjectDemo } from './behavior-subject-demo/behavior-subject-demo';
import { ShoppingCart } from './shopping-cart/shopping-cart';

@Component({
  selector: 'app-root',
  imports: [OperatorsDemo, SubjectDemo, BehaviorSubjectDemo, ShoppingCart],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
}