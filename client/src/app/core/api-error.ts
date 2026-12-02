import { HttpErrorResponse } from '@angular/common/http';

/**
 * Subset of an RFC 9457 "Problem Details" response returned by the API.
 */
export interface ProblemDetails {
  title?: string;
  detail?: string;
  status?: number;
  /** Validation errors keyed by field name (present on 400 responses). */
  errors?: Record<string, string[]>;
}

/**
 * Converts an HTTP error into a single, user-friendly message.
 *
 * The API returns ProblemDetails for every error, so its `detail`, `errors`
 * and `title` fields are used (in that order). Network failures and
 * unexpected responses fall back to generic messages.
 *
 * @param error Error emitted by `HttpClient`.
 * @returns Message that can be displayed to the user.
 */
export function toErrorMessage(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) {
    return 'An unexpected error occurred.';
  }

  // Status 0 means the request never reached the server (API down, CORS, offline).
  if (error.status === 0) {
    return 'Cannot connect to the server. Please try again later.';
  }

  const problem = error.error as ProblemDetails | null;

  if (problem?.detail) {
    return problem.detail;
  }

  if (problem?.errors) {
    return Object.values(problem.errors).flat().join(' ');
  }

  return problem?.title ?? `Request failed with status ${error.status}.`;
}
