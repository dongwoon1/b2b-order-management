import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class LoginService {

  private http = inject(HttpClient);

  login(request: any) {
      return this.http.post< {token: string} >(
        'https://localhost:7282/api/Login/login',
        request
      );
  }

}
  