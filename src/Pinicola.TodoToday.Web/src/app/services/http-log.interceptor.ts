import { HttpInterceptorFn, HttpResponse, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { tap } from 'rxjs/operators';
import { NetworkStatusService } from './network-status.service';

export const httpLogInterceptor: HttpInterceptorFn = (req, next) => {
  const networkStatus = inject(NetworkStatusService);
  const requestId = Math.random().toString(36).substring(2, 9);

  networkStatus.startRequest(requestId, req.method, req.url);

  return next(req).pipe(
    tap({
      next: (event) => {
        if (event instanceof HttpResponse) {
          networkStatus.completeRequest(requestId, event.status);
        }
      },
      error: (err: HttpErrorResponse) => {
        networkStatus.failRequest(requestId, err.status);
      },
    }),
  );
};
