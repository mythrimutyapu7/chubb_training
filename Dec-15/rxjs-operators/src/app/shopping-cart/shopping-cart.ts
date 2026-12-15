import { Component, OnDestroy, signal } from '@angular/core';
import { BehaviorSubject, Subscription } from 'rxjs';

@Component({
  selector: 'app-shopping-cart',
  imports: [],
  templateUrl: './shopping-cart.html',
  styleUrl: './shopping-cart.css'
})
export class ShoppingCart implements OnDestroy {

  cartCount = new BehaviorSubject<number>(0);

  count = signal(0);

  subscriber1Count = signal<number | null>(null);
  subscriber2Count = signal<number | null>(null);

  isSubscribed1 = signal(false);
  isSubscribed2 = signal(false);

  logs = signal<string[]>([]);

  user1?: Subscription;
  user2?: Subscription;

  addProduct() {

    let value = this.cartCount.getValue() + 1;

    this.count.set(value);
    this.cartCount.next(value);

  }

  removeProduct() {

    if (this.cartCount.getValue() > 0) {

      let value = this.cartCount.getValue() - 1;

      this.count.set(value);
      this.cartCount.next(value);

    }

  }

  subscribeUser1() {

    this.user1?.unsubscribe();

    this.isSubscribed1.set(true);

    this.user1 = this.cartCount.subscribe(value => {

      this.subscriber1Count.set(value);

      console.log('Subscriber 1:', value);

      this.logs.update(logs => [
        ...logs, 'Subscriber 1: ' + value
      ]);

    });

  }

  subscribeUser2() {

    this.user2?.unsubscribe();

    this.isSubscribed2.set(true);

    this.user2 = this.cartCount.subscribe(value => {

      this.subscriber2Count.set(value);

      console.log('Subscriber 2:', value);

      this.logs.update(logs => [
        ...logs, 'Subscriber 2: ' + value
      ]);

    });

  }

  unsubscribeUser1() {

    this.user1?.unsubscribe();
    this.isSubscribed1.set(false);

  }

  unsubscribeUser2() {

    this.user2?.unsubscribe();
    this.isSubscribed2.set(false);

  }

  resetDemo() {

    this.unsubscribeUser1();
    this.unsubscribeUser2();

    this.cartCount.next(0);
    this.count.set(0);

    this.subscriber1Count.set(null);
    this.subscriber2Count.set(null);

    this.logs.set([]);

  }

  ngOnDestroy() {

    this.user1?.unsubscribe();
    this.user2?.unsubscribe();

    this.cartCount.complete();

  }

}