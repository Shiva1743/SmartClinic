import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { Router } from "@angular/router";
import { API_URL } from "../api.config";
import { tap } from "rxjs";

export interface AuthResponse {
    token: string;
    fullName: string;
    email: string;
    role: string;
}

@Injectable({providedIn: 'root'})

export class AuthService {
    private http = inject(HttpClient);
    private router = inject(Router);

    login(data: { email: string; password: string}){
        console.log("hii login called");
        
        return this.http.post<AuthResponse>(`${API_URL}/auth/login`,data).pipe(
            tap(res => {
                localStorage.setItem('token',res.token);
                localStorage.setItem('fullName',res.fullName);
                localStorage.setItem('role',res.role);
            })
        );
    }

    register(data : { fullName: string, email: string, password: string, phone: string}){
        return this.http.post(`${API_URL}/auth/register`,data);
    }

    logout(){
        localStorage.clear();
        this.router.navigate(['/login']);
    }

    goToDashboard(){
        const RolesData : Record<string,string> = {
            Admin: '/admin', Doctor: '/doctor', Patient: '/patient'
        };
        this.router.navigate([RolesData[this.role ?? ''] ?? '/login' ])
    }

    get role(){ 
        return localStorage.getItem('role');
    }
    get token(){ 
        return localStorage.getItem('token');
    }
    get fullName(){ 
        return localStorage.getItem('fullName') ?? '';
    }
    get isLoggedIn(){ 
        return !!this.token;
    }
}



