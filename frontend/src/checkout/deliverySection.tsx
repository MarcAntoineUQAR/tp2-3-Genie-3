import { useState, type FormEvent } from "react";
import { DELIVERY_MODES } from "../types/checkout";
import type {
  DeliveryModeId,
  DeliverySectionProps,
} from "../types/checkout";

const NEW_ADDRESS_ID = "new";
const modeIds = Object.keys(DELIVERY_MODES) as DeliveryModeId[];

function DeliverySection({savedAddresses, value, onComplete}: DeliverySectionProps) {
  const [addressId, setAddressId] = useState(
    value?.address.id ?? savedAddresses[0]?.id ?? NEW_ADDRESS_ID
  );
  const [newAddress, setNewAddress] = useState(
    value?.address.id === NEW_ADDRESS_ID ? value.address.fullAddress : ""
  );
  const [mode, setMode] = useState<DeliveryModeId | null>(value?.mode ?? null);

  const isNewAddress = addressId === NEW_ADDRESS_ID;
  const canContinue =
    mode !== null && (!isNewAddress || newAddress.trim() !== "");

  const handleSubmit = (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    if (mode === null) return;

    const address = isNewAddress
      ? { id: NEW_ADDRESS_ID, fullAddress: newAddress.trim() }
      : savedAddresses.find((a) => a.id === addressId);
    if (!address) return;

    onComplete({ address, mode });
  };

  return (
    <form className="checkout-section" onSubmit={handleSubmit}>
      <h2 className="checkout-section-title">Livraison</h2>

      <fieldset className="checkout-fieldset">
        <legend className="checkout-legend">Adresse de livraison</legend>

        {savedAddresses.map((a) => (
          <label key={a.id} className="checkout-option">
            <input
              type="radio"
              name="address"
              value={a.id}
              checked={addressId === a.id}
              onChange={() => setAddressId(a.id)}
            />
            {a.fullAddress}
          </label>
        ))}

        <label className="checkout-option">
          <input
            type="radio"
            name="address"
            value={NEW_ADDRESS_ID}
            checked={isNewAddress}
            onChange={() => setAddressId(NEW_ADDRESS_ID)}
          />
          Nouvelle adresse
        </label>

        {isNewAddress && (
          <input
            className="checkout-input"
            type="text"
            placeholder="Adresse de livraison"
            aria-label="Nouvelle adresse de livraison"
            value={newAddress}
            onChange={(e) => setNewAddress(e.target.value)}
          />
        )}
      </fieldset>

      <fieldset className="checkout-fieldset">
        <legend className="checkout-legend">Mode de livraison</legend>

        {modeIds.map((id) => {
          const { label, price, delay } = DELIVERY_MODES[id];
          return (
            <label key={id} className="checkout-option">
              <input
                type="radio"
                name="delivery-mode"
                value={id}
                checked={mode === id}
                onChange={() => setMode(id)}
              />
              {label} : {price.toFixed(2)} $ ({delay})
            </label>
          );
        })}
      </fieldset>

      <button className="checkout-button" type="submit" disabled={!canContinue}>
        Continuer vers le récapitulatif
      </button>
    </form>
  );
}

export default DeliverySection;
