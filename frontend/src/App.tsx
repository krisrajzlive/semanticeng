import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { CatalogPage } from './pages/CatalogPage';
import './App.css';

const queryClient = new QueryClient();

function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <CatalogPage />
    </QueryClientProvider>
  );
}

export default App;
