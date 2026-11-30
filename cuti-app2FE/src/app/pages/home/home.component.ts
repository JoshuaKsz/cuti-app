import { Component, inject, OnInit } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { LeaveService } from '../../services/leave.service';
import { FormsModule } from '@angular/forms';
import { LeaveRequest } from '../../models/leave-request.model';
import { CommonModule } from '@angular/common';
import { HomeCardComponent } from '../../components/home-card/home-card.component';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [RouterLink, CommonModule, FormsModule, HomeCardComponent],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css'
})
export class HomeComponent implements OnInit {
  router = inject(Router);
  

  myLeaveRequests: any = [];
  isLoadingMyLeaveRequest = false;
  leaveRequestSvc = inject(LeaveService);
  
  errorMessage = ''
  
  ngOnInit(): void {
    this.loadMyLeaveRequest();
  }

  loadMyLeaveRequest() {
    this.isLoadingMyLeaveRequest = true;
    this.leaveRequestSvc.getMyLeaveRequest().subscribe({
      next: (response) => {
        console.log(response);
        this.myLeaveRequests = response ?? [];
        // this.brands = response ?? [];
        this.isLoadingMyLeaveRequest = false;
      },
      error: (error) => {
        console.error(error);
        this.myLeaveRequests = [];
        this.isLoadingMyLeaveRequest = false;
      }
    });
  }

  cutiDetailRouteLink()
  {
    this.router.navigate(['/cuti-details'])
  }

  cancelLeaveRequest(event: any) 
  {
    console.log(event);
    this.leaveRequestSvc.deleteMyLeaveRequest(event.id).subscribe({
      next: () => {
        this.errorMessage = '';
        console.log("berhasil dihapus");
        this.loadMyLeaveRequest();
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'Gagal membatalkan.';
        console.log("gagal menghapus");
      }
    })
  }
}
