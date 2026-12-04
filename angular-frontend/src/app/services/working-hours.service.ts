
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class WorkingHoursService {

  private apiUrl = 'http://localhost:5246/api/WorkingHours';

  constructor(private http: HttpClient) {}

  // Get working hours for a selected doctor
  getWorkingHours(doctorId: number): Observable<any[]> {
    return this.http.get<any[]>(
      `${this.apiUrl}/${doctorId}`
    );
  }

  // Save working hours for one day
  saveWorkingHours(workingHours: any): Observable<any> {
    return this.http.post<any>(
      this.apiUrl,
      workingHours
    );
  }

  // Mark a particular day as closed
  markDayAsClosed(
    doctorId: number,
    dayOfWeek: string
  ): Observable<any> {
    return this.http.put<any>(
      `${this.apiUrl}/${doctorId}/${dayOfWeek}`,
      {}
    );
  }
}
