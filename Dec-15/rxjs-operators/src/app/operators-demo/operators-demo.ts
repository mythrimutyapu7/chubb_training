import { Component, OnDestroy } from '@angular/core';
import { of, map, filter, interval, take, Subscription } from 'rxjs';

@Component({
  selector: 'app-operators-demo',
  imports: [],
  templateUrl: './operators-demo.html',
  styleUrl: './operators-demo.css'
})
export class OperatorsDemo implements OnDestroy {

  subscription?: Subscription;

  // 1. Square of five numbers
  squareNumbers() {

    of(1, 2, 3, 4, 5).pipe(
      map(value => value * value)
    ).subscribe(value => console.log(value));

  }

  // 2. Salaries greater than 50000
  filterSalaries() {

    of(35000, 60000, 45000, 75000, 90000).pipe(
      filter(salary => salary > 50000)
    ).subscribe(value => console.log(value));

  }

  // 3. Generate ten numbers
  generateNumbers() {

    this.stopObservable();

    this.subscription = interval(1000).pipe(
      take(10)
    ).subscribe({
      next: value => console.log(value),
      complete: () => console.log('Completed')
    });

  }

  // 4. Generate multiples of 5
  generateMultiples() {

    this.stopObservable();

    this.subscription = interval(1000).pipe(
      map(value => (value + 1) * 5),
      take(10)
    ).subscribe({
      next: value => console.log(value),
      complete: () => console.log('Completed')
    });

  }

  // 5. Squares of even numbers
  evenSquares() {

    this.stopObservable();

    this.subscription = interval(1000).pipe(
      map(value => value + 1),
      filter(value => value % 2 === 0),
      map(value => value * value),
      take(5)
    ).subscribe({
      next: value => console.log(value),
      complete: () => console.log('Completed')
    });

  }

  stopObservable() {
    this.subscription?.unsubscribe();
  }

  ngOnDestroy() {
    this.stopObservable();
  }

}