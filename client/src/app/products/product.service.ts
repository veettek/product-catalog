import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { API_BASE_URL } from '../core/api.config';
import { CreateProductRequest, Product } from './product.model';

/**
 * Data-access service for the product catalog API.
 *
 * Components never use `HttpClient` directly; they depend on this service,
 * which keeps HTTP details in one place and makes components easy to test.
 */
@Injectable({ providedIn: 'root' })
export class ProductService {
  private readonly http = inject(HttpClient);
  private readonly productsUrl = `${inject(API_BASE_URL)}/products`;

  /**
   * Fetches all products from the catalog.
   */
  getAll(): Observable<Product[]> {
    return this.http.get<Product[]>(this.productsUrl);
  }

  /**
   * Adds a new product to the catalog.
   *
   * @param request Product data.
   * @returns The product created by the server (including its generated id).
   */
  create(request: CreateProductRequest): Observable<Product> {
    return this.http.post<Product>(this.productsUrl, request);
  }
}
