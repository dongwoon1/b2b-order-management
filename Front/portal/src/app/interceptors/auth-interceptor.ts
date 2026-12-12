import { HttpInterceptorFn } from '@angular/common/http';
import { AuthService } from '../services/auth-service';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';

export const authInterceptor: HttpInterceptorFn = (req, next) => {

  const authService = inject(AuthService);
  const router = inject(Router);
  const token = authService.getToken();

  if (token && req.url.startsWith('https://localhost:7282/')) {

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
