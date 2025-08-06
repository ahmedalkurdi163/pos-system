import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LatestNews } from './latest-news';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';



@NgModule({
  declarations: [
    LatestNews
  ],
  imports: [
    CommonModule,
    FormsModule,
    RouterModule.forChild([{ path: '', component: LatestNews }]) // هذا هو ال lazy loading
  ],
  exports: [
    //لكي يتمكن المكونات الأخرى من استخدام LatestNews هي انا بعرفا بايدي ما بتجي جاهزة
    LatestNews
  ],
})
export class NewsModule { }
