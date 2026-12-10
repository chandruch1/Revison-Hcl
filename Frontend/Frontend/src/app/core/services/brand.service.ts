import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment.development';
import {
  Brand,
  CreateBrandRequest,
  UpdateBrandRequest
} from '../../shared/models/brand.interface';

@Injectable({ providedIn: 'root' })
export class BrandService {
  private readonly apiUrl = `${environment.apiUrl}/api/brands`;

  constructor(private readonly http: HttpClient) {}

  getAll(): Observable<Brand[]> {
    return this.http.get<Brand[]>(this.apiUrl);
  }

  getById(id: number): Observable<Brand> {
    return this.http.get<Brand>(`${this.apiUrl}/${id}`);
  }

  create(brand: CreateBrandRequest): Observable<Brand> {
    return this.http.post<Brand>(this.apiUrl, brand);
  }

  update(id: number, brand: UpdateBrandRequest): Observable<Brand> {
    return this.http.put<Brand>(`${this.apiUrl}/${id}`, brand);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
