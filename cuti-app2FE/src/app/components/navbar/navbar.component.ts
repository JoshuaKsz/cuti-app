import { Component, inject, Input } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { AuthServiceService } from '../../services/auth-service.service';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.css'
})
export class NavbarComponent {
  @Input() username: string | null = '';
  @Input() fullName: string | null = 'Error fullName not found';

  authSvc = inject(AuthServiceService);
  router = inject(Router);

  ngOnInit() {
    this.fullName = this.authSvc.getFullName();
  }


  logout() {
    this.authSvc.clearToken();

    this.router.navigate(['/login']);
  }
}
