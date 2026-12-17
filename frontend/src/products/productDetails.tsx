import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import ProductImage from "@/components/productImage";
import { fetchProductById, ProductNotFoundError } from "@/service/productsService";
import { FetchAddProductToCart } from "@/service/cartService";
import type { Product } from "@/types/products";
import "@/styles/products.css";

function ProductDetails() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const [product, setProduct] = useState<Product | null>(null);
  const [quantity, setQuantity] = useState(1);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const numericId = Number(id);

    if (!id || !Number.isInteger(numericId) || numericId <= 0) {
      setProduct(null);
      setError("Identifiant de produit invalide.");
      setLoading(false);
      return;
    }

    const controller = new AbortController();
    setLoading(true);
    setError(null);
    setQuantity(1);

    fetchProductById(numericId, controller.signal)
      .then((data) => {
        setProduct(data);
        setLoading(false);
      })
      .catch((err: unknown) => {
        if (err instanceof DOMException && err.name === "AbortError") {
          return;
        }
        if (err instanceof ProductNotFoundError) {
          navigate("/404", { replace: true });
          return;
        }
        setProduct(null);
        setError(
          err instanceof Error ? err.message : "Impossible de charger le produit."
        );
        setLoading(false);
      });

    return () => {
      controller.abort();
    };
  }, [id]);

  const handleQuantityChange = (value: string) => {
    const parsed = Math.floor(Number(value));
    setQuantity(Number.isNaN(parsed) || parsed < 1 ? 1 : parsed);
  };

  if (loading) {
    return (
      <main className="product-details-page">
        <p>Chargement du produit...</p>
      </main>
    );
  }

  if (error || !product) {
    return (
      <main className="product-details-page">
        <p>{error ?? "Produit introuvable."}</p>
      </main>
    );
  }

  const { name, description, price, image } = product;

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
            onClick={() => FetchAddProductToCart(product.id, quantity)}
          >
            Ajouter au panier
          </button>
        </div>
      </section>
    </main>
  );
}

export default ProductDetails;