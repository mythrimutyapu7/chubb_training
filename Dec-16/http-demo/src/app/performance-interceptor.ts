import {
  HttpInterceptorFn,
  HttpResponse
} from '@angular/common/http';

import { tap } from 'rxjs';

export const performanceInterceptor: HttpInterceptorFn = (req, next) => {

  const startTime = Date.now();

  return next(req).pipe(

    tap(event => {

      if (event instanceof HttpResponse) {

        const endTime = Date.now();

        const executionTime = endTime - startTime;

        console.log(
          `${req.method} ${req.url} completed in ${executionTime} ms`
        );

      }

    })

  );

};