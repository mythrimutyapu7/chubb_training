import { Component } from '@angular/core';
import { CustomerAddress } from './customer-address/customer-address';

@Component({
  selector: 'app-root',
  imports: [CustomerAddress],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

}