import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { CartService } from '../../services/cart.service';

@Component({
  selector: 'app-header',
  standalone: false,
  templateUrl: './header.html',
  styleUrl: './header.less',
})
export class Header {
  searchQuery = '';
  showUserMenu = false;

  get itemCount() {
    return this.cartService.itemCount;
  }

  constructor(
    private readonly cartService: CartService,
    private readonly router: Router
  ) {}

  isActive(route: string): boolean {
    return this.router.url === route;
  }

  onSearch(): void {
    if (this.searchQuery.trim()) {
      this.router.navigate(['/products'], {
        queryParams: { search: this.searchQuery.trim() }
      });
    }
  }

  toggleUserMenu(): void {
    this.showUserMenu = !this.showUserMenu;
  }
}

