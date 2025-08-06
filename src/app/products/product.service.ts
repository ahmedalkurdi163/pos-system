import { inject, Injectable } from "@angular/core";
import { IProduct } from "./product";
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { catchError, EMPTY, map, Observable, of, throwError } from "rxjs";

@Injectable({
    providedIn: 'root'
})

export class ProductService {

    private productUrl = 'api/products/products.json'; // URL to web api

    constructor(private HttpClient: HttpClient) {

    }

    // declerativ pattern
    // product$ = this.HttpClient.get<IProduct[]>(this.productUrl)
    // .pipe(catchError(this.handleError));


    product$ = this.HttpClient.get<IProduct[]>(this.productUrl)
        .pipe(
            map(products => products.map(
                product => ({
                    //spread operator
                    ...product,
                    price: product.price * 1.5
                })
            )),
            catchError(this.handleError)
        );

    // getProducts(): Observable<IProduct[]> {
    //     // return [
    //     //     {
    //     //         "ProductId": 1,
    //     //         "ProductName": "Samsung s24 Ultra",
    //     //         "ProductCode": "SAM-24016",
    //     //         "ReleaseDate": "March 19, 2021",
    //     //         "price": 1250.95,
    //     //         "Description": "Samsung Galaxy S25 Ultra smartphone.",
    //     //         "starRating": 4.8,
    //     //         "ImageUrl": "assets/images/samsung.png"
    //     //     },
    //     //     {
    //     //         "ProductId": 2,
    //     //         "ProductName": "Iphone 16 Pro Max",
    //     //         "ProductCode": "IPH-11601",
    //     //         "ReleaseDate": "March 19, 2021",
    //     //         "price": 1200.95,
    //     //         "Description": "Apple iPhone 16 Pro Max smartphone.",
    //     //         "starRating": 3.5,
    //     //         "ImageUrl": "assets/images/iphone.png"
    //     //     }
    //     // ];

    //     return this.HttpClient.get<IProduct[]>(this.productUrl)
    //         .pipe(catchError(this.handleError));


    // }
    private handleError(err: HttpErrorResponse) {
        let errorMessage = '';
        if (err.error instanceof ErrorEvent)
            errorMessage = `Error occurred: ${err.error.message}`;
        else
            errorMessage = `something went wrong:`;

        //handle the error in a way that you want

        // throw new Error(errorMessage);
        return throwError(() => errorMessage);
        // return of([]);
        return EMPTY; //this simple observable  
    }
}