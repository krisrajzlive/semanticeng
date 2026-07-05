import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it, vi } from 'vitest';
import { ProductForm } from '../../src/components/ProductForm';
import type { Product } from '../../src/types/product';

describe('ProductForm', () => {
  it('create mode: blocks submission and shows field errors when required fields are empty', async () => {
    const onSubmit = vi.fn();
    render(<ProductForm mode="create" onSubmit={onSubmit} onCancel={vi.fn()} />);

    await userEvent.click(screen.getByRole('button', { name: 'Add product' }));

    expect(onSubmit).not.toHaveBeenCalled();
    expect(screen.getByText('Name is required.')).toBeInTheDocument();
    expect(screen.getByText('SKU is required.')).toBeInTheDocument();
  });

  it('create mode: submits with entered values when valid', async () => {
    const onSubmit = vi.fn().mockResolvedValue(undefined);
    render(<ProductForm mode="create" onSubmit={onSubmit} onCancel={vi.fn()} />);

    await userEvent.type(screen.getByLabelText('Name'), 'Mouse');
    await userEvent.type(screen.getByLabelText('Description'), 'A mouse');
    await userEvent.type(screen.getByLabelText('Category'), 'Electronics');
    await userEvent.type(screen.getByLabelText('Price'), '19.99');
    await userEvent.type(screen.getByLabelText('SKU'), 'WM-001');
    await userEvent.type(screen.getByLabelText('Stock quantity'), '100');

    await userEvent.click(screen.getByRole('button', { name: 'Add product' }));

    expect(onSubmit).toHaveBeenCalledWith(
      expect.objectContaining({ name: 'Mouse', sku: 'WM-001', price: '19.99' }),
    );
  });

  it('edit mode: pre-fills fields from the existing product and disables the SKU field', () => {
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

    render(<ProductForm mode="edit" initial={product} onSubmit={vi.fn()} onCancel={vi.fn()} />);

    expect(screen.getByLabelText('Name')).toHaveValue('Wireless Mouse');
    expect(screen.getByLabelText('SKU')).toBeDisabled();
    expect(screen.getByRole('button', { name: 'Save changes' })).toBeInTheDocument();
  });

  it('rejects a negative price on the client before calling onSubmit', async () => {
    const onSubmit = vi.fn();
    render(<ProductForm mode="create" onSubmit={onSubmit} onCancel={vi.fn()} />);

    await userEvent.type(screen.getByLabelText('Name'), 'Mouse');
    await userEvent.type(screen.getByLabelText('Description'), 'desc');
    await userEvent.type(screen.getByLabelText('Category'), 'Electronics');
    await userEvent.type(screen.getByLabelText('Price'), '-5');
    await userEvent.type(screen.getByLabelText('SKU'), 'WM-002');
    await userEvent.type(screen.getByLabelText('Stock quantity'), '1');

    await userEvent.click(screen.getByRole('button', { name: 'Add product' }));

    expect(onSubmit).not.toHaveBeenCalled();
    expect(screen.getByText('Price must be 0 or greater.')).toBeInTheDocument();
  });
});
