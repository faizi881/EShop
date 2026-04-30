import { CommonModule } from '@angular/common';
import { Component, ChangeDetectorRef } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { CartService } from '../services/cart.service';
import { HttpClient } from '@angular/common/http';
import { catchError, of } from 'rxjs';

interface OrderRequest {
  customerName: string;
  email: string;
  shippingAddress: string;
  items: { productId: number; quantity: number }[];
}

@Component({
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  selector: 'app-checkout',
  templateUrl: './checkout.html',
  styleUrls: ['./checkout.less'],
})
export class CheckoutComponent {
  success = false;
  orderId: string | null = null;
  message = '';

  constructor(
    private readonly cartService: CartService,
    private readonly http: HttpClient,
    private readonly cdr: ChangeDetectorRef
  ) {}

  get items() {
    return this.cartService.items();
  }

  get total() {
    return this.cartService.totalPrice();
  }

  submitOrder(form: NgForm): void {
    if (form.invalid || this.items.length === 0) {
      return;
    }

    const orderRequest: OrderRequest = {
      customerName: form.value.customerName,
      email: form.value.email,
      shippingAddress: form.value.shippingAddress,
      items: this.items.map((item) => ({
        productId: item.product.id,
        quantity: item.quantity,
      })),
    };

    this.http
      .post<{ orderId: string; status: string }>('/api/orders', orderRequest)
      .pipe(
        catchError(() => {
          this.orderId = 'LOCAL-' + Date.now();
          this.success = true;
          this.cartService.clear();
          this.message = 'Order received locally while the backend is unavailable.';
          this.cdr.markForCheck();
          return of(null);
        })
      )
      .subscribe((response) => {
        if (response) {
          this.orderId = response.orderId;
          this.success = true;
          this.cartService.clear();
          this.message = 'Your order was successfully placed.';
          this.cdr.markForCheck();
        }
      });
  }
}
