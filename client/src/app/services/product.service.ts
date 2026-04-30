import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { catchError, delay, map, Observable, of, timeout } from 'rxjs';
import { Product } from '../models/product.model';

@Injectable({
  providedIn: 'root',
})
export class ProductService {
  private readonly apiUrl = '/api/products';

  private readonly mockProducts: Product[] = [
    {
      id: 1,
      name: 'Classic Leather Tote',
      description: 'Premium leather tote bag with room for your laptop, wallet, and everyday essentials.',
      category: 'Bags',
      price: 129.99,
      imageUrl: 'https://images.unsplash.com/photo-1512436991641-6745cdb1723f?auto=format&fit=crop&w=900&q=80',
      rating: 4.7,
      stock: 18,
    },
    {
      id: 2,
      name: 'Wireless Noise-Cancelling Headphones',
      description: 'Comfortable wireless headphones with active noise cancellation and long battery life.',
      category: 'Electronics',
      price: 199.99,
      imageUrl: 'https://images.unsplash.com/photo-1512314889357-e157c22f938d?auto=format&fit=crop&w=900&q=80',
      rating: 4.8,
      stock: 26,
    },
    {
      id: 3,
      name: 'Smart Fitness Watch',
      description: 'Track workouts, sleep, and notifications with a sleek smartwatch designed for every day.',
      category: 'Wearables',
      price: 159.99,
      imageUrl: 'https://images.unsplash.com/photo-1516574187841-cb9cc2ca948b?auto=format&fit=crop&w=900&q=80',
      rating: 4.5,
      stock: 34,
    },
    {
      id: 4,
      name: 'Organic Cotton Tee Pack',
      description: 'Comfortable organic cotton tees with a modern fit and soft feel.',
      category: 'Apparel',
      price: 39.99,
      imageUrl: 'https://images.unsplash.com/photo-1521334884684-d80222895322?auto=format&fit=crop&w=900&q=80',
      rating: 4.6,
      stock: 50,
    },
  ];

  constructor(private readonly http: HttpClient) {}

  getProducts(): Observable<Product[]> {
    return this.http.get<Product[]>(this.apiUrl).pipe(
      timeout(2000),
      catchError(() => of(this.mockProducts).pipe(delay(0)))
    );
  }

  getProduct(id: number): Observable<Product | undefined> {
    return this.http.get<Product>(`${this.apiUrl}/${id}`).pipe(
      timeout(2000),
      catchError(() => of(this.mockProducts.find((product) => product.id === id)).pipe(delay(0)))
    );
  }

  getFeaturedProducts(): Observable<Product[]> {
    return this.getProducts().pipe(
      map((products) => products.slice(0, 4))
    );
  }
}
