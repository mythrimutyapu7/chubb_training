import { Component, OnDestroy } from '@angular/core';
import { interval, Subscription } from 'rxjs';

@Component({
  selector: 'app-countdown-timer',
  imports: [],
  templateUrl: './countdown-timer.html',
  styleUrl: './countdown-timer.css'
})
export class CountdownTimer implements OnDestroy {

  seconds = 10;
  status = 'Ready to start';
  subscription?: Subscription;

  startTimer() {

    if (this.subscription && !this.subscription.closed) {
      return;
    }

    if (this.seconds === 0) {
      this.seconds = 10;
    }

    this.status = 'Timer running';

    this.subscription = interval(1000).subscribe(() => {

      this.seconds--;

      if (this.seconds === 0) {
        this.subscription?.unsubscribe();
        this.status = 'Time is up!';
      }

    });
  }

  stopTimer() {
    this.subscription?.unsubscribe();

    if (this.seconds > 0) {
      this.status = 'Timer stopped';
    }
  }

  resetTimer() {
    this.subscription?.unsubscribe();
    this.seconds = 10;
    this.status = 'Ready to start';
  }

  get formattedTime(): string {
    return '00:' + this.seconds.toString().padStart(2, '0');
  }

  ngOnDestroy() {
    this.subscription?.unsubscribe();
  }

}