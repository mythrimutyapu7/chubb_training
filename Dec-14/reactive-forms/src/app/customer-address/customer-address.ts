import { Component } from '@angular/core';
import {
  ReactiveFormsModule,
  FormGroup,
  FormControl,
  FormArray,
  Validators
} from '@angular/forms';

@Component({
  selector: 'app-customer-address',
  imports: [ReactiveFormsModule],
  templateUrl: './customer-address.html',
  styleUrl: './customer-address.css'
})
export class CustomerAddress {

  maxAddresses = 5;

  customerForm = new FormGroup({

    name: new FormControl('', Validators.required),

    mobile: new FormControl('', [
      Validators.required,
      Validators.pattern(/^[0-9]{10}$/)
    ]),

    addresses: new FormArray<FormControl<string | null>>([])

  });

  get addresses() {
    return this.customerForm.controls.addresses;
  }

  addAddress() {
    if (this.addresses.length < this.maxAddresses) {
      this.addresses.push(
        new FormControl('', Validators.required)
      );
    }
  }

  removeAddress(index: number) {
    this.addresses.removeAt(index);
  }

  clearAll() {
    this.addresses.clear();
  }

}