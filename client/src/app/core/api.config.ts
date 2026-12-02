import { InjectionToken } from '@angular/core';

/**
 * Base URL of the Product Catalog API.
 *
 * Defaults to a relative `/api` path. In development, requests are forwarded
 * to the ASP.NET Core backend by the Angular dev-server proxy (see `proxy.conf.json`),
 * so no absolute URL is hard-coded in the application.
 */
export const API_BASE_URL = new InjectionToken<string>('API_BASE_URL', {
  providedIn: 'root',
  factory: () => '/api',
});
