import { Component } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../services/auth.service';
import { CommonModule } from '@angular/common';

@Component({
    selector: 'app-login',
    standalone: true,
    templateUrl: './login.component.html',
    imports: [CommonModule, ReactiveFormsModule, FormsModule, CommonModule],
})
export class LoginComponent {
    loginForm: FormGroup;
    errorMessage: string = '';

    constructor(private fb: FormBuilder, private authService: AuthService) {
        this.loginForm = this.fb.group({
            email: ['', [Validators.required, Validators.email]],
            password: ['', Validators.required]
        });
    }

    onSubmit() {
        if (this.loginForm.valid) {
            this.authService.login(this.loginForm.value).subscribe({
                next: res => {
                    console.log('نجاح تسجيل الدخول', res);
                    // إعادة توجيه المستخدم إلى صفحة أخرى
                },
                error: err => {
                    this.errorMessage = 'خطأ في تسجيل الدخول. تأكد من البريد وكلمة المرور.';
                    console.error(err);
                }
            });
        }
    }
}
