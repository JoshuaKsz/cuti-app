import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AuthServiceService {
  http = inject(HttpClient);
  constructor() { }

  submitLogin(data: { username: string, password: string }) {
    console.log("submitLogin");

    return this.http.post(
      `${environment.apiUrl}/auth/login`,
      {
        username: data.username,
        password: data.password
      }
    );
  }

  setToken(token: string) {
    if (!token) {
      console.error('Cannot save an empty token!');
      return;
    }
    localStorage.setItem(
        'auth_token', token
      );

  }
    
  setUser(user: {
    fullName: string;
    id: string;
    role: number;
    username: string;
  }) {
    if (!user) {
      console.error('Cannot save an empty user data!');
      return;
    }

    localStorage.setItem('fullName', user.fullName);
    localStorage.setItem('id', user.id);
    localStorage.setItem('role', String(user.role));
    localStorage.setItem('username', user.username);
  }


  getToken(): string | null {
    return localStorage.getItem('auth_token');
  }

  getUsername(): string | null {
    return localStorage.getItem('username');
  }

  getRole(): string | null {
    return localStorage.getItem('role');
  }

  getFullName(): string | null {
    return localStorage.getItem('fullName');
  }

  clearToken() {
    localStorage.removeItem('auth_token');
    localStorage.removeItem('fullName');
    localStorage.removeItem('id');
    localStorage.removeItem('role')
    localStorage.removeItem('username');
  }
}
