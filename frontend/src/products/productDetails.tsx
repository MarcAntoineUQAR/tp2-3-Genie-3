import { useState } from "react";
import type { ProductDetailsProps } from "../types/products";
import ProductImage from "../componants/productImage";
import "../styles/products.css";


function ProductDetails({ product, onAddToCart }: ProductDetailsProps) {
  const { name, description, price, image, isAvailable } = product;
  const [quantity, setQuantity] = useState(1);

  const handleQuantityChange = (value: string) => {
    const parsed = Math.floor(Number(value));
    setQuantity(Number.isNaN(parsed) || parsed < 1 ? 1 : parsed);
  };

  return (
  <main className="product-details-page">
    <section className="product-details">
      <ProductImage src={image} alt={name} />

      <div className="product-details-info">
        <h1 className="product-details-name">{name}</h1>
        <p className="product-details-description">{description}</p>
        <p className="product-details-price">{price.toFixed(2)} $</p>

        <label className="catalogue-label">
          Quantité
          <input
            className="catalogue-input product-details-quantity"
            type="number"
            min="1"
            value={quantity}
            onChange={(e) => handleQuantityChange(e.target.value)}
          />
        </label>

        <button
          className="add-to-cart-button"
          type="button"
          onClick={() => onAddToCart(product, quantity)}
        >
          Ajouter au panier
        </button>
      </div>
    </section>
  </main>
);
}

export default ProductDetails;
