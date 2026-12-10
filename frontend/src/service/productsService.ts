// api/products.ts
import type { Product, ProductFilters, Category } from "@/types/products";

export class ProductNotFoundError extends Error {
  constructor(message = "Produit non trouvé.") {
    super(message);
    this.name = "ProductNotFoundError";
  }
}

export async function fetchProducts(
  filters: ProductFilters,
  signal?: AbortSignal
): Promise<Product[]> {
  const params = new URLSearchParams();

  if (filters.search) params.set("search", filters.search);
  if (filters.minPrice !== undefined) params.set("minPrice", String(filters.minPrice));
  if (filters.maxPrice !== undefined) params.set("maxPrice", String(filters.maxPrice));
  if (filters.categoryId !== undefined) params.set("categoryId", String(filters.categoryId));

  const query = params.toString();
  const url = query ? `/api/products?${query}` : "/api/products";

  const response = await fetch(url, { signal });
  if (response.status === 404) {
    throw new ProductNotFoundError();
  }

  if (!response.ok) {
    throw new Error(`Failed to fetch products (${response.status})`);
  }

  return (await response.json()) as Product[];
}

export async function fetchProductById(
  id: number,
  signal?: AbortSignal
): Promise<Product> {
  const response = await fetch(`/api/products/${id}`, {signal});

  if (response.status === 404) {
    throw new ProductNotFoundError();
  }

  if (!response.ok) {
    throw new Error(`Erreur lors du chargement du produit (${response.status})`);
  }

  return (await response.json()) as Product;
}

export async function fetchCategories(
  signal?: AbortSignal
): Promise<Category[]> {
  const response = await fetch("/api/products/categories", {
    method: "GET",
    headers: {
      Accept: "application/json",
    },
    signal,
  });

  if (!response.ok) {
    throw new Error(`Erreur lors du chargement des catégories (${response.status})`);
  }

  return (await response.json()) as Category[];
}