import { HttpClient } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { LeaveService } from '../../services/leave.service';
import { LeaveRequestRequest } from '../../models/leave-request.model';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-cuti-details',
  standalone: true,
  imports: [RouterLink, CommonModule, FormsModule],
  templateUrl: './cuti-details.component.html',
  styleUrl: './cuti-details.component.css'
})
export class CutiDetailsComponent {
  http = inject(HttpClient);
  leaveSvc = inject(LeaveService);
  router = inject(Router);

  fb = inject(FormBuilder);

  leaveRequestForm: LeaveRequestRequest = {
    startDate: '',
    endDate: '',
    reason: ''
  };

  saveLeaveRequest() 
  {
    const formValueStartDate = this.leaveRequestForm.startDate;
    const formValueEndDate = this.leaveRequestForm.endDate;
    const formValueReason = this.leaveRequestForm.reason;
    console.log(this.leaveRequestForm);
    console.log(formValueStartDate, formValueEndDate, formValueReason)

    const request: LeaveRequestRequest = {
      startDate: formValueStartDate,
      endDate: formValueEndDate,
      reason: formValueReason
    };
    
    this.leaveSvc.addLeaveRequest(
      {
        startDate: formValueStartDate,
        endDate: formValueEndDate,
        reason: formValueReason
      }
    ).subscribe(
      (response) => {
        console.log(response);
        this.router.navigate(['/home']);
      }
    );
    

    // this.leaveSvc.({
    //   username: formValue.username ?? "",
    //   password: formValue.password ?? ""
    // }).subscribe(
    //   (response: any) => {
    //     console.log(response);
    //     this.authSvc.setToken(response.token);
    //     this.authSvc.setUser(response.user);
    //     this.router.navigate(['/home']);
    //   }
    // );
  }
}
