import { fireEvent, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it, vi } from 'vitest';
import { FilterPanel, type Filters } from '../../src/components/FilterPanel';

const baseFilters: Filters = {
  category: '',
  minPrice: '',
  maxPrice: '',
  sortBy: 'name',
  sortDir: 'asc',
};

describe('FilterPanel', () => {
  it('calls onChange with updated category, preserving other fields', () => {
    // FilterPanel is a fully controlled component (no internal state), so a
    // single fireEvent.change (whole value at once) is used rather than
    // userEvent.type (keystroke-by-keystroke) — since the `filters` prop
    // never advances in this isolated render, per-keystroke typing would
    // only ever reflect the latest single character against a stale prop.
    const onChange = vi.fn();
    render(<FilterPanel filters={baseFilters} onChange={onChange} />);

    fireEvent.change(screen.getByLabelText('Category'), { target: { value: 'Electronics' } });

    expect(onChange).toHaveBeenCalledWith({ ...baseFilters, category: 'Electronics' });
  });

  it('calls onChange with updated sort field', async () => {
    const onChange = vi.fn();
    render(<FilterPanel filters={baseFilters} onChange={onChange} />);

    await userEvent.selectOptions(screen.getByLabelText('Sort by'), 'price');

    expect(onChange).toHaveBeenCalledWith({ ...baseFilters, sortBy: 'price' });
  });
});
