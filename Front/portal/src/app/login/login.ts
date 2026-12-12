import { Component, inject, OnInit } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { LoginService } from '../services/login-service';
import { AuthService } from '../services/auth-service';
import { Router } from '@angular/router';

@Component({
  imports: [
    MatFormFieldModule, 
    MatIconModule,
    ReactiveFormsModule,
    MatButtonModule,
  ],
  selector: 'app-login',
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class Login {

  private loginService = inject(LoginService);
  private authService = inject(AuthService);
  private router = inject(Router);

  loginForm = new FormGroup({

    userId: new FormControl('', Validators.required),
    password: new FormControl('', Validators.required)
  });

  onSubmit() {
    console.log('submit');


    if (this.loginForm.invalid) {
      return;
    }

    const request = {
      userId: this.loginForm.value.userId,
      password: this.loginForm.value.password
    };

    this.loginService.login(request).subscribe({
      next: (res) => {
        this.authService.saveToken(res.token);
        console.log('JWT 저장 완료');
        this.router.navigate(['/home']);

      },
      error: (err) => {
        console.error(err)
      }
    })
  } 


}
