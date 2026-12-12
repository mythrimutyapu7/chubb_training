import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class Product {

  products = [
    {
      id: 101,
      name: 'Laptop',
      price: 55000,
      category: 'Electronics',
      image: 'images/laptop.jpg',
      description: 'Laptop suitable for work and study.'
    },
    {
      id: 102,
      name: 'Smartphone',
      price: 25000,
      category: 'Electronics',
      image: 'images/phone.jpg',
      description: 'Smartphone with a good camera and battery.'
    },
    {
      id: 103,
      name: 'Headphones',
      price: 1500,
      category: 'Accessories',
      image: 'images/headphones.jpg',
      description: 'Comfortable headphones with clear sound.'
    },
    {
      id: 104,
      name: 'Watch',
      price: 2000,
      category: 'Fashion',
      image: 'images/watch.jpg',
      description: 'Stylish watch for everyday use.'
    },
    {
      id: 105,
      name: 'Shoes',
      price: 1800,
      category: 'Fashion',
      image: 'images/shoes.jpg',
      description: 'Comfortable casual shoes.'
    },
    {
      id: 106,
      name: 'Backpack',
      price: 1200,
      category: 'Accessories',
      image: 'images/backpack.jpg',
      description: 'Spacious backpack for college and travel.'
    }
  ];

  getProducts() {
    return this.products;
  }

  getProduct(id: number) {
    return this.products.find(p => p.id === id);
  }

}