import { Component } from '@angular/core';
import { CustomerAddress } from './customer-address/customer-address';
import { PurchaseOrder } from './purchase-order/purchase-order';
import { EmployeeExperience } from './employee-experience/employee-experience';
import { AccountRegistration } from './account-registration/account-registration';

@Component({
  selector: 'app-root',
  imports: [AccountRegistration],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

}