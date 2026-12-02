import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Observable, of, throwError } from 'rxjs';

import { CreateProductRequest, Product } from '../product.model';
import { ProductService } from '../product.service';
import { ProductsPage } from './products-page';

/**
 * Hand-written fake of ProductService. Each test decides what the "API" returns
 * by replacing `getAll` / `create`, without any HTTP involved.
 */
class FakeProductService {
  getAll: () => Observable<Product[]> = () => of([]);
  create: (request: CreateProductRequest) => Observable<Product> = (request) =>
    of({ id: 'new-id', ...request });
}

describe('ProductsPage', () => {
  let fixture: ComponentFixture<ProductsPage>;
  let fakeService: FakeProductService;

  const existing: Product = { id: '1', code: 'TV-1', name: 'OLED TV', price: 4999.99 };

  async function createComponent(): Promise<HTMLElement> {
    fixture = TestBed.createComponent(ProductsPage);
    await fixture.whenStable();
    return fixture.nativeElement as HTMLElement;
  }

  /** Fills in the form fields and clicks "Add product". */
  async function submitForm(
    element: HTMLElement,
    code: string,
    name: string,
    price: string,
  ): Promise<void> {
    const setValue = (testId: string, value: string) => {
      const input = element.querySelector(`[data-testid="${testId}"]`) as HTMLInputElement;
      input.value = value;
      input.dispatchEvent(new Event('input'));
    };

    setValue('code-input', code);
    setValue('name-input', name);
    setValue('price-input', price);
    (element.querySelector('[data-testid="submit-button"]') as HTMLButtonElement).click();
    await fixture.whenStable();
  }

  beforeEach(async () => {
    fakeService = new FakeProductService();

    await TestBed.configureTestingModule({
      imports: [ProductsPage],
      providers: [{ provide: ProductService, useValue: fakeService }],
    }).compileComponents();
  });

  it('loads and displays products on start', async () => {
    fakeService.getAll = () => of([existing]);

    const element = await createComponent();

    expect(element.querySelectorAll('[data-testid="product-row"]').length).toBe(1);
    expect(element.textContent).toContain('OLED TV');
  });

  it('shows an error message when loading fails', async () => {
    fakeService.getAll = () => throwError(() => new HttpErrorResponse({ status: 0 }));

    const element = await createComponent();

    expect(element.querySelector('[data-testid="load-error"]')?.textContent).toContain(
      'Cannot connect',
    );
  });

  it('adds the created product to the list after a successful submit', async () => {
    fakeService.getAll = () => of([existing]);
    const element = await createComponent();

    await submitForm(element, 'PH-1', 'Phone', '1200');

    const rows = element.querySelectorAll('[data-testid="product-row"]');
    expect(rows.length).toBe(2);
    expect(element.textContent).toContain('Phone');
  });

  it('shows the server error when the product cannot be created', async () => {
    fakeService.create = () =>
      throwError(
        () =>
          new HttpErrorResponse({
            status: 409,
            error: { title: 'Conflict', detail: "A product with code 'TV-1' already exists." },
          }),
      );
    const element = await createComponent();

    await submitForm(element, 'TV-1', 'Duplicate', '10');

    expect(element.querySelector('[data-testid="submit-error"]')?.textContent).toContain(
      'already exists',
    );
  });
});
