// // import { Component } from '@angular/core';
// // import { Observable } from 'rxjs';

// // @Component({
// //   selector: 'app-rjxs-demo',
// //   imports: [],
// //   templateUrl: './rjxs-demo.html',
// //   styleUrl: './rjxs-demo.css'
// // })
// // export class RjxsDemo {

// //   // startObservable() {

// //   //   console.log('Step 1: Creating Observable');

// //   //   let observable = new Observable<number>(subscriber => {

// //   //     console.log('Step 3: Observable started');

// //   //     subscriber.next(10);
// //   //     subscriber.next(20);
// //   //         //Error 
// //   //         //subscriber.error('Something went wrong');

      
// //   //     subscriber.next(30);
// //   //     subscriber.next(40);
// //   //     subscriber.complete();

     

// //   //   });

// //   //   console.log('Step 2: Subscribing');

// //   //   //Lazy execution 
// //   //   observable.subscribe(value => {
// //   //     console.log('Received:', value);
// //   //   });

// //   //   console.log('Step 4: Finished');

// //   // }

// //   startObservable() {

// //   let observable = new Observable<number>(subscriber => {

// //     subscriber.next(1500);
// //     subscriber.next(1550);
// //     subscriber.next(1480);

// //     subscriber.error('Connection to server lost');

// //   });

// //   observable.subscribe({

// //     next: price => {
// //       console.log('Current stock price:', price);
// //     },

// //     error: err => {
// //       console.log('Connection failed:', err);
// //     },

// //     complete: () => {
// //       console.log('Market closed');
// //     }

// //   });
// // }

// // }




// import { Component } from '@angular/core';
// import { Observable, Subscription } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [],
//   templateUrl: './rjxs-demo.html',
//   styleUrl: './rjxs-demo.css'
// })
// export class RxjsDemo {

//   subscription?: Subscription;

//   startObservable() {

//     this.stopObservable();

//     let observable = new Observable<number>(subscriber => {

//       let timer = setInterval(() => {

//         let temperature = Math.floor(Math.random() * 15) + 20;

//         subscriber.next(temperature);

//       }, 1000);

//       return () => {
//         clearInterval(timer);
//       };

//     });

//     this.subscription = observable.subscribe({
//       next: temperature => {
//         console.log('Current temperature:', temperature);
//       },
//       error: err => {
//         console.log('Error:', err);
//       },
//       complete: () => {
//         console.log('Completed');
//       }
//     });

//   }

//   stopObservable() {
//     this.subscription?.unsubscribe();
//     console.log('Temperature monitoring stopped');
//   }

// }

// import { Component, signal, OnDestroy } from '@angular/core';
// import { of, from, Subscription } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [],
//   templateUrl: './rxjs-demo.html',
//   styleUrl: './rxjs-demo.css'
// })
// export class RxjsDemo implements OnDestroy {

//   counter = signal(0);

//   subscription?: Subscription;

//   startObservable() {

//   let employees = ['Rahul', 'Priya', 'David', 'Sneha'];

//   let observable = from(employees);

//   observable.subscribe({

//     next: value => console.log(value),

//     complete: () => console.log('Completed')

//   });

// }

//   stopObservable() {

//     this.subscription?.unsubscribe();

//   }

//   ngOnDestroy() {

//     this.stopObservable();

//   }

// }

// import { Component } from '@angular/core';
// import { timer, Subscription } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [],
//   templateUrl: './rjxs-demo.html',
//   styleUrl: './rjxs-demo.css'
// })
// export class RxjsDemo {

//   subscription?: Subscription;

//   startObservable() {

//     this.stopObservable();

//     console.log('Started');

//     this.subscription = timer(5000).subscribe({

//       next: value => console.log('Timer fired:', value),

//       complete: () => console.log('Completed')

//     });

//   }

//   stopObservable() {
//     this.subscription?.unsubscribe();
//   }

// }

import { Component, OnDestroy } from '@angular/core';
import { timer, Subscription } from 'rxjs';

@Component({
  selector: 'app-rxjs-demo',
  imports: [],
  templateUrl: './rjxs-demo.html',
  styleUrl: './rjxs-demo.css'
})
export class RxjsDemo implements OnDestroy {

  subscription?: Subscription;

  startObservable() {

    this.stopObservable();

    console.log('Started');

    this.subscription = timer(3000, 1000).subscribe({

      next: value => console.log('Timer fired:', value),

      error: err => console.log('Error:', err),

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