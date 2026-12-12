import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Product } from '../product';
import { Cart } from '../cart';
import { ProductCard } from '../product-card/product-card';

@Component({
  selector: 'app-home',
  imports: [RouterLink, ProductCard],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home {

  productService = inject(Product);
  cartService = inject(Cart);

  products = this.productService.getProducts();

  categories = ['Electronics', 'Fashion', 'Accessories'];

  addToCart(product: any) {
    this.cartService.addToCart(product);
    alert('Product added to cart');
  }

}