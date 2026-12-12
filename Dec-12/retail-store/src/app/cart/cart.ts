import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Cart as CartService } from '../cart';

@Component({
  selector: 'app-cart',
  imports: [RouterLink],
  templateUrl: './cart.html',
  styleUrl: './cart.css'
})
export class Cart {

  cartService = inject(CartService);

  removeItem(id: number) {
    this.cartService.removeItem(id);
  }

}