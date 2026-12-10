export interface Brand {
  brandId: number;
  brandName: string;
  description: string | null;
  isActive: boolean;
}

export interface CreateBrandRequest {
  brandName: string;
  description: string | null;
}

export interface UpdateBrandRequest extends CreateBrandRequest {
  isActive: boolean;
}
