export interface Category {
  id: number;
  nom: string;
}

export interface Product {
  id: number;
  name: string;
  description: string;
  price: number;
  quantity: number;
  image: string | null;
  category: Category;
  isAvailable: boolean;
}

export interface ProductFilters {
  search?: string;
  minPrice?: number;
  maxPrice?: number;
  categoryId?: number;
}

export interface ProductCardProps {
  product: Product;
  onAddToCart: (product: Product, quantity: number) => void;
}
