import { Component, input, output } from '@angular/core';

@Component({
  selector: 'app-product-card',
  standalone: true,
  imports: [],
  templateUrl: './product-card.html',
  styleUrl: './product-card.css'
})
export class ProductCard {

  productName = input<string>('');
  price = input<number>(0);

  addToCart = output<string>();

  onAddToCart() {
    this.addToCart.emit(this.productName());
  }
}