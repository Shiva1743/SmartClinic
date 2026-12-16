import { Component, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

interface MenuItem {
  label: string;
  icon: string;
  link: string;
}

@Component({
  imports: [RouterOutlet,RouterLink,RouterLinkActive],
  selector: 'app-main-layout',
  standalone: true,
  styleUrl: './main-layout.scss',
  templateUrl: './main-layout.html',
})
export class MainLayout {
  auth = inject(AuthService);
  collapsed = signal(false);

  toggle() {
    this.collapsed.update(v => !v); 
  }

   // Role pramane alag menu
  private menus: Record<string, MenuItem[]> = {
    Admin: [
      { label: 'Dashboard',    icon: '🏠', link: '/admin' },
      { label: 'Departments',      icon: '🩺', link: '/departments' },
      { label: 'Doctors',      icon: '🩺', link: '/admin/doctors' },
      { label: 'Patients',     icon: '🧑', link: '/admin/patients' },
    ],
    Doctor: [
      { label: 'Dashboard',    icon: '🏠', link: '/doctor' },
      { label: 'Appointments', icon: '📅', link: '/doctor/appointments' },
    ],
    Patient: [
      { label: 'Dashboard',    icon: '🏠', link: '/patient' },
      { label: 'Book Appointment', icon: '➕', link: '/patient/book' },
      { label: 'My History',   icon: '📋', link: '/patient/history' },
    ],
  };
  menu = this.menus[this.auth.role ?? ''] ?? [];
}
