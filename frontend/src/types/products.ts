export interface Product {
  id: string;
  name: string;
  description: string;
  price: number;
  imageUrl: string;
  available: boolean;
}

export interface CatalogueProps {
  products: Product[];
  onAddToCart: (product: Product, quantity: number) => void;
}

export interface ProductCardProps {
  product: Product;
  onAddToCart: (product: Product, quantity: number) => void;
}

export interface ProductDetailsProps {
  product: Product;
  onAddToCart: (product: Product, quantity: number) => void;
}

export interface CartItem {
  product: Product;
  quantity: number;
}