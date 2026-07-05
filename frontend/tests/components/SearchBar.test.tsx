import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it, vi } from 'vitest';
import { SearchBar } from '../../src/components/SearchBar';

describe('SearchBar', () => {
  it('calls onSearch with the trimmed keyword on submit', async () => {
    const onSearch = vi.fn();
    render(<SearchBar value="" onSearch={onSearch} />);

    await userEvent.type(screen.getByLabelText('Search keyword'), '  mouse  ');
    await userEvent.click(screen.getByRole('button', { name: 'Search' }));

    expect(onSearch).toHaveBeenCalledWith('mouse');
  });

  it('renders the initial value', () => {
    render(<SearchBar value="preset" onSearch={vi.fn()} />);

    expect(screen.getByLabelText('Search keyword')).toHaveValue('preset');
  });
});
