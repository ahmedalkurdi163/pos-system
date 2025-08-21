import { Routes } from '@angular/router';
import { LoginComponent } from './login/login.component';
import { App } from './app';


export const routes: Routes = [
    { path: '', redirectTo: 'login', pathMatch: 'full' },
    { path: 'login', component: LoginComponent },
    { path: 'app', component: App }
];
