import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class Cart {

  items: any[] = [];

  addToCart(product: any) {
    let item = this.items.find(p => p.id === product.id);

    if (item) {
      item.quantity++;
    } else {
      this.items.push({ ...product, quantity: 1 });
    }
  }

  getItems() {
    return this.items;
  }

  removeItem(id: number) {
    this.items = this.items.filter(p => p.id !== id);
  }

  getTotal() {
    return this.items.reduce(
      (total, item) => total + item.price * item.quantity, 0
    );
  }

  clearCart() {
    this.items = [];
  }

}