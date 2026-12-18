import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import ProductImage from "../components/productImage";
import * as cartService from "./cartService";
import type { Cart } from "./cartService";
import "../styles/products.css";
import "../styles/cart.css";

const money = (amount: number) => `${amount.toFixed(2)} $`;

const emptyCart: Cart = { items: [], subtotal: 0, taxes: 0, total: 0 };

function useCart() {
    const [cart, setCart] = useState<Cart>(emptyCart);
    const [error, setError] = useState<string | null>(null);

    const run = async (action: () => Promise<Cart>) => {
        try {
            setCart(await action());
            setError(null);
        } catch {
            setError("Impossible de mettre à jour le panier.");
            
        }
    };

    useEffect(() => {
        const controller = new AbortController();

        cartService.getCart()
            .then((data) => {
                if (!controller.signal.aborted) {
                    setCart(data);
                    setError(null);
                }
            })
            .catch(() => {
                if (!controller.signal.aborted) {
                    setError("Impossible de charger le panier.");
                }
            });

        return () => {
            controller.abort();
        };
    }, []);

    return {
        cart,
        error,
        clearError: () => setError(null),
        changeQuantity: (productId: string, quantity: number) =>
            run(() => cartService.updateQuantity(productId, quantity)),
        removeProduct: (productId: string) =>
            run(() => cartService.removeFromCart(productId)),
    };
}

function ShoppingCart() {
    const navigate = useNavigate();
    const { cart, error, clearError, changeQuantity, removeProduct } = useCart();

    const quantityChange = (productId: string, value: string) => {
        const parsed = Math.floor(Number(value));
        changeQuantity(productId, Number.isNaN(parsed) || parsed < 1 ? 1 : parsed);
    };

    return (
        <main className="product-details-page">
            <div className="cart">
                <h1 className="cart-title">Panier</h1>

                <section className="cart-items">
                    {cart.items.length === 0 ? (
                        <p className="catalogue-empty">Votre panier est vide.</p>
                    ) : (
                        cart.items.map(({ product, quantity }) => (
                            <article key={product.id} className="cart-item">
                                <ProductImage src={product.imageUrl} alt={product.name} />

                                <div>
                                    <h3 className="cart-item-name">{product.name}</h3>
                                    <p className="cart-item-price">{money(product.price)} / unité</p>
                                </div>

                                <input
                                    className="catalogue-input cart-item-quantity"
                                    type="number"
                                    min="1"
                                    value={quantity}
                                    onChange={(e) => quantityChange(product.id, e.target.value)}
                                />

                                <p className="cart-item-subtotal">{money(product.price * quantity)}</p>

                                <button
                                    className="cart-remove-button"
                                    type="button"
                                    onClick={() => removeProduct(product.id)}
                                >
                                    Retirer
                                </button>
                            </article>
                        ))
                    )}
                </section>

                <aside className="cart-summary">
                    <h2 className="cart-summary-title">Résumé</h2>
                    <p className="cart-summary-row">
                        <span>Sous-total</span>
                        <span>{money(cart.subtotal)}</span>
                    </p>
                    <p className="cart-summary-row">
                        <span>Taxes (TPS + TVQ)</span>
                        <span>{money(cart.taxes)}</span>
                    </p>
                    <p className="cart-summary-row cart-summary-total">
                        <span>Total avant livraison</span>
                        <span>{money(cart.total)}</span>
                    </p>
                    <button
                        className="add-to-cart-button"
                        type="button"
                        disabled={cart.items.length === 0}
                        onClick={() => navigate("/checkout")}
                    >
                        Passer la commande
                    </button>
                </aside>
            </div>
        </main>
    );
}

export default ShoppingCart;