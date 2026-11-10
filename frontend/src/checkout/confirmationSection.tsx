import { DELIVERY_MODES } from "../types/checkout";
import type { ConfirmationSectionProps } from "../types/checkout";

function ConfirmationSection({orderNumber, amountPaid, delivery}: ConfirmationSectionProps) {
  const mode = DELIVERY_MODES[delivery.mode];

  return (
    <section className="checkout-section">
      <h2 className="checkout-section-title">Commande confirmée</h2>

      <div className="checkout-info">
        <p>
          <strong>Numéro de commande :</strong>{" "}
          <span className="checkout-highlight">{orderNumber}</span>
        </p>
        <p>
          <strong>Montant payé :</strong>{" "}
          <span className="checkout-highlight">{amountPaid.toFixed(2)} $</span>
        </p>
        <p>
          <strong>Adresse de livraison :</strong> {delivery.address.fullAddress}
        </p>
        <p>
          <strong>Mode de livraison :</strong> {mode.label} ({mode.delay})
        </p>
      </div>

      <p>Une confirmation vous est également transmise par courriel.</p>
    </section>
  );
}

export default ConfirmationSection;
