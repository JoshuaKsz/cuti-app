
export interface LeaveRequest {
  id: number;
  userId: number;
  startDate: string;
  endDate: string;
  reason: string;
  status: string;
  createdAt: string;
}

export interface LeaveRequestRequest {
  startDate: string;
  endDate: string;
  reason: string;
}



export interface NameLeaveRequest {
  id: number;
  userId: number;
  fullName: string;
  startDate: string;
  endDate: string;
  reason: string;
  status: string;
  createdAt: string;
}