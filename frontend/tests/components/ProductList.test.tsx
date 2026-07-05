import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it, vi } from 'vitest';
import { ProductList } from '../../src/components/ProductList';
import type { Product } from '../../src/types/product';

const product: Product = {
  id: 'id-1',
  name: 'Wireless Mouse',
  description: 'Ergonomic wireless mouse',
  category: 'Electronics',
  price: 19.99,
  sku: 'WM-001',
  stockQuantity: 100,
  tags: ['wireless'],
  createdAt: '2026-01-01T00:00:00Z',
  updatedAt: '2026-01-01T00:00:00Z',
};

describe('ProductList', () => {
  it('shows an empty-state message when there are no products', () => {
    render(<ProductList products={[]} onEdit={vi.fn()} onDelete={vi.fn()} />);

    expect(screen.getByText(/no products match/i)).toBeInTheDocument();
  });

  it('renders a row per product and calls onEdit when Edit is clicked', async () => {
    const onEdit = vi.fn();
    render(<ProductList products={[product]} onEdit={onEdit} onDelete={vi.fn()} />);

    expect(screen.getByText('Wireless Mouse')).toBeInTheDocument();
    await userEvent.click(screen.getByRole('button', { name: 'Edit' }));

    expect(onEdit).toHaveBeenCalledWith(product);
  });

  it('requires confirmation before calling onDelete', async () => {
    const onDelete = vi.fn();
    render(<ProductList products={[product]} onEdit={vi.fn()} onDelete={onDelete} />);

    await userEvent.click(screen.getByRole('button', { name: 'Delete' }));
    expect(onDelete).not.toHaveBeenCalled();
    expect(screen.getByRole('alertdialog')).toBeInTheDocument();

    await userEvent.click(screen.getByRole('button', { name: 'Confirm delete' }));
    expect(onDelete).toHaveBeenCalledWith(product);
  });

  it('cancelling the confirmation dialog does not call onDelete', async () => {
    const onDelete = vi.fn();
    render(<ProductList products={[product]} onEdit={vi.fn()} onDelete={onDelete} />);

    await userEvent.click(screen.getByRole('button', { name: 'Delete' }));
    await userEvent.click(screen.getByRole('button', { name: 'Cancel' }));

    expect(onDelete).not.toHaveBeenCalled();
    expect(screen.queryByRole('alertdialog')).not.toBeInTheDocument();
  });
});
