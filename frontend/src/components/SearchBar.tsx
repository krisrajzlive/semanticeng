import { useState, type FormEvent } from 'react';

interface SearchBarProps {
  value: string;
  onSearch: (keyword: string) => void;
}

export function SearchBar({ value, onSearch }: SearchBarProps) {
  const [draft, setDraft] = useState(value);

  function handleSubmit(event: FormEvent) {
    event.preventDefault();
    onSearch(draft.trim());
  }

  return (
    <form onSubmit={handleSubmit} role="search" aria-label="Product keyword search">
      <input
        type="text"
        aria-label="Search keyword"
        placeholder="Search products…"
        value={draft}
        onChange={(e) => setDraft(e.target.value)}
      />
      <button type="submit">Search</button>
    </form>
  );
}
