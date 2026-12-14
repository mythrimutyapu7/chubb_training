import { Component } from '@angular/core';
import { ReactiveEmployee } from './reactive-employee/reactive-employee';

@Component({
  selector: 'app-root',
  imports: [ReactiveEmployee],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

}