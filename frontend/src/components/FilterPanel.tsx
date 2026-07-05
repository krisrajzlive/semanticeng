import type { SortDirection, SortField } from '../types/product';

export interface Filters {
  category: string;
  minPrice: string;
  maxPrice: string;
  sortBy: SortField;
  sortDir: SortDirection;
}

interface FilterPanelProps {
  filters: Filters;
  onChange: (filters: Filters) => void;
}

export function FilterPanel({ filters, onChange }: FilterPanelProps) {
  function update<K extends keyof Filters>(key: K, value: Filters[K]) {
    onChange({ ...filters, [key]: value });
  }

  return (
    <fieldset aria-label="Filters">
      <legend>Filters</legend>

      <label>
        Category
        <input
          type="text"
          value={filters.category}
          onChange={(e) => update('category', e.target.value)}
        />
      </label>

      <label>
        Min price
        <input
          type="number"
          aria-label="Minimum price"
          value={filters.minPrice}
          onChange={(e) => update('minPrice', e.target.value)}
        />
      </label>

      <label>
        Max price
        <input
          type="number"
          aria-label="Maximum price"
          value={filters.maxPrice}
          onChange={(e) => update('maxPrice', e.target.value)}
        />
      </label>

      <label>
        Sort by
        <select value={filters.sortBy} onChange={(e) => update('sortBy', e.target.value as SortField)}>
          <option value="name">Name</option>
          <option value="price">Price</option>
        </select>
      </label>

      <label>
        Direction
        <select value={filters.sortDir} onChange={(e) => update('sortDir', e.target.value as SortDirection)}>
          <option value="asc">Ascending</option>
          <option value="desc">Descending</option>
        </select>
      </label>
    </fieldset>
  );
}
