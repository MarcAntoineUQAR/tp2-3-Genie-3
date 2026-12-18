import { DELIVERY_MODES } from "../types/checkout";
import type { CartItem, SummarySectionProps } from "../types/checkout";
import { useEffect, useState } from "react";

type ProductId = CartItem["product"]["id"];

const exceedsStock = ({ product, quantity }: CartItem) => quantity > product.quantity;

function SummarySection({items, delivery, totals, onQuantityChange, onRemove, onComplete}: SummarySectionProps) {
  const hasUnavailable = items.some((item) => !item.product.isAvailable);
  const hasOverStock = items.some(exceedsStock);
  const canContinue = items.length > 0 && !hasUnavailable && !hasOverStock;
  const mode = DELIVERY_MODES[delivery.mode];

  const changeQuantity = (productId: ProductId, value: string) => {
    const parsed = Math.floor(Number(value));
    onQuantityChange(productId, Number.isNaN(parsed) || parsed < 1 ? 1 : parsed);
  };

  return (
    <section className="checkout-section">
      <h2 className="checkout-section-title">Récapitulatif</h2>

      {hasUnavailable && (
        <p className="checkout-error">
          Certains produits ne sont plus disponibles dans les quantités
          demandées. Modifiez votre panier pour pouvoir poursuivre.
        </p>
      )}

      {hasOverStock && (
        <p className="checkout-error">
          La quantité demandée dépasse le stock disponible pour certains
          produits. Ajustez les quantités pour pouvoir poursuivre.
        </p>
      )}

      {items.length === 0 && (
        <p className="checkout-error">Votre panier est vide.</p>
      )}

      <ul className="checkout-items">
        {items.map((item) => {
          const { product, quantity } = item;
          const overStock = exceedsStock(item);

          return (
            <li
              key={product.id}
              className={
                "checkout-item" +
                (product.isAvailable && !overStock ? "" : " unavailable")
              }
            >
              <div className="checkout-item-info">
                <span className="checkout-item-name">{product.name}</span>
                <span className="checkout-item-price">
                  {product.price.toFixed(2)} $ l'unité
                </span>
                {!product.isAvailable && (
                  <span className="checkout-item-warning">Non disponible</span>
                )}
                {product.isAvailable && overStock && (
                  <span className="checkout-item-warning">
                    Stock insuffisant (max. {product.quantity})
                  </span>
                )}
              </div>

              <input
                className="checkout-input checkout-quantity"
                type="number"
                min="1"
                max={product.quantity}
                value={quantity}
                aria-label={`Quantité de ${product.name}`}
                aria-invalid={overStock}
                onChange={(e) => changeQuantity(product.id, e.target.value)}
              />

              <span className="checkout-item-subtotal">
                {(product.price * quantity).toFixed(2)} $
              </span>

              <button
                className="checkout-link-button"
                type="button"
                onClick={() => onRemove(product.id)}
              >
                Retirer
              </button>
            </li>
          );
        })}
      </ul>

      <div className="checkout-info">
        <p>
          <strong>Adresse de livraison :</strong> {delivery.address.fullAddress}
        </p>
        <p>
          <strong>Mode de livraison :</strong> {mode.label} ({mode.delay})
        </p>
      </div>

      <dl className="checkout-totals">
        <div className="checkout-totals-row">
          <dt>Sous-total</dt>
          <dd>{totals.subtotal.toFixed(2)} $</dd>
        </div>
        <div className="checkout-totals-row">
          <dt>Taxes</dt>
          <dd>{totals.taxes.toFixed(2)} $</dd>
        </div>
        <div className="checkout-totals-row">
          <dt>Frais de livraison</dt>
          <dd>{totals.deliveryFee.toFixed(2)} $</dd>
        </div>
        <div className="checkout-totals-row total">
          <dt>Total à payer</dt>
          <dd>{totals.total.toFixed(2)} $</dd>
        </div>
      </dl>

      <button
        className="checkout-button"
        type="button"
        disabled={!canContinue}
        onClick={onComplete}
      >
        Continuer vers le paiement
      </button>
    </section>
  );
}

export default SummarySection;
