import { useState, SubmitEvent } from "react";
import type { CardType, PaymentSectionProps } from "../types/checkout";

function PaymentSection({ total, onPay, onApproved }: PaymentSectionProps) {
  const [cardType, setCardType] = useState<CardType>("credit");
  const [holderName, setHolderName] = useState("");
  const [cardNumber, setCardNumber] = useState("");
  const [expiry, setExpiry] = useState("");
  const [cvv, setCvv] = useState("");
  const [isPaying, setIsPaying] = useState(false);
  const [refused, setRefused] = useState(false);

  const handleSubmit = async (e: SubmitEvent<HTMLFormElement>) => {
    e.preventDefault();
    setIsPaying(true);
    setRefused(false);

    try {
      const result = await onPay({
        cardType,
        holderName,
        cardNumber,
        expiry,
        cvv,
      });

      if (result.approved) {
        onApproved(result.orderNumber);
      } else {
        setRefused(true);
      }
    } catch {
      setRefused(true);
    } finally {
      setIsPaying(false);
    }
  };

  return (
    <form className="checkout-section" onSubmit={handleSubmit}>
      <h2 className="checkout-section-title">Paiement</h2>

      {refused && (
        <p className="checkout-error">
          Le paiement a été refusé. Vous pouvez réessayer ou utiliser une autre
          carte.
        </p>
      )}

      <fieldset className="checkout-fieldset">
        <legend className="checkout-legend">Type de carte</legend>

        <label className="checkout-option">
          <input
            type="radio"
            name="card-type"
            value="credit"
            checked={cardType === "credit"}
            onChange={() => setCardType("credit")}
          />
          Carte de crédit
        </label>

        <label className="checkout-option">
          <input
            type="radio"
            name="card-type"
            value="debit"
            checked={cardType === "debit"}
            onChange={() => setCardType("debit")}
          />
          Carte de débit
        </label>
      </fieldset>

      <input
        className="checkout-input"
        type="text"
        placeholder="Nom du titulaire"
        autoComplete="cc-name"
        value={holderName}
        onChange={(e) => setHolderName(e.target.value)}
        required
      />

      <input
        className="checkout-input"
        type="text"
        inputMode="numeric"
        placeholder="Numéro de carte"
        autoComplete="cc-number"
        value={cardNumber}
        onChange={(e) => setCardNumber(e.target.value)}
        required
      />

      <div className="checkout-row">
        <input
          className="checkout-input"
          type="text"
          placeholder="MM/AA"
          autoComplete="cc-exp"
          value={expiry}
          onChange={(e) => setExpiry(e.target.value)}
          required
        />
        <input
          className="checkout-input"
          type="text"
          inputMode="numeric"
          placeholder="CVV"
          autoComplete="cc-csc"
          maxLength={4}
          value={cvv}
          onChange={(e) => setCvv(e.target.value)}
          required
        />
      </div>

      <button className="checkout-button" type="submit" disabled={isPaying}>
        {isPaying ? "Paiement en cours..." : `Payer ${total.toFixed(2)} $`}
      </button>
    </form>
  );
}

export default PaymentSection;
