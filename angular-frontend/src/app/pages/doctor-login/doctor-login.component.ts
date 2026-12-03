
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-doctor-login',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './doctor-login.component.html',
  styleUrls: ['./doctor-login.component.css']
})
export class DoctorLoginComponent {

  email = '';
  password = '';
  errorMessage = '';
  successMessage = '';
  isLoading = false;

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  login() {

    this.errorMessage = '';
    this.successMessage = '';

    if (!this.email || !this.password) {
      this.errorMessage = 'Please enter both email and password.';
      return;
    }

    this.isLoading = true;

    this.authService.doctorLogin(this.email, this.password)
      .pipe(
        finalize(() => {
          this.isLoading = false;
        })
      )
      .subscribe({

        next: (response) => {

          console.log('Doctor login response:', response);

          // Check whether JWT token was received
          if (!response.token) {
            this.errorMessage = 'Login successful, but JWT token was not received.';
            return;
          }

          // Store doctor details
          this.authService.setDoctorId(response.id);
          this.authService.setDoctorName(response.name);

          // Store JWT token
          this.authService.setToken(response.token);

          this.successMessage =
            'Doctor login successful! Welcome ' + response.name;

          // Navigate to doctor schedule
          this.router.navigate(['/doctor-schedule']);

        },

        error: (error) => {

          console.error('Doctor login error:', error);

          this.errorMessage =
            error.error?.message ||
            'Doctor login failed. Please try again.';

        }

      });
  }
}
