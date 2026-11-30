import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private apiUrl = 'http://localhost:5246/api/Auth';

  constructor(private http: HttpClient) { }

  login(email: string, password: string) {
    return this.http.post<any>(
      `${this.apiUrl}/login`,
      { email, password }
    );
  }

  setPatientId(patientId: number) {
    localStorage.setItem('patientId', patientId.toString());
  }

  getPatientId() {
    return localStorage.getItem('patientId');
  }

  logout() {
    localStorage.removeItem('patientId');
  }
}