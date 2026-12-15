import { Component, signal, OnDestroy } from '@angular/core';
import { BehaviorSubject, Subscription } from 'rxjs';

@Component({
  selector: 'app-cricket-score',
  imports: [],
  templateUrl: './cricket-score.html',
  styleUrl: './cricket-score.css'
})
export class CricketScore implements OnDestroy {

  scoreSubject = new BehaviorSubject<number>(0);

  score = signal(0);

  subscriber1Score = signal<number | null>(null);
  subscriber2Score = signal<number | null>(null);

  user1?: Subscription;
  user2?: Subscription;

  addRuns(runs: number) {

    let value = this.scoreSubject.getValue() + runs;

    this.score.set(value);
    this.scoreSubject.next(value);

  }

  resetScore() {

    this.score.set(0);
    this.scoreSubject.next(0);

  }

  subscribeUser1() {

    this.user1?.unsubscribe();

    this.user1 = this.scoreSubject.subscribe(value => {

      this.subscriber1Score.set(value);

      console.log('Subscriber 1:', value);

    });

  }

  subscribeUser2() {

    this.user2?.unsubscribe();

    this.user2 = this.scoreSubject.subscribe(value => {

      this.subscriber2Score.set(value);

      console.log('Subscriber 2:', value);

    });

  }

  ngOnDestroy() {

    this.user1?.unsubscribe();
    this.user2?.unsubscribe();
    this.scoreSubject.complete();

  }

}