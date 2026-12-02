import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreateProductRequest } from '../product.model';
import { ProductForm } from './product-form';

describe('ProductForm', () => {
  let fixture: ComponentFixture<ProductForm>;
  let component: ProductForm;
  let emitted: CreateProductRequest[];

  /** Clicks the submit button and lets Angular render the result. */
  async function submit(): Promise<void> {
    const button = fixture.nativeElement.querySelector(
      '[data-testid="submit-button"]',
    ) as HTMLButtonElement;
    button.click();
    await fixture.whenStable();
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({ imports: [ProductForm] }).compileComponents();

    fixture = TestBed.createComponent(ProductForm);
    component = fixture.componentInstance;
    emitted = [];
    component.create.subscribe((request) => emitted.push(request));
    await fixture.whenStable();
  });

  it('does not emit and shows errors when the form is empty', async () => {
    await submit();

    expect(emitted).toEqual([]);
    expect(component.form.controls.code.touched).toBe(true);
    expect(fixture.nativeElement.textContent).toContain('Code is required.');
  });

  it('emits the request with a trimmed name when the form is valid', async () => {
    component.form.setValue({ code: 'TV-1', name: '  OLED TV ', price: 999.99 });

    await submit();

    expect(emitted).toEqual([{ code: 'TV-1', name: 'OLED TV', price: 999.99 }]);
  });

  it.each([
    ['code', 'TV 1', 'pattern'],
    ['code', 'A'.repeat(21), 'maxlength'],
    ['price', 0, 'min'],
    ['price', 1.999, 'maxDecimals'],
  ] as const)('marks %s="%s" as invalid (%s)', (field, value, errorKey) => {
    const control = component.form.get(field)!;

    control.setValue(value);

    expect(control.hasError(errorKey)).toBe(true);
  });

  it('displays the server error passed through the input', async () => {
    fixture.componentRef.setInput('submitError', 'Code already exists.');
    await fixture.whenStable();

    const error = fixture.nativeElement.querySelector(
      '[data-testid="submit-error"]',
    ) as HTMLElement;
    expect(error.textContent).toContain('Code already exists.');
  });

  it('disables the submit button while saving', async () => {
    fixture.componentRef.setInput('saving', true);
    await fixture.whenStable();

    const button = fixture.nativeElement.querySelector(
      '[data-testid="submit-button"]',
    ) as HTMLButtonElement;
    expect(button.disabled).toBe(true);
  });

  it('reset() clears all values', async () => {
    component.form.setValue({ code: 'TV-1', name: 'TV', price: 10 });

    component.reset();
    await fixture.whenStable();

    expect(component.form.getRawValue()).toEqual({ code: '', name: '', price: null });
  });
});
