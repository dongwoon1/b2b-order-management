import { Component, inject, OnInit } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { LoginService } from '../services/login-service';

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
        console.log(res);
      },
      error: (err) => {
        console.error(err)
      }
    })
  } 

}
