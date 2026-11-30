import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthServiceService } from '../../services/auth-service.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  router = inject(Router);
  authSvc = inject(AuthServiceService);

  fb = inject(FormBuilder);

  loginForm = this.fb.group({
    username: ["", [
      Validators.required
    ]],
    password: ["",
      [Validators.required]
    ]
  });

  onLoginHandler() {
    const formValue = this.loginForm.value;

    this.authSvc.submitLogin({
      username: formValue.username ?? "",
      password: formValue.password ?? ""
    }).subscribe(
      (response: any) => {
        console.log(response);
        this.authSvc.setToken(response.token);
        this.authSvc.setUser(response.user);
        this.router.navigate(['/home']);
      }
    );

  }
}
