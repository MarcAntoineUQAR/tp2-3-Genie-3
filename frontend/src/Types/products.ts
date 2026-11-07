export interface Product {
  id: string;
  name: string;
  description: string;
  price: number;
  imageUrl: string;
}

export interface CatalogueProps {
  products: Product[];
}

export interface ProductCardProps {
  product: Product;
}
