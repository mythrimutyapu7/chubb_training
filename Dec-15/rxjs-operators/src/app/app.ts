import { Component } from '@angular/core';
import { OperatorsDemo } from './operators-demo/operators-demo';

@Component({
  selector: 'app-root',
  imports: [OperatorsDemo],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
}