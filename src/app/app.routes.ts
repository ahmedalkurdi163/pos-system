import { Routes } from '@angular/router';
import { Welcome } from './welcome/welcome';
import { ProductListComponent } from './products/product-list.component';
import { ProductDetail } from './products/product-detail';
import { productDetailGuard } from './products/product-detail-guard';
import { LatestNews } from './news/latest-news';
import { NewsModule } from './news/news.module';
import { AboutUs } from './about-us/about-us';
import { Account } from './account/account';

export const routes: Routes = [
    { path: 'welcome', component: Welcome },
    { path: 'products', component: ProductListComponent },
    { path:'login', component: Account }, // Temporary route for login
    { path: 'about', loadComponent: () => import('./about-us/about-us').then(m => m.AboutUs) },
    { path: 'products/:id', component: ProductDetail, canActivate: [productDetailGuard] },
    { path: 'news', loadChildren: () => import('./news/news.module').then(m => m.NewsModule) },
    { path: '', component: Welcome }, // Default route
    { path: '**', component: Welcome },
];

//في ال roter الترتيب مهم اي ترتيب العمليات التي بالاعلى