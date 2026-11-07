import type { ProductCardProps } from "../Types/products";

function ProductCard({ product }: ProductCardProps) {
  const { name, description, price, imageUrl } = product;

  return (
    <article>
      <img src={imageUrl} alt={name} />
      <h3>{name}</h3>
      <p>{description}</p>
      <p>{price.toFixed(2)} $</p>
    </article>
  );
}

export default ProductCard;
