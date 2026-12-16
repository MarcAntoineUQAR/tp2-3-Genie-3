import { notifyCartChanged } from "../payment/cartService";

export async function FetchAddProductToCart(
    productId: number,
    quantity: number
): Promise<boolean> {
  const body = { productId: productId, quantity };
  const url = "/api/cart/items";

  const response = await fetch(url, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    credentials: "include",
    body: JSON.stringify(body),
  });

  if (!response.ok) {
    throw new Error(`Une erreur s'est produite lors de l'ajout du produit au panier (${response.status})`);
  }

  notifyCartChanged();
  return true;
}