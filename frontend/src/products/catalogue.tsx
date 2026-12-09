import { useMemo, useState } from "react";
import ProductCard from "./productCard";
import type { CatalogueProps } from "../types/products";
import "../styles/products.css";

type SortOption = "default" | "price-asc" | "price-desc";

function Catalogue({ products, onAddToCart }: CatalogueProps) {
  const [search, setSearch] = useState("");
  const [minPrice, setMinPrice] = useState("");
  const [maxPrice, setMaxPrice] = useState("");
  const [sort, setSort] = useState<SortOption>("default");

  const visibleProducts = useMemo(() => {
    const query = search.trim().toLowerCase();
    const min = minPrice === "" ? 0 : Number(minPrice);
    const max = maxPrice === "" ? Infinity : Number(maxPrice);

    const result = products.filter((p) => {
      const matchesSearch =
          p.name.toLowerCase().includes(query) ||
          p.description.toLowerCase().includes(query);
      return matchesSearch && p.price >= min && p.price <= max;
    });

    if (sort === "price-asc") result.sort((a, b) => a.price - b.price);
    if (sort === "price-desc") result.sort((a, b) => b.price - a.price);

    return result;
  }, [products, search, minPrice, maxPrice, sort]);

  return (
      <div className="catalogue">
        <div className="catalogue-filters">
          <input
              className="catalogue-input catalogue-search"
              type="search"
              placeholder="Rechercher un produit"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
          />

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

          <label className="catalogue-label">
            Trier par
            <select
                className="catalogue-input"
                value={sort}
                onChange={(e) => setSort(e.target.value as SortOption)}
            >
              <option value="default">Par défaut</option>
              <option value="price-asc">Prix croissant</option>
              <option value="price-desc">Prix décroissant</option>
            </select>
          </label>
        </div>

        {visibleProducts.length === 0 ? (
            <p className="catalogue-empty">Aucun produit trouvé.</p>
        ) : (
            <div className="products-grid">
              {visibleProducts.map((p) => (
                  <ProductCard key={p.id} product={p} onAddToCart={onAddToCart} />
              ))}
            </div>
        )}
      </div>
  );
}
export default Catalogue;