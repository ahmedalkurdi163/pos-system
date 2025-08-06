import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, FormsModule, NgForm, ReactiveFormsModule, Validators } from '@angular/forms';
import { LoginInfo } from './login-info';
import { filter } from 'rxjs';

@Component({
  selector: 'app-account',
  imports: [FormsModule, ReactiveFormsModule],
  templateUrl: './account.html',
  styleUrl: './account.css'
})
export class Account implements OnInit {
  loginInfo: LoginInfo = new LoginInfo();

  // handleSubmit(from: NgForm): void {
  //   console.log(from);
  //   this.loginInfo.email = from.value;
  //   console.log('Form submitted:', this.loginInfo);
  // }


  /**
   * reactive forms يحتاج استدعاء ReactiveFormsModule
   * وبالاسفل بالباني FormsBuilder حقن
   * ايضا FormGroup
   */

  loginForm!: FormGroup;
  constructor(private fb: FormBuilder) {

  }
  ngOnInit(): void {
    //الطريقة الثانية
    //هي صيغة ال Reactive form
    this.loginForm = this.fb.group({
      // email: '',
      // email: {value: 'asd@asd.com', disabled: true},
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(3)]],
      // password: '',
      rememberMe: ''
      // rememberMe: false

    });
    //الطريقة الاولى
    // this.loginForm = new FormGroup({
    //   email: new FormControl(),
    //   password: new FormControl(),
    //   rememberMe: new FormControl()
    // });

    //الاستماع على تغيرات في الفورم
    //الاستماع على حقل واحد
    this.loginForm.get('email')?.valueChanges.subscribe(value => console.log(value));
    //الاستماع على كل الفورم
    this.loginForm.valueChanges.subscribe(value => console.log(value));
  }
  handleSubmit(): void {
    console.log('Form submitted:', this.loginInfo);
  }


  //كتابة بيانات على الفورم الي عندي 
  fillData(): void {
    // this.loginForm.setValue({
    //   email: 'test@example.com',
    //   password: 'password123',
    //   rememberMe: true
    // });


    //تعديل او تغيير جزئي
    this.loginForm.patchValue({
      email: 'test@example.com',
      password: 'password123',
    });
  }
}
