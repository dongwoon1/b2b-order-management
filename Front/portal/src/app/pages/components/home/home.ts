import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { AuthService } from '../../../services/auth-service';
import { Router } from '@angular/router';
import { ɵInternalFormsSharedModule } from '@angular/forms';
import { Sidebar } from '../../../shared/components/sidebar/sidebar';

@Component({
  imports: [
    MatButtonModule, 
    ɵInternalFormsSharedModule, 
    Sidebar,
  ],
  selector: 'app-home',
  styleUrl: './home.css',
  templateUrl: './home.html',
})
export class Home {
  
  private authService = inject(AuthService);
  private router = inject(Router);

  logout(): void {
    this.authService.removeToken();
    this.router.navigate(['/login']);
  }

}
