import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { Injector, inject } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';
import { ErrorMessageService } from '../services/error-message.service';

const SilentCodes = ['validation_failed'];

export const errorInterceptor: HttpInterceptorFn = (request, next) => {
  const injector = inject(Injector);

  return next(request).pipe(
    catchError((error: HttpErrorResponse) => {
      const auth = injector.get(AuthService);
      const toastr = injector.get(ToastrService);
      const messages = injector.get(ErrorMessageService);
      const code = messages.problem(error)?.code ?? '';
      const isLogin = request.url.endsWith('/auth/login');

      if (error.status === 401 && auth.isAuthenticated() && !isLogin) {
        auth.logout();
      }

      if (!SilentCodes.includes(code)) {
        toastr.error(messages.message(error));
      }

      return throwError(() => error);
    })
  );
};
