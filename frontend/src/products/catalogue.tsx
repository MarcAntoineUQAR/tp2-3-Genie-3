import { useEffect, useState, type SubmitEvent } from "react";
import ProductCard from "./productCard";
import { fetchProducts, fetchCategories } from "@/service/productsService";
import { FetchAddProductToCart } from "@/service/cartService";
import type { Product, ProductFilters, Category } from "@/types/products";
import "@/styles/products.css";

function buildFilters(
  search: string,
  minPrice: string,
  maxPrice: string,
  categoryId: string,
): ProductFilters {
  const trimmedSearch = search.trim();
  const parsedMin = minPrice === "" ? undefined : Math.max(0, Number(minPrice));
  const parsedMax = maxPrice === "" ? undefined : Math.max(0, Number(maxPrice));
  const parsedCategoryId = categoryId === "" ? undefined : Number(categoryId);

  return {
    ...(trimmedSearch ? { search: trimmedSearch } : {}),
    ...(parsedMin !== undefined && !Number.isNaN(parsedMin) ? { minPrice: parsedMin } : {}),
    ...(parsedMax !== undefined && !Number.isNaN(parsedMax) ? { maxPrice: parsedMax } : {}),
    ...(parsedCategoryId !== undefined && !Number.isNaN(parsedCategoryId)
      ? { categoryId: parsedCategoryId }
      : {}),
  };
}

function Catalogue() {
  const [search, setSearch] = useState("");
  const [minPrice, setMinPrice] = useState("");
  const [maxPrice, setMaxPrice] = useState("");
  const [categoryId, setCategoryId] = useState("");

  const [categories, setCategories] = useState<Category[]>([]);
  const [appliedFilters, setAppliedFilters] = useState<ProductFilters>({});

  const [products, setProducts] = useState<Product[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const controller = new AbortController();

    fetchCategories(controller.signal)
      .then((data) => {
        setCategories(data);
      })
      .catch((err: unknown) => {
        if (err instanceof DOMException && err.name === "AbortError") return;
        console.error("Erreur lors du chargement des catégories:", err);
      });

    return () => controller.abort();
  }, []);

  useEffect(() => {
    const controller = new AbortController();
    setIsLoading(true);
    setError(null);

    fetchProducts(appliedFilters, controller.signal)
      .then((data) => {
        const list = Array.isArray(data) ? data : (data as { products?: Product[] })?.products;
        if (!Array.isArray(list)) {
          setProducts([]);
          setError("Format de réponse invalide.");
          setIsLoading(false);
          return;
        }
        setProducts(list);
        setIsLoading(false);
      })
      .catch((err: unknown) => {
        if (err instanceof DOMException && err.name === "AbortError") return;
        setError(err instanceof Error ? err.message : "Erreur de chargement");
        setIsLoading(false);
      });

    return () => controller.abort();
  }, [appliedFilters]);

  const handleApplyFilters = (e: SubmitEvent<HTMLFormElement>) => {
    e.preventDefault();
    setAppliedFilters(buildFilters(search, minPrice, maxPrice, categoryId));
  };

  const handleResetFilters = () => {
    setSearch("");
    setMinPrice("");
    setMaxPrice("");
    setCategoryId("");
    setAppliedFilters({});
  };

  return (
    <div className="catalogue">
      <form className="catalogue-filters" onSubmit={handleApplyFilters}>
        <input
          className="catalogue-input catalogue-search"
          type="search"
          placeholder="Rechercher un produit"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
        />

        <label className="catalogue-label">
          Catégorie
          <select
            className="catalogue-input"
            value={categoryId}
            onChange={(e) => setCategoryId(e.target.value)}
          >
            <option value="">Toutes les catégories</option>
            {categories.map((cat) => (
              <option key={cat.id} value={String(cat.id)}>
                {cat.nom}
              </option>
            ))}
          </select>
        </label>

        <label className="catalogue-label">
          Prix min
          <input
            className="catalogue-input catalogue-price"
            type="number"
            min="0"
            value={minPrice}
            onChange={(e) => setMinPrice(e.target.value)}
          />
        </label>

        <label className="catalogue-label">
          Prix max
          <input
            className="catalogue-input catalogue-price"
            type="number"
            min="0"
            value={maxPrice}
            onChange={(e) => setMaxPrice(e.target.value)}
          />
        </label>

        <button type="submit" className="catalogue-button">
          Filtrer
        </button>

        <button type="button" className="catalogue-button" onClick={handleResetFilters}>
          Réinitialiser
        </button>
      </form>

      {isLoading ? (
        <p className="catalogue-empty">Chargement des produits...</p>
      ) : error ? (
        <p className="catalogue-empty">{error}</p>
      ) : products.length === 0 ? (
        <p className="catalogue-empty">Aucun produit trouvé.</p>
      ) : (
        <div className="products-grid">
          {products.map((p) => (
            <ProductCard key={p.id} product={p} onAddToCart={() => FetchAddProductToCart(p.id, 1)} />
          ))}
        </div>
      )}
    </div>
  );
}

export default Catalogue;