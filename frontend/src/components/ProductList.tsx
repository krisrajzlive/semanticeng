import { useState } from 'react';
import type { Product } from '../types/product';

interface ProductListProps {
  products: Product[];
  onEdit: (product: Product) => void;
  onDelete: (product: Product) => void;
}

export function ProductList({ products, onEdit, onDelete }: ProductListProps) {
  const [pendingDelete, setPendingDelete] = useState<Product | null>(null);

  if (products.length === 0) {
    return <p>No products match your search.</p>;
  }

  return (
    <>
      <table>
        <thead>
          <tr>
            <th>Name</th>
            <th>Category</th>
            <th>Price</th>
            <th>Stock</th>
            <th>SKU</th>
            <th aria-label="Actions" />
          </tr>
        </thead>
        <tbody>
          {products.map((product) => (
            <tr key={product.id}>
              <td>{product.name}</td>
              <td>{product.category}</td>
              <td>{product.price.toFixed(2)}</td>
              <td>{product.stockQuantity}</td>
              <td>{product.sku}</td>
              <td>
                <button type="button" onClick={() => onEdit(product)}>
                  Edit
                </button>
                <button type="button" onClick={() => setPendingDelete(product)}>
                  Delete
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>

      {pendingDelete && (
        <div role="alertdialog" aria-label="Confirm delete">
          <p>Delete "{pendingDelete.name}"? This cannot be undone.</p>
          <button
            type="button"
            onClick={() => {
              onDelete(pendingDelete);
              setPendingDelete(null);
            }}
          >
            Confirm delete
          </button>
          <button type="button" onClick={() => setPendingDelete(null)}>
            Cancel
          </button>
        </div>
      )}
    </>
  );
}
