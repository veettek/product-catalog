import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  inject,
  signal,
  viewChild,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSnackBar } from '@angular/material/snack-bar';
import { finalize } from 'rxjs';

import { toErrorMessage } from '../../core/api-error';
import { ProductForm } from '../product-form/product-form';
import { ProductList } from '../product-list/product-list';
import { CreateProductRequest, Product } from '../product.model';
import { ProductService } from '../product.service';

/**
 * Container ("smart") component for the product catalog page.
 *
 * Owns the page state (products, loading and error flags) as signals,
 * talks to `ProductService`, and passes data down to the presentational
 * `ProductForm` and `ProductList` components.
 */
@Component({
  selector: 'app-products-page',
  imports: [ProductForm, ProductList, MatButtonModule, MatProgressBarModule],
  templateUrl: './products-page.html',
  styleUrl: './products-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProductsPage {
  private readonly productService = inject(ProductService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly destroyRef = inject(DestroyRef);
  private readonly productForm = viewChild.required(ProductForm);

  protected readonly products = signal<Product[]>([]);
  protected readonly loading = signal(false);
  protected readonly loadError = signal<string | null>(null);
  protected readonly saving = signal(false);
  protected readonly saveError = signal<string | null>(null);

  constructor() {
    this.loadProducts();
  }

  /**
   * Loads the product list from the API.
   */
  protected loadProducts(): void {
    this.loading.set(true);
    this.loadError.set(null);

    this.productService
      .getAll()
      .pipe(
        finalize(() => this.loading.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (products) => this.products.set(products),
        error: (error: unknown) => this.loadError.set(toErrorMessage(error)),
      });
  }

  /**
   * Sends a new product to the API. On success the product is inserted into the list
   * (no need to reload everything) and the form is cleared.
   *
   * @param request Validated data emitted by the form.
   */
  protected createProduct(request: CreateProductRequest): void {
    this.saving.set(true);
    this.saveError.set(null);

    this.productService
      .create(request)
      .pipe(
        finalize(() => this.saving.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (created) => {
          // Keep the same order as the API (by name), so a page reload does not reshuffle rows.
          this.products.update((products) =>
            [...products, created].sort((a, b) => a.name.localeCompare(b.name)),
          );
          this.productForm().reset();
          this.snackBar.open(`Product "${created.name}" has been added.`, 'OK', { duration: 3000 });
        },
        error: (error: unknown) => this.saveError.set(toErrorMessage(error)),
      });
  }
}
