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

  const maxStock = product?.quantity ?? 0;
  const hasValidQuantity = isQuantityAvailable(quantity, maxStock);

  function isQuantityAvailable(requestedQuantity: number, availableQuantity: number): boolean {
    return (
      Number.isFinite(requestedQuantity) &&
      Number.isFinite(availableQuantity) &&
      requestedQuantity > 0 &&
      requestedQuantity <= availableQuantity
    );
  }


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
    if (Number.isNaN(parsed) || parsed < 1) {
      setQuantity(1);
      return;
    }
    setQuantity(maxStock > 0 ? Math.min(parsed, maxStock) : parsed);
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
          <p className="product-details-description">Quantité en stock: {product.quantity}</p>
          <p className="product-details-price">{price.toFixed(2)} $</p>

          <input
            className="catalogue-input product-details-quantity"
            type="number"
            min="1"
            max={maxStock > 0 ? maxStock : undefined}
            value={quantity}
            onChange={(e) => handleQuantityChange(e.target.value)}
          />

          <button
            className="add-to-cart-button"
            type="button"
            disabled={!hasValidQuantity}
            onClick={() => {
              if (!hasValidQuantity) return;
              FetchAddProductToCart(product.id, quantity);
            }}
          >
            {maxStock <= 0 ? "Rupture de stock" : "Ajouter au panier"}
          </button>
        </div>
      </section>
    </main>
  );
}

export default ProductDetails;