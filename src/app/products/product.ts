export interface IProduct{
    ProductId: number;
    ProductName: string;
    ProductCode: string;
    ReleaseDate: string;
    price: number;
    Description: string;
    starRating: number;
    ImageUrl: string;
    categoryId?: number; // optional property
    category?: string; // optional property
}