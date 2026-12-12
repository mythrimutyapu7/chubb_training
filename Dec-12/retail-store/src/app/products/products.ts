import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { Product } from '../product';
import { Cart } from '../cart';
import { ProductCard } from '../product-card/product-card';

@Component({
  selector: 'app-products',
  imports: [FormsModule, ProductCard],
  templateUrl: './products.html',
  styleUrl: './products.css'
})
export class Products {

  productService = inject(Product);
  cartService = inject(Cart);
  route = inject(ActivatedRoute);

  products = this.productService.getProducts();

  searchText = '';
  selectedCategory = 'All';

  constructor() {
    this.route.queryParams.subscribe(params => {
      this.searchText = params['search'] || '';
      this.selectedCategory = params['category'] || 'All';
    });
  }

  get filteredProducts() {
    return this.products.filter(product =>
      product.name.toLowerCase().includes(
        this.searchText.toLowerCase()
      ) &&
      (this.selectedCategory === 'All' ||
       product.category === this.selectedCategory)
    );
  }

  addToCart(product: any) {
    this.cartService.addToCart(product);
    alert('Product added to cart');
  }

}