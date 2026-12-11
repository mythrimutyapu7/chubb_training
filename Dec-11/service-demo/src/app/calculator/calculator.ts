import { Component, inject } from '@angular/core';
import { Calc } from '../calc';

@Component({
  selector: 'app-calculator',
  imports: [],
  templateUrl: './calculator.html',
  styleUrl: './calculator.css'
})
export class Calculator {

  calcService = inject(Calc);

  result = 0;

  add() {
    this.result = this.calcService.add();
  }

  sub() {
    this.result = this.calcService.sub();
  }

  mul() {
    this.result = this.calcService.mul();
  }

  div() {
    this.result = this.calcService.div();
  }
}