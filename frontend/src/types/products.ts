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
}

export interface ProductCardProps {
  product: Product;
}

export interface ProductDetailsProps {
  product: Product;
  onAddToCart: (product: Product, quantity: number) => void;
}

export interface CartItem {
  product: Product;
  quantity: number;
}

export interface ShoppingCartProps {
  items: CartItem[];
  onQuantityChange: (productId: string, quantity: number) => void;
  onRemove: (productId: string) => void;
  onCheckout: () => void;
}
