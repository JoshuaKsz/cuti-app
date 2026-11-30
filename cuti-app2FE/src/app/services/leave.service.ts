import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { LeaveRequestRequest } from '../models/leave-request.model';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class LeaveService {
  http = inject(HttpClient);

  private apiUrl = `${environment.apiUrl}/leave-requests`;
  

  addLeaveRequest(leaveRequest: LeaveRequestRequest): Observable<LeaveRequestRequest> {
    // console.log(leaveRequest);
    // console.log(this.apiUrl);
    return this.http.post<LeaveRequestRequest>(`${environment.apiUrl}/leave-requests`, leaveRequest);
  }


  getMyLeaveRequest(): Observable<LeaveRequestRequest[]> {
    return this.http.get<LeaveRequestRequest[]>(`${environment.apiUrl}/leave-requests/me`);
  }

  deleteMyLeaveRequest(id: number): Observable<void> {
    console.log("Running delete");
    return this.http.delete<void>(`${environment.apiUrl}/leave-requests/${id}`);
  }

  constructor() { }
}
