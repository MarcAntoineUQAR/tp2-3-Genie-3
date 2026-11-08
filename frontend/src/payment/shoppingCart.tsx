import type { ShoppingCartProps } from "../Types/products";
import ProductImage from "../productImage";
import "../styles/products.css";
import "../styles/cart.css";
import { TAX_RATE } from "../constants";

const money = (amount: number) => `${amount.toFixed(2)} $`;

function ShoppingCart({ items, onQuantityChange, onRemove, onCheckout }: ShoppingCartProps) {
    const subtotal = items.reduce((sum, { product, quantity }) => sum + product.price * quantity, 0);
    const taxes = subtotal * TAX_RATE;

    const quantityChange = (productId: string, value: string) => {
        const parsed = Math.floor(Number(value));
        onQuantityChange(productId, Number.isNaN(parsed) || parsed < 1 ? 1 : parsed);
    };

    return (
        <main className="product-details-page">
            <div className="cart">
                <h1 className="cart-title">Panier</h1>

                <section className="cart-items">
                    {items.length === 0 ? (
                        <p className="catalogue-empty">Votre panier est vide.</p>
                    ) : (
                        items.map(({ product, quantity }) => (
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
                                    onClick={() => onRemove(product.id)}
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
                        <span>{money(subtotal)}</span>
                    </p>
                    <p className="cart-summary-row">
                        <span>Taxes (TPS + TVQ)</span>
                        <span>{money(taxes)}</span>
                    </p>
                    <p className="cart-summary-row cart-summary-total">
                        <span>Total avant livraison</span>
                        <span>{money(subtotal + taxes)}</span>
                    </p>
                    <button
                        className="add-to-cart-button"
                        type="button"
                        disabled={items.length === 0}
                        onClick={onCheckout}
                    >
                        Passer la commande
                    </button>
                </aside>
            </div>
        </main>
    );
}

export default ShoppingCart;