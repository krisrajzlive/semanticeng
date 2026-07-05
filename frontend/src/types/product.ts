// Mirrors specs/001-product-search-service/contracts/products-api.yaml

export interface Product {
  id: string;
  name: string;
  description: string;
  category: string;
  price: number;
  sku: string;
  stockQuantity: number;
  tags: string[];
  createdAt: string;
  updatedAt: string;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export type SortField = 'name' | 'price';
export type SortDirection = 'asc' | 'desc';

export interface SearchParams {
  q?: string;
  category?: string;
  minPrice?: number;
  maxPrice?: number;
  sortBy?: SortField;
  sortDir?: SortDirection;
  page?: number;
  pageSize?: number;
}

export interface CreateProductInput {
  name: string;
  description: string;
  category: string;
  price: number;
  sku: string;
  stockQuantity: number;
  tags?: string[];
}

export interface UpdateProductInput {
  name?: string;
  description?: string;
  category?: string;
  price?: number;
  stockQuantity?: number;
  tags?: string[];
}

export interface ValidationErrorItem {
  field: string;
  message: string;
}

export interface ValidationErrorResponse {
  errors: ValidationErrorItem[];
}
