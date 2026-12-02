import { FormControl } from '@angular/forms';

import { maxDecimalPlaces } from './validators';

describe('maxDecimalPlaces', () => {
  const validator = maxDecimalPlaces(2);

  it.each([null, '', 10, 10.5, 10.99])('accepts %s', (value) => {
    expect(validator(new FormControl(value))).toBeNull();
  });

  it('rejects values with too many decimal places', () => {
    expect(validator(new FormControl(10.999))).toEqual({ maxDecimals: { max: 2, actual: 3 } });
  });
});
