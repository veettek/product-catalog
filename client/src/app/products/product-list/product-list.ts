import { DecimalPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';

import { Product } from '../product.model';

/**
 * Presentational component that renders a simple table of products.
 * It has no dependencies on services – data comes in through the `products` input.
 */
@Component({
  selector: 'app-product-list',
  imports: [DecimalPipe, MatCardModule, MatTableModule],
  templateUrl: './product-list.html',
  styleUrl: './product-list.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProductList {
  /** Products to display. */
  readonly products = input.required<Product[]>();

  /** Order of the table columns. */
  protected readonly displayedColumns = ['code', 'name', 'price'] as const;
}
