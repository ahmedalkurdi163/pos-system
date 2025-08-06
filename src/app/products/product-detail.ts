import { Component, OnInit } from '@angular/core';
import { routes } from '../app.routes';
import { ActivatedRoute, Router } from '@angular/router';
import { ProductService } from './product.service';

@Component({
  selector: 'amzn-product-detail',
  imports: [],
  templateUrl: './product-detail.html',
  styleUrl: './product-detail.css'
})
export class ProductDetail implements OnInit {
  productId: string | null = '';

  constructor(
    private route: ActivatedRoute, //بتعطي معلومات عن ال route الحالي
    private productsService: ProductService,
    private router: Router
  ) {
    this.productId = this.route.snapshot.paramMap.get('id'); //بتعطيني ال id من ال route
    console.log('Product ID:', this.productId);

    this.route.paramMap.subscribe(p => console.log('Product ID from paramMap:', p.get('id')));
  }
  ngOnInit(): void {
    throw new Error('Method not implemented.');
  }
  goBack() {
    this.router.navigate(['/products']);
  }
}
