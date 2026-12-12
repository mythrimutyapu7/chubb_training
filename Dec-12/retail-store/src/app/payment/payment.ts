import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Cart } from '../cart';

@Component({
  selector: 'app-payment',
  imports: [FormsModule, RouterLink],
  templateUrl: './payment.html',
  styleUrl: './payment.css'
})
export class Payment {

  cartService = inject(Cart);

  name = '';
  address = '';
  paymentMethod = 'UPI';

  orderPlaced = false;

  placeOrder() {
    if (this.cartService.getItems().length > 0) {
      this.orderPlaced = true;
      this.cartService.clearCart();
    }
  }

}