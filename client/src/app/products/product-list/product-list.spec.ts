import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Product } from '../product.model';
import { ProductList } from './product-list';

describe('ProductList', () => {
  let fixture: ComponentFixture<ProductList>;

  async function render(products: Product[]): Promise<HTMLElement> {
    fixture.componentRef.setInput('products', products);
    await fixture.whenStable();
    return fixture.nativeElement as HTMLElement;
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({ imports: [ProductList] }).compileComponents();
    fixture = TestBed.createComponent(ProductList);
  });

  it('shows the empty state when there are no products', async () => {
    const element = await render([]);

    expect(element.querySelector('[data-testid="empty-state"]')).not.toBeNull();
    expect(element.querySelector('[data-testid="product-table"]')).toBeNull();
  });

  it('renders one row per product with formatted price', async () => {
    const element = await render([
      { id: '1', code: 'TV-1', name: 'OLED TV', price: 4999.9 },
      { id: '2', code: 'PH-1', name: 'Phone', price: 1200 },
    ]);

    const rows = element.querySelectorAll('[data-testid="product-row"]');
    expect(rows.length).toBe(2);
    expect(rows[0].textContent).toContain('TV-1');
    expect(rows[0].textContent).toContain('OLED TV');
    expect(rows[0].textContent).toContain('PLN');
    expect(rows[0].textContent).toContain('4,999.90');
  });
});
