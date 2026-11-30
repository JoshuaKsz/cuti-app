import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-home-card',
  standalone: true,
  imports: [RouterLink, CommonModule, FormsModule],
  templateUrl: './home-card.component.html',
  styleUrl: './home-card.component.css'
})
export class HomeCardComponent {

  @Input() myLeaveRequests: any = [];

  @Output() cancel = new EventEmitter<any>();



  cutiDetailRouteLink()
  {

  }
}
