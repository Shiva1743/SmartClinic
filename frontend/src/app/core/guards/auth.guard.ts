import { inject } from "@angular/core";
import { CanActivateFn, Router } from "@angular/router";
import { AuthService } from "../services/auth.service";

// login and role check
export const authGuard: CanActivateFn = (dataReq)=>{
    const auth = inject(AuthService);
    const router = inject(Router);
    if(!auth.isLoggedIn) return router.createUrlTree(['/login']);

    const allowed = dataReq.data['roles'] as string | undefined;
    if (allowed && !allowed.includes(auth.role ?? '')) {
        return router.createUrlTree(['/login']);
    }
    return true;
}