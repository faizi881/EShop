import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { RouterModule } from '@angular/router';
import { CartService } from '../services/cart.service';

@Component({
  standalone: true,
  imports: [CommonModule, RouterModule],
  selector: 'app-cart',
  templateUrl: './cart.html',
  styleUrls: ['./cart.less'],
})
export class CartComponent {
  constructor(public readonly cartService: CartService) {}

  updateQuantity(productId: number, value: string): void {
    const quantity = Number(value);
    this.cartService.updateQuantity(productId, quantity);
  }
}
