// import { Component, OnDestroy } from '@angular/core';
// import { interval, Subscription } from 'rxjs';

// @Component({
//   selector: 'app-countdown-timer',
//   imports: [],
//   templateUrl: './countdown-timer.html',
//   styleUrl: './countdown-timer.css'
// })
// export class CountdownTimer implements OnDestroy {

//   seconds = 10;
//   status = 'Ready to start';
//   subscription?: Subscription;

//   startTimer() {

//     if (this.subscription && !this.subscription.closed) {
//       return;
//     }

//     if (this.seconds === 0) {
//       this.seconds = 10;
//     }

//     this.status = 'Timer running';

//     this.subscription = interval(1000).subscribe(() => {

//       this.seconds--;

//       if (this.seconds === 0) {
//         this.subscription?.unsubscribe();
//         this.status = 'Time is up!';
//       }

//     });
//   }

//   stopTimer() {
//     this.subscription?.unsubscribe();

//     if (this.seconds > 0) {
//       this.status = 'Timer stopped';
//     }
//   }

//   resetTimer() {
//     this.subscription?.unsubscribe();
//     this.seconds = 10;
//     this.status = 'Ready to start';
//   }

//   get formattedTime(): string {
//     return '00:' + this.seconds.toString().padStart(2, '0');
//   }

//   ngOnDestroy() {
//     this.subscription?.unsubscribe();
//   }

// }

import { Component, signal, OnDestroy } from '@angular/core';
import { of, Subscription, concatMap, delay } from 'rxjs';

@Component({
  selector: 'app-countdown-timer',
  imports: [],
  templateUrl: './countdown-timer.html',
  styleUrl: './countdown-timer.css'
})
export class CountdownTimer implements OnDestroy {

  counter = signal(10);
  status = signal('Ready to start');

  subscription?: Subscription;

  startTimer() {

    this.subscription?.unsubscribe();

    if (this.counter() === 0) {
      this.counter.set(10);
    }

    this.status.set('Timer running');

    let values = [];

    for (let i = this.counter() - 1; i >= 0; i--) {
      values.push(i);
    }

    let observable = of(...values).pipe(
      concatMap(value => of(value).pipe(delay(1000)))
    );

    this.subscription = observable.subscribe({

      next: value => {
        console.log(value);
        this.counter.set(value);
      },

      error: err => {
        console.log('Error:', err);
        this.status.set('Error occurred');
      },

      complete: () => {
        console.log('Completed');
        this.status.set('Time is up!');
      }

    });

  }

  stopTimer() {
    this.subscription?.unsubscribe();
    this.status.set('Timer stopped');
  }

  resetTimer() {
    this.subscription?.unsubscribe();
    this.counter.set(10);
    this.status.set('Ready to start');
  }

  ngOnDestroy() {
    this.subscription?.unsubscribe();
  }

}