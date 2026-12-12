import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class LoginService {

  private http = inject(HttpClient);

  login(request: any) {
      return this.http.post< {token: string} >(
        `${environment.apiUrl}/api/Login/login`,
        request
      );
  }

}
  