
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private patientApiUrl = 'http://localhost:5246/api/Auth';
  private doctorApiUrl = 'http://localhost:5246/api/Doctor';

  constructor(private http: HttpClient) { }

  // PATIENT LOGIN
  login(email: string, password: string) {
    return this.http.post<any>(
      `${this.patientApiUrl}/login`,
      { email, password }
    ).pipe(
      tap((response) => {
        this.setPatientId(response.patientId);
        this.setToken(response.token);
      })
    );
  }

  // DOCTOR LOGIN
  doctorLogin(email: string, password: string) {
    return this.http.post<any>(
      `${this.doctorApiUrl}/doctor-login`,
      { email, password }
    );
  }

  // STORE PATIENT ID
  setPatientId(patientId: number) {
    localStorage.setItem('patientId', patientId.toString());
  }

  // GET PATIENT ID
  getPatientId(): string | null {
    return localStorage.getItem('patientId');
  }

  // GET CURRENT PATIENT ID
  getCurrentPatientId(): number | null {
    const patientId = this.getPatientId();

    return patientId ? Number(patientId) : null;
  }

  // STORE DOCTOR ID
  setDoctorId(doctorId: number) {
    localStorage.setItem('doctorId', doctorId.toString());
  }

  // GET DOCTOR ID
  getDoctorId(): string | null {
    return localStorage.getItem('doctorId');
  }

  // STORE DOCTOR NAME
  setDoctorName(name: string) {
    localStorage.setItem('doctorName', name);
  }

  // GET DOCTOR NAME
  getDoctorName(): string | null {
    return localStorage.getItem('doctorName');
  }

  // STORE JWT TOKEN
  setToken(token: string) {
    localStorage.setItem('token', token);
  }

  // GET JWT TOKEN
  getToken(): string | null {
    return localStorage.getItem('token');
  }

  // CHECK DOCTOR LOGIN
  isDoctorLoggedIn(): boolean {
    return !!this.getToken();
  }

  // LOGOUT
  logout() {
    localStorage.removeItem('patientId');
    localStorage.removeItem('doctorId');
    localStorage.removeItem('doctorName');
    localStorage.removeItem('token');
  }
}
