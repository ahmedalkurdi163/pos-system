import { Component, OnInit } from '@angular/core';
import { RouterModule, RouterOutlet } from '@angular/router';
import { ProductListComponent } from './products/product-list.component';
import { combineLatest, combineLatestWith, delay, filter, forkJoin, from, interval, map, Observable, of, range, take, timer } from 'rxjs';
import { TranslateModule, TranslateService } from '@ngx-translate/core';

@Component({
  selector: 'amzn-root',
  imports: [RouterOutlet, ProductListComponent, RouterModule, TranslateModule],
  // templateUrl: './app.html',
  // template: //`<amzn-products></amzn-products>`,
  template:
    `<nav class="navbar navbar-expand-lg navbar-light bg-light">
      <a class="navbar-brand" href="#">Amazon</a>
      <ul class="nav">
        <li><a class="nav-link" [routerLink]="['welcome']">Home</a></li>
        <li><a class="nav-link" [routerLink]="['products']">Products</a></li>
        <li><a class="nav-link" [routerLink]="['news']">News</a></li>
        <li><a class="nav-link" [routerLink]="['about']">About Us</a></li>
        <li><a class="nav-link" (click)="changeLang('en')">English</a></li>
        <li><a class="nav-link" (click)="changeLang('ar')">Arabic</a></li>
      </ul>
      </nav>
      <div class="container"> 
      <p>{{'WELCOME' | translate}}</p>
      <router-outlet></router-outlet> 
          </div>
      `,
  styleUrl: './app.css'
})
export class App implements OnInit {
  protected title = 'shopping-app';
  constructor(private translate: TranslateService) {


    //تعريف اللغات المدعومه
    translate.addLangs(['en', 'ar', 'es']);

    //اللغة الافتراضية
    //translate.setDefaultLang('en');
  }
  changeLang(lang: string) {
    this.translate.use(lang);
  }

  ngOnInit(): void {
    this.translate.use('en');

    this.translate.onLangChange.subscribe(lang => console.log(lang));
    // this is an observable
    // var appleObservable$ = new Observable(appleSubscribe => {
    //   appleSubscribe.next('First Apple');
    //   appleSubscribe.next('Second Apple');
    //   setTimeout(() => {appleSubscribe.next('Third Apple');}, 5000); // this is just to simulate a delay

    // appleSubscribe.complete(); // this will complete the observable

    //   appleSubscribe.next('Fourth Apple'); // this will not be emitted because the observable is already completed
    // });
    // this is a subscription
    //بداخلها observer
    // observer عبارة عن object يحتوي على دوال
    //تحوي داخلها توابع ال oberver
    // appleObservable.subscribe({
    //   next: (apple) => {
    //     console.log(apple);
    //   },
    //   complete(){
    //     console.log('we ara done for today ,see you tomorrow');
    //   },
    //   error(err){
    //     console.error('something went wrong ,please check the observable', err);
    //   }
    // });

    // appleObservable.subscribe(apple => {console.log(apple)});


    var apples = ['First Apple', 'Second Apple', 'Third Apple', 'Fourth Apple'];
    from(apples).subscribe(apple => console.log(apple));

    //  of(apples).subscribe(apple => console.log(apple)); //بالا مو طويل بتزت الكل سوا

    //of('First Apple', 'Second Apple', 'Third Apple', 'Fourth Apple').subscribe(apple => console.log(apple));//هيك بالا طويل

    //of(...apples).subscribe(apple => console.log(apple)); //this is the spread operator(in javascript), it will spread the array into individual elements

    //interval(2000).subscribe(x => console.log(x)); //this will emit a value every 2 seconds

    // of(10 , 20, 30, 40, 50).pipe(map(x => x * 2)).subscribe(x => console.log(x)); 

    // var myObservable = of(10, 20, 30, 40, 50).pipe(map(x => x * 2))

    // myObservable.subscribe(x => console.log(x));

    // of(10, 20, 30, 40, 50).pipe(map(x => x * 2),map(x => x - 10)).subscribe(x => console.log(x));

    // of(10, 20, 30, 40, 50).pipe(map(x => x * 2),map(x => x - 10),take(3)).subscribe(x => console.log(x));

    of(10, 15, 10, 5, 0).
      pipe(
        map(x => x * 2),
        map(x => x - 10),
        filter(x => x % 2 === 0),
        map(item => {
          if (item === 0) {
            throw new Error('Zero Detected: ' + item);
          }
          return item;
        }))
      .subscribe(x => console.log(x));


    var t1 = timer(5000);

    var t2 = timer(5000, 1000);

    // t1.subscribe(x => console.log(x));

    // t1.pipe(
    //   combineLatestWith(t2)
    // ).subscribe(res => console.log(res)); //مثلا تستخدم لما يكون عندي نتائج متعددة جاي من عدة api بستنى لتكتمل المعلومات وبشتغل


    //منستخدما مع ال observable الي بتنتهي 

    var fj = forkJoin({
      first: of('hello'),
      second: of('world'),
      third: interval(1000).pipe(take(1)),
      fourth: interval(2000).pipe(take(3)),
      fifth: of('bye').pipe(delay(6000)),
    });

    fj.subscribe(res => console.log(res));
  }

}

// var myObservable = range(1, 6);

// myObservable.subscribe(x => console.log(x));



