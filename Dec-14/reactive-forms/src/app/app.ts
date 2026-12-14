import { Component } from '@angular/core';
import { CustomerAddress } from './customer-address/customer-address';
import { PurchaseOrder } from './purchase-order/purchase-order';

@Component({
  selector: 'app-root',
  imports: [PurchaseOrder],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

}