import { HttpInterceptorFn } from '@angular/common/http';


//1- نولد interceptor
//2- تسجيله الappconfig ضمن provideHttpClient
//من النوع HttpInterceptorFn متعلق فقط بال http
export const customHeaderInterceptor: HttpInterceptorFn = (req, next) => {
  console.log('a request has been made to api')

  localStorage.setItem('token', 'Bearer reer0121re321fe231fe21e1e2r3e');

  var token = localStorage.getItem('token');

  var newReq = req.clone({ setHeaders: { 'Authorization': `Bearer ${token}` } });
  return next(newReq);
};
