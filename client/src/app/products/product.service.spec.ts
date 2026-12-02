import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { CreateProductRequest, Product } from './product.model';
import { ProductService } from './product.service';

describe('ProductService', () => {
  let service: ProductService;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });

    service = TestBed.inject(ProductService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    // Fails the test if any unexpected request was made.
    httpTesting.verify();
  });

  it('getAll() sends GET /api/products and returns the products', () => {
    const products: Product[] = [{ id: '1', code: 'TV-1', name: 'TV', price: 999.99 }];
    let result: Product[] | undefined;

    service.getAll().subscribe((value) => (result = value));

    const request = httpTesting.expectOne('/api/products');
    expect(request.request.method).toBe('GET');
    request.flush(products);

    expect(result).toEqual(products);
  });

  it('create() sends POST /api/products with the request body', () => {
    const payload: CreateProductRequest = { code: 'TV-1', name: 'TV', price: 999.99 };
    const created: Product = { id: '1', ...payload };
    let result: Product | undefined;

    service.create(payload).subscribe((value) => (result = value));

    const request = httpTesting.expectOne('/api/products');
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(payload);
    request.flush(created, { status: 201, statusText: 'Created' });

    expect(result).toEqual(created);
  });
});
