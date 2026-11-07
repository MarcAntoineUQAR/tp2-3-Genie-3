import { useState } from "react";
import type { ProductDetailsProps } from "../types/products"
import ProductImage from "../productImage";


function ProductDetails({ product, onAddToCart }: ProductDetailsProps) {
  const { name, description, price, imageUrl } = product;
  const [quantity, setQuantity] = useState(1);

  const handleQuantityChange = (value: string) => {
    const parsed = Math.floor(Number(value));
    setQuantity(Number.isNaN(parsed) || parsed < 1 ? 1 : parsed);
  };

  return (
    <main>
      <ProductImage src={imageUrl} alt={name} />
      <h1>{name}</h1>
      <p>{description}</p>
      <p>{price.toFixed(2)} $</p>

      <label>
        Quantité
        <input
          type="number"
          min="1"
          value={quantity}
          onChange={(e) => handleQuantityChange(e.target.value)}
        />
      </label>

      <button
        type="button"
        onClick={() => onAddToCart(product, quantity)}
      >
        Ajouter au panier
      </button>
    </main>
  );
}

export default ProductDetails;
