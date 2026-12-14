import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [RouterLink, ReactiveFormsModule, FormsModule, CommonModule],
  styleUrl: './login.component.scss',
  templateUrl: './login.component.html',
})

export class LoginComponent {
  // export class LoginComponent implements OnInit{
  private auth = inject(AuthService);
  private fb = inject(FormBuilder);
  error = signal('');
  loading = signal(false);
  // ngOnInit(): void {
  //   this.setLoginFormData();
  // }
  loginForm = this.fb.nonNullable.group({
    id: [0],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]],
    remember: [false],
  });

  loginSubmit() {
    if (this.loginForm.invalid) { this.loginForm.markAllAsTouched(); return; }
    this.loading.set(true);
    this.error.set('');
    // this.cdr.markForCheck(); // tell html to check once

    this.auth.login(this.loginForm.getRawValue()).subscribe({
      next: () => this.auth.goToDashboard(),
      error: err => {
        this.loading.set(false);
        this.error.set(err.error?.message ?? "Login Failed");

        if (err.status === 0) {
          this.error.set("Can't reach server");
        } else if (err.status === 400 && err.error.errors) {
          const all = Object.values(err.error.errors).flat() as string[];
          this.error.set(all.join(", "));
        } else {
          // 401 etc : { message: " Invalid email or password "}
          this.error.set(err.error?.message ?? "Login Failed");
        }
      }
    });
  }
}
