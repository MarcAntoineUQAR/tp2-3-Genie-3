import type { ProductCardProps } from "../types/products";
import ProductImage from "../productImage";
import "../styles/products.css";

function ProductCard({ product }: ProductCardProps) {
  const { name, description, price, imageUrl } = product;

  return (
    <article className="product-card">
      <ProductImage src={imageUrl} alt={name} />
      <h3 className="product-card-name">{name}</h3>
      <p className="product-card-description">{description}</p>
      <p className="product-card-price">{price.toFixed(2)} $</p>
    </article>
  );
}

export default ProductCard;