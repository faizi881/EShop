import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription, switchMap } from 'rxjs';
import { CartService } from '../services/cart.service';
import { Product } from '../models/product.model';
import { ProductService } from '../services/product.service';

@Component({
  standalone: true,
  imports: [CommonModule, FormsModule],
  selector: 'app-product-detail',
  templateUrl: './product-detail.html',
  styleUrls: ['./product-detail.less'],
})
export class ProductDetailComponent implements OnInit, OnDestroy {
  product?: Product;
  quantity = 1;
  private subscription?: Subscription;

  constructor(
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly productService: ProductService,
    private readonly cartService: CartService,
    private readonly cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.subscription = this.route.params
      .pipe(
        switchMap((params) => this.productService.getProduct(Number(params['id'])))
      )
      .subscribe((product) => {
        if (!product) {
          this.router.navigate(['/products']);
          return;
        }
        this.product = product;
        this.cdr.markForCheck();
      });
  }

  ngOnDestroy(): void {
    this.subscription?.unsubscribe();
  }

  addToCart(): void {
    if (!this.product) {
      return;
    }

    this.cartService.addToCart(this.product, this.quantity);
  }
}
