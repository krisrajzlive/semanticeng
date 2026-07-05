import axios, { AxiosError } from 'axios';
import type {
  CreateProductInput,
  PagedResult,
  Product,
  SearchParams,
  UpdateProductInput,
  ValidationErrorResponse,
} from '../types/product';

const baseURL = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5000';

export const apiClient = axios.create({ baseURL });

export class ApiValidationError extends Error {
  fields: ValidationErrorResponse['errors'];

  constructor(fields: ValidationErrorResponse['errors']) {
    super(fields.map((f) => `${f.field}: ${f.message}`).join('; '));
    this.fields = fields;
  }
}

function rethrowAsValidationError(error: unknown): never {
  const axiosError = error as AxiosError<ValidationErrorResponse>;
  if (axiosError.response?.status === 400 && axiosError.response.data?.errors) {
    throw new ApiValidationError(axiosError.response.data.errors);
  }
  throw error;
}

export async function searchProducts(params: SearchParams): Promise<PagedResult<Product>> {
  const response = await apiClient.get<PagedResult<Product>>('/api/products', { params });
  return response.data;
}

export async function getProductById(id: string): Promise<Product> {
  const response = await apiClient.get<Product>(`/api/products/${id}`);
  return response.data;
}

export async function createProduct(input: CreateProductInput): Promise<Product> {
  try {
    const response = await apiClient.post<Product>('/api/products', input);
    return response.data;
  } catch (error) {
    rethrowAsValidationError(error);
  }
}

export async function updateProduct(id: string, input: UpdateProductInput): Promise<Product> {
  try {
    const response = await apiClient.put<Product>(`/api/products/${id}`, input);
    return response.data;
  } catch (error) {
    rethrowAsValidationError(error);
  }
}

export async function deleteProduct(id: string): Promise<void> {
  await apiClient.delete(`/api/products/${id}`);
}
