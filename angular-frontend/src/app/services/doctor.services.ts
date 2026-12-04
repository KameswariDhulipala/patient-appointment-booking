import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
@Injectable({
  providedIn: 'root'
})
export class DoctorService {
  private apiUrl = 'http://localhost:5246/api/doctor';

  constructor(private http: HttpClient) {}
  createDoctor(doctor: any) {
    return this.http.post(`${this.apiUrl}/create`, doctor);
  }
}