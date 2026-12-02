import { ChangeDetectionStrategy, Component } from '@angular/core';
import { MatToolbarModule } from '@angular/material/toolbar';

import { ProductsPage } from './products/products-page/products-page';

/**
 * Root component: application shell with a toolbar and the product catalog page.
 */
@Component({
  selector: 'app-root',
  imports: [MatToolbarModule, ProductsPage],
  template: `
    <mat-toolbar color="primary">Product Catalog</mat-toolbar>
    <main>
      <app-products-page />
    </main>
  `,
  styles: `
    main {
      max-width: 1200px;
      margin: 0 auto;
      padding: 24px 16px;
    }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App {}
