// import { Component, OnInit } from '@angular/core';
// import { ApiService } from './services/api';
// import { HttpClientModule } from '@angular/common/http';
// import { CommonModule } from '@angular/common';

// @Component({
//   standalone: true,
//   imports: [HttpClientModule, CommonModule],
//   selector: 'app-root',
//   template: `
//     <div *ngIf="items && items.length > 0">
//       <h2>بيانات من الـ API</h2>
//       <ul>
//         <li *ngFor="let item of items">
//           {{ item.name }} - السعر: {{ item.price }}
//         </li>
//       </ul>
//     </div>
//     <div *ngIf="items && items.length === 0">
//       لا توجد بيانات حالياً.
//     </div>
//   `
// })
// export class App implements OnInit {
//   items: any[] = [];

//   constructor(private api: ApiService) { }

//   ngOnInit() {
//     this.api.getData().subscribe({
//       next: res => {
//         this.items = res;
//       },
//       error: err => {
//         console.error('حدث خطأ أثناء جلب البيانات', err);
//       }
//     });
//   }
// }
import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  standalone: true,
  selector: 'app-root',
  imports: [RouterOutlet],
  template: `
    <router-outlet></router-outlet>
  `
})
export class App { }
