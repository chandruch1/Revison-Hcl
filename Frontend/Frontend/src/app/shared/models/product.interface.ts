export interface Product {
  productId: number;
  productName: string;
  description: string | null;
  price: number;
  categoryId: number;
  categoryName: string;
  brandId: number | null;
  isActive: boolean;
}

export interface CreateProductRequest {
  productName: string;
  description: string | null;
  price: number;
  categoryId: number;
  brandId: number | null;
}

export interface UpdateProductRequest extends CreateProductRequest {
  isActive: boolean;
}
