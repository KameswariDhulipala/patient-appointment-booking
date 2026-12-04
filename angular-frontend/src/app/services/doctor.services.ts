
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class DoctorService {

  private apiUrl = 'http://localhost:5246/api/doctor';

  constructor(private http: HttpClient) {}

  createDoctor(doctor: any): Observable<any> {
    return this.http.post<any>(
      `${this.apiUrl}/create`,
      doctor
    );
  }

  getAllDoctors(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }
}
