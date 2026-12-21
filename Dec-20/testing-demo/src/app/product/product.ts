

import { Component, inject, signal } from '@angular/core';
import { Discount } from '../discount';

@Component({
  selector: 'app-product',
  imports: [],
  templateUrl: './product.html',
  styleUrl: './product.css'
})
export class Product {

  discountService = inject(Discount);

  price = 2000;

  finalPrice = signal(0);

  calculateFinalPrice() {

    let discount = this.discountService.getDiscountPercentage();

    this.finalPrice.set(
      this.price - (this.price * discount / 100)
    );

  }
}