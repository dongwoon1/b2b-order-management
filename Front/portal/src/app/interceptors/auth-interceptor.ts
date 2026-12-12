import { HttpInterceptorFn } from '@angular/common/http';
import { AuthService } from '../services/auth-service';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { environment } from '../../environments/environment';

export const authInterceptor: HttpInterceptorFn = (req, next) => {

  const authService = inject(AuthService);
  const router = inject(Router);
  const token = authService.getToken();

  if (token && req.url.startsWith(`${environment.apiUrl}/`)) {

    const authReq = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });

    return next(authReq).pipe(
      catchError((err) => {
        
        if (err.status === 401 
        && !req.url.endsWith('/api/Login/login')) {
          
          authService.removeToken();
          router.navigate(['/login']);

        }

        return throwError(() => err);
      })
    );
  }

  return next(req);
};
