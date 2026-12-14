import { HttpInterceptorFn } from "@angular/common/http";
import { API_URL } from "../api.config";


export const jwtInterceptor : HttpInterceptorFn = (req , next) => {
    const token = localStorage.getItem('token');
    const isMyApi = req.url.startsWith(API_URL);
    // const publicUrls = ['/auth/login', '/auth/register'];
    // const isPublic = publicUrls.some(u => req.url.includes(u)); // is request has defined publicUrls ?

    if (token && isMyApi) {
        req = req.clone({setHeaders: { Authorization: `Bearer ${token}` }});
    }
    return next(req);
};


