import { Service } from '@angular/core';
import { jwtDecode } from 'jwt-decode';

@Service()
export class AuthService {
  
  saveToken(token: string): void {
    sessionStorage.setItem('token', token);
  }

  getToken(): string | null {
    return sessionStorage.getItem('token');
  }

  removeToken(): void {
    sessionStorage.removeItem('token');
  }

  isLoggedIn(): boolean {
    const token = this.getToken();

    if (!token) {
      return false;
    }

    try {
      const decoded = jwtDecode(token);
      const currentTime = Date.now() / 1000;

      if (!decoded.exp || decoded.exp <= currentTime) {
        this.removeToken();
        return false;
      }

    return true;
    
    } catch {
      this.removeToken();
      return false;
    }
  }

}
