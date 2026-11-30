import { HttpClient } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { AuthServiceService } from '../../services/auth-service.service';
import { LeaveService } from '../../services/leave.service';

@Component({
  selector: 'app-approval',
  standalone: true,
  imports: [],
  templateUrl: './approval.component.html',
  styleUrl: './approval.component.css'
})
export class ApprovalComponent {
  http = inject(HttpClient);
  authSvc = inject(AuthServiceService);
  leaveRequestSvc = inject(LeaveService); 

  NameLeaveRequests: any = [];



}
