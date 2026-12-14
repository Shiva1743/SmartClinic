import { Routes } from '@angular/router';
import { LoginComponent } from './auth/login/login.component';
import { RegisterComponent } from './auth/register/register.component';
import { PatientDashboardComponent } from './patient/patient-dashboard/patient-dashboard.component';
import { authGuard } from './core/guards/auth.guard';
import { DoctorDashboardComponent } from './doctor/doctor-dashboard/doctor-dashboard.component';
import { AdminDashboardComponent } from './admin/admin-dashboard/admin-dashboard.component';
import { MainLayout } from './layout/main-layout/main-layout';

export const routes: Routes = [
    { path: '', redirectTo: 'login', pathMatch: 'full'},
    { path: 'login', component: LoginComponent},
    { path: 'register', component: RegisterComponent},
    { path:'', component:MainLayout,
        children:[
            { path: 'admin', component: AdminDashboardComponent, canActivate:[authGuard], data: {roles: ['Admin']} },
            { path: 'patient', component: PatientDashboardComponent, canActivate:[authGuard], data: {roles: ['Patient']} },
            { path: 'doctor', component: DoctorDashboardComponent, canActivate:[authGuard], data: {roles: ['Doctor']} },
        ]
    },
    { path: '**', redirectTo: 'login' }
];