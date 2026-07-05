import { useState, type FormEvent } from 'react';
import type { Product } from '../types/product';
import { ApiValidationError } from '../services/productsApi';

export interface ProductFormValues {
  name: string;
  description: string;
  category: string;
  price: string;
  sku: string;
  stockQuantity: string;
  tags: string;
}

interface ProductFormProps {
  mode: 'create' | 'edit';
  initial?: Product;
  onSubmit: (values: ProductFormValues) => Promise<void>;
  onCancel: () => void;
}

function toFormValues(product?: Product): ProductFormValues {
  return {
    name: product?.name ?? '',
    description: product?.description ?? '',
    category: product?.category ?? '',
    price: product?.price?.toString() ?? '',
    sku: product?.sku ?? '',
    stockQuantity: product?.stockQuantity?.toString() ?? '',
    tags: product?.tags?.join(', ') ?? '',
  };
}

export function ProductForm({ mode, initial, onSubmit, onCancel }: ProductFormProps) {
  const [values, setValues] = useState<ProductFormValues>(toFormValues(initial));
  const [fieldErrors, setFieldErrors] = useState<Record<string, string>>({});
  const [submitting, setSubmitting] = useState(false);

  function update<K extends keyof ProductFormValues>(key: K, value: ProductFormValues[K]) {
    setValues((prev) => ({ ...prev, [key]: value }));
  }

  function clientSideValidate(): Record<string, string> {
    const errors: Record<string, string> = {};
    if (!values.name.trim()) errors.Name = 'Name is required.';
    if (!values.description.trim()) errors.Description = 'Description is required.';
    if (!values.category.trim()) errors.Category = 'Category is required.';
    if (mode === 'create' && !values.sku.trim()) errors.Sku = 'SKU is required.';
    if (values.price === '' || Number(values.price) < 0) errors.Price = 'Price must be 0 or greater.';
    if (values.stockQuantity === '' || Number(values.stockQuantity) < 0) {
      errors.StockQuantity = 'Stock quantity must be 0 or greater.';
    }
    return errors;
  }

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();

    const clientErrors = clientSideValidate();
    if (Object.keys(clientErrors).length > 0) {
      setFieldErrors(clientErrors);
      return;
    }

    setSubmitting(true);
    setFieldErrors({});
    try {
      await onSubmit(values);
    } catch (error) {
      if (error instanceof ApiValidationError) {
        const errors: Record<string, string> = {};
        for (const f of error.fields) errors[f.field] = f.message;
        setFieldErrors(errors);
      } else {
        throw error;
      }
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <form onSubmit={handleSubmit} aria-label={mode === 'create' ? 'Add product' : 'Edit product'}>
      <label>
        Name
        <input id="product-name" value={values.name} onChange={(e) => update('name', e.target.value)} />
      </label>
      {fieldErrors.Name && <p role="alert">{fieldErrors.Name}</p>}

      <label>
        Description
        <textarea
          id="product-description"
          value={values.description}
          onChange={(e) => update('description', e.target.value)}
        />
      </label>
      {fieldErrors.Description && <p role="alert">{fieldErrors.Description}</p>}

      <label>
        Category
        <input id="product-category" value={values.category} onChange={(e) => update('category', e.target.value)} />
      </label>
      {fieldErrors.Category && <p role="alert">{fieldErrors.Category}</p>}

      <label>
        Price
        <input
          id="product-price"
          type="number"
          value={values.price}
          onChange={(e) => update('price', e.target.value)}
        />
      </label>
      {fieldErrors.Price && <p role="alert">{fieldErrors.Price}</p>}

      <label>
        SKU
        <input
          id="product-sku"
          value={values.sku}
          disabled={mode === 'edit'}
          onChange={(e) => update('sku', e.target.value)}
        />
      </label>
      {fieldErrors.Sku && <p role="alert">{fieldErrors.Sku}</p>}

      <label>
        Stock quantity
        <input
          id="product-stockQuantity"
          type="number"
          value={values.stockQuantity}
          onChange={(e) => update('stockQuantity', e.target.value)}
        />
      </label>
      {fieldErrors.StockQuantity && <p role="alert">{fieldErrors.StockQuantity}</p>}

      <label>
        Tags (comma-separated)
        <input id="product-tags" value={values.tags} onChange={(e) => update('tags', e.target.value)} />
      </label>

      <button type="submit" disabled={submitting}>
        {mode === 'create' ? 'Add product' : 'Save changes'}
      </button>
      <button type="button" onClick={onCancel} disabled={submitting}>
        Cancel
      </button>
    </form>
  );
}
