import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

/**
 * Validates that a numeric value has no more than the given number of decimal places.
 * Empty values are ignored (combine with `Validators.required` if needed).
 *
 * @param maxDecimals Maximum number of digits after the decimal point.
 * @returns Validator returning `{ maxDecimals: { max, actual } }` when invalid.
 */
export function maxDecimalPlaces(maxDecimals: number): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;
    if (value === null || value === undefined || value === '') {
      return null;
    }

    const decimals = String(value).split('.')[1]?.length ?? 0;
    return decimals > maxDecimals ? { maxDecimals: { max: maxDecimals, actual: decimals } } : null;
  };
}
