import { HttpInterceptorFn } from '@angular/common/http';
import { environment } from '../../environments/environment';

export const apiInterceptor: HttpInterceptorFn = (request, next) => {
  const isApiRequest = request.url.startsWith('/api/');
  const token = typeof localStorage !== 'undefined' ? localStorage.getItem('trinetra_access_token') : null;

  const apiRequest = isApiRequest
    ? request.clone({
        url: `${environment.apiBaseUrl}${request.url}`,
        setHeaders: token ? { Authorization: `Bearer ${token}` } : {}
      })
    : request;

  return next(apiRequest);
};

