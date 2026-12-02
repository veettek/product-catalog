import { ChangeDetectionStrategy, Component, input, output, viewChild } from '@angular/core';
import {
  FormControl,
  FormGroup,
  FormGroupDirective,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';

import { CreateProductRequest, PRODUCT_RULES } from '../product.model';
import { maxDecimalPlaces } from '../validators';

/**
 * Presentational form for adding a product.
 *
 * The component only collects and validates user input and emits a ready request
 * via the `create` output. It does not call the API itself – the parent decides
 * what to do with the data, which keeps this component simple and reusable.
 */
@Component({
  selector: 'app-product-form',
  imports: [
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
  ],
  templateUrl: './product-form.html',
  styleUrl: './product-form.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProductForm {
  /** When true, the submit button is disabled and shows progress. */
  readonly saving = input(false);

  /** Error returned by the server for the last submission (e.g. duplicate code). */
  readonly submitError = input<string | null>(null);

  /** Emits a trimmed, valid request when the user submits the form. */
  readonly create = output<CreateProductRequest>();

  protected readonly rules = PRODUCT_RULES;

  /** Needed to fully reset the form, including its "submitted" state used by Material errors. */
  private readonly formDirective = viewChild.required(FormGroupDirective);

  /** Strongly typed reactive form. Validation rules mirror the API rules. */
  readonly form = new FormGroup({
    code: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.maxLength(PRODUCT_RULES.codeMaxLength),
        Validators.pattern(PRODUCT_RULES.codePattern),
      ],
    }),
    name: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(PRODUCT_RULES.nameMaxLength)],
    }),
    price: new FormControl<number | null>(null, {
      validators: [
        Validators.required,
        Validators.min(PRODUCT_RULES.minPrice),
        maxDecimalPlaces(PRODUCT_RULES.maxPriceDecimals),
      ],
    }),
  });

  /**
   * Validates the form and emits the request when it is valid.
   * When invalid, all controls are marked as touched so their errors become visible.
   */
  protected submit(): void {
    if (this.form.invalid || this.saving()) {
      this.form.markAllAsTouched();
      return;
    }

    const { code, name, price } = this.form.getRawValue();
    this.create.emit({ code: code.trim(), name: name.trim(), price: price! });
  }

  /**
   * Clears the form after a successful save.
   * `resetForm()` also clears the submitted flag, so no "required" errors are shown afterwards.
   */
  reset(): void {
    this.formDirective().resetForm();
  }
}
