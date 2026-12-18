import type { CartItem } from "../types/products";

interface CartResponse {
    items: {
        productId: number;
        name: string;
        imageUrl: string | null;
        unitPrice: number;
        quantity: number;
        stock: number;
        isAvailable: boolean;
    }[];
    subtotal: number;
    taxes: number;
    total: number;
}

export interface Cart {
    items: CartItem[];
    subtotal: number;
    taxes: number;
    total: number;
}

const toCart = (data: CartResponse): Cart => ({
    items: data.items.map((item) => ({
        product: {
            id: String(item.productId),
            name: item.name,
            description: "",
            price: item.unitPrice,
            imageUrl: item.imageUrl ?? "",
            available: item.isAvailable,
            isAvailable: item.isAvailable,
            quantity: item.stock,
        },
        quantity: item.quantity,
    })),
    subtotal: data.subtotal,
    taxes: data.taxes,
    total: data.total,
});

export const CART_CHANGED = "cart-changed";

export const notifyCartChanged = () => window.dispatchEvent(new Event(CART_CHANGED));

const request = async (path: string, method = "GET", body?: object): Promise<Cart> => {
    const response = await fetch(`/api/cart${path}`, {
        method,
        headers: { "Content-Type": "application/json" },
        credentials: "include",
        body: body ? JSON.stringify(body) : undefined,
    });

    if (!response.ok) {
        throw new Error("Cart request failed");
    }

    if (method !== "GET") {
        notifyCartChanged();
    }

    return toCart(await response.json());
};

export const getCart = () => request("");

export const addToCart = (productId: string, quantity: number) =>
    request("/items", "POST", { productId: Number(productId), quantity });

export const updateQuantity = (productId: string, quantity: number) =>
    request(`/items/${productId}`, "PUT", { quantity });

export const removeFromCart = (productId: string) =>
    request(`/items/${productId}`, "DELETE");