import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { UserLoginRequest, UserResponse } from '../models/user';

@Injectable({
    providedIn: 'root'
})
export class AuthService {

    private apiUrl = 'https://localhost:7190/api/Auth';

    constructor(private http: HttpClient) { }

    login(data: UserLoginRequest): Observable<UserResponse> {
        return this.http.post<UserResponse>(`${this.apiUrl}/login`, data).pipe(
            tap((res: UserResponse) => {
                if (res.accessToken) {
                    localStorage.setItem('accessToken', res.accessToken);
                }
                if (res.refreshToken) {
                    localStorage.setItem('refreshToken', res.refreshToken);
                }
            })
        );
    }

    logout() {
        localStorage.removeItem('accessToken');
        localStorage.removeItem('refreshToken');
    }

    isLoggedIn(): boolean {
        return !!localStorage.getItem('accessToken');
    }
}
