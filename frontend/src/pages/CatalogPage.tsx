import { useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { SearchBar } from '../components/SearchBar';
import { FilterPanel, type Filters } from '../components/FilterPanel';
import { ProductList } from '../components/ProductList';
import { Pagination } from '../components/Pagination';
import { ProductForm, type ProductFormValues } from '../components/ProductForm';
import {
  createProduct,
  deleteProduct,
  searchProducts,
  updateProduct,
} from '../services/productsApi';
import type { Product, SearchParams } from '../types/product';

const PAGE_SIZE = 20;

function toSearchParams(keyword: string, filters: Filters, page: number): SearchParams {
  return {
    q: keyword || undefined,
    category: filters.category || undefined,
    minPrice: filters.minPrice ? Number(filters.minPrice) : undefined,
    maxPrice: filters.maxPrice ? Number(filters.maxPrice) : undefined,
    sortBy: filters.sortBy,
    sortDir: filters.sortDir,
    page,
    pageSize: PAGE_SIZE,
  };
}

function toCreateInput(values: ProductFormValues) {
  return {
    name: values.name.trim(),
    description: values.description.trim(),
    category: values.category.trim(),
    price: Number(values.price),
    sku: values.sku.trim(),
    stockQuantity: Number(values.stockQuantity),
    tags: values.tags
      .split(',')
      .map((t) => t.trim())
      .filter(Boolean),
  };
}

export function CatalogPage() {
  const queryClient = useQueryClient();

  const [keyword, setKeyword] = useState('');
  const [filters, setFilters] = useState<Filters>({
    category: '',
    minPrice: '',
    maxPrice: '',
    sortBy: 'name',
    sortDir: 'asc',
  });
  const [page, setPage] = useState(1);
  const [formMode, setFormMode] = useState<'none' | 'create' | 'edit'>('none');
  const [editingProduct, setEditingProduct] = useState<Product | undefined>(undefined);

  const searchParams = toSearchParams(keyword, filters, page);
  const searchQueryKey = ['products', 'search', searchParams] as const;

  const { data, isLoading, isError } = useQuery({
    queryKey: searchQueryKey,
    queryFn: () => searchProducts(searchParams),
  });

  const invalidateSearch = () => queryClient.invalidateQueries({ queryKey: ['products', 'search'] });

  const createMutation = useMutation({
    mutationFn: createProduct,
    onSuccess: () => {
      invalidateSearch();
      setFormMode('none');
    },
  });

  const updateMutation = useMutation({
    mutationFn: ({ id, input }: { id: string; input: ReturnType<typeof toCreateInput> }) =>
      updateProduct(id, input),
    onSuccess: () => {
      invalidateSearch();
      setFormMode('none');
      setEditingProduct(undefined);
    },
  });

  const deleteMutation = useMutation({
    mutationFn: deleteProduct,
    onSuccess: () => invalidateSearch(),
  });

  function handleSearch(newKeyword: string) {
    setKeyword(newKeyword);
    setPage(1);
  }

  function handleFiltersChange(newFilters: Filters) {
    setFilters(newFilters);
    setPage(1);
  }

  return (
    <main>
      <h1>Product Catalog</h1>

      <SearchBar value={keyword} onSearch={handleSearch} />
      <FilterPanel filters={filters} onChange={handleFiltersChange} />

      <button type="button" onClick={() => setFormMode('create')}>
        Add product
      </button>

      {formMode === 'create' && (
        <ProductForm
          mode="create"
          onSubmit={async (values) => {
            await createMutation.mutateAsync(toCreateInput(values));
          }}
          onCancel={() => setFormMode('none')}
        />
      )}

      {formMode === 'edit' && editingProduct && (
        <ProductForm
          mode="edit"
          initial={editingProduct}
          onSubmit={async (values) => {
            await updateMutation.mutateAsync({ id: editingProduct.id, input: toCreateInput(values) });
          }}
          onCancel={() => {
            setFormMode('none');
            setEditingProduct(undefined);
          }}
        />
      )}

      {isLoading && <p>Loading…</p>}
      {isError && <p role="alert">Something went wrong loading products.</p>}

      {data && (
        <>
          <ProductList
            products={data.items}
            onEdit={(product) => {
              setEditingProduct(product);
              setFormMode('edit');
            }}
            onDelete={(product) => deleteMutation.mutate(product.id)}
          />
          <Pagination
            page={data.page}
            pageSize={data.pageSize}
            totalCount={data.totalCount}
            onPageChange={setPage}
          />
        </>
      )}
    </main>
  );
}
