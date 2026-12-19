import { HttpInterceptorFn } from '@angular/common/http';

export const authInterceptor: HttpInterceptorFn = (req, next) => {

  const token = localStorage.getItem('accessToken');

  const protectedRequest =
    req.url.startsWith('https://dummyjson.com/auth/') &&
    req.url !== 'https://dummyjson.com/auth/login';

  if (token && protectedRequest) {

    const authRequest = req.clone({

      setHeaders: {
        Authorization: `Bearer ${token}`
      }

    });

    return next(authRequest);

  }

  return next(req);
};