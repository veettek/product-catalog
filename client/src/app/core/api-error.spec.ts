import { HttpErrorResponse } from '@angular/common/http';

import { toErrorMessage } from './api-error';

describe('toErrorMessage', () => {
  it('returns the ProblemDetails "detail" when present', () => {
    const error = new HttpErrorResponse({
      status: 409,
      error: { title: 'Conflict', detail: "A product with code 'TV-1' already exists." },
    });

    expect(toErrorMessage(error)).toBe("A product with code 'TV-1' already exists.");
  });

  it('joins validation errors when there is no "detail"', () => {
    const error = new HttpErrorResponse({
      status: 400,
      error: {
        title: 'Validation failed',
        errors: { Code: ['Code is required.'], Price: ['Price is too low.'] },
      },
    });

    expect(toErrorMessage(error)).toBe('Code is required. Price is too low.');
  });

  it('returns a connection message for network errors (status 0)', () => {
    const error = new HttpErrorResponse({ status: 0 });

    expect(toErrorMessage(error)).toContain('Cannot connect');
  });

  it('returns a generic message for non-HTTP errors', () => {
    expect(toErrorMessage(new Error('boom'))).toBe('An unexpected error occurred.');
  });
});
